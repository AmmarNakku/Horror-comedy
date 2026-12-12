using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static TutupToko.Benda;

namespace TutupToko
{
    public class ShiftMalam : MonoBehaviour
    {
        public enum Tahap { Mulai, Persiapan, Stok, BeresStok, Rapikan, Ambil, Kabur, Menunggu, Datang, Taruh, Celah, Kunci, Gudang, Keluar, Tutup, KunciPintu, Akhir, Selesai }
        public Tahap Stage { get; private set; }
        public bool Playing => !paused && Stage != Tahap.Mulai && Stage != Tahap.Selesai && Stage != Tahap.Akhir;
        [Header("Pemeran")]
        public Penjaga player;
        public Boneka doll;
        public Pekerjaan jobs;
        public Suasana ambience;
        [Header("Toko")]
        public Benda[] trays;
        public Benda key;
        public Transform onDesk, onFloor, bellButton, lever, shutter, shackle;
        public Transform finalCan, returnPoint;
        public GameObject[] copies;
        public GameObject warehouseLights, gate, padlock;
        public GameObject[] aisleLights;
        public Transform behindShelf;
        public float shutterDrop = 2.15f;
        [Header("Audio")]
        public AudioSource bell, keys, drop, cans, switchSound, rolling, locking, sting;
        [Header("Tampilan")]
        public GameObject menu, hud;
        public Text heading, details, action, objective, prompt, caption, message;
        public bool subtitles = true;
        public float bellDelay = 1.65f;

        bool paused, called, noticed, chase, revealed, returned, playful;
        bool counting, atCorner, retreating;
        int stock, routeIndex, copied;
        float timer, hintTimer, captionUntil, messageUntil, lastBell, jingleTime;
        Vector3 buttonRest;
        string goal;

        void Start()
        {
            buttonRest = bellButton.localPosition;
            playful = Random.value < .55f;
            key.GetComponent<Collider>().enabled = false;
            Panel("KETAHUAN!", "T U T U P   T O K O\n\nWASD   Jalan      Mouse   Lihat      F   Senter\nE   Interaksi      G   Lepas      Esc   Jeda", "E     Mulai shift");
        }

        void Panel(string title, string body, string button)
        {
            Time.timeScale = 0;
            AudioListener.pause = true;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            hud.SetActive(false);
            menu.SetActive(true);
            heading.text = title;
            details.text = body;
            action.text = button;
        }

        void Resume()
        {
            paused = false;
            menu.SetActive(false);
            hud.SetActive(true);
            Time.timeScale = 1;
            AudioListener.pause = false;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        void OnDisable()
        {
            Time.timeScale = 1;
            AudioListener.pause = false;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        void PausePanel()
        {
            Panel("JEDA", "Sensitivitas   - / +    " + player.sensitivity.ToString("0.000") +
                "\nC    Teks suara    " + (subtitles ? "Aktif" : "Mati") +
                "\nF    Kedipan lampu    " + (ambience.flicker ? "Aktif" : "Mati") +
                "\nR    Ulangi shift       Q    Keluar", "Esc     Lanjut");
        }

        void Update()
        {
            var k = Keyboard.current;
            if (k == null) return;
            if (Stage == Tahap.Mulai)
            {
                if (k.eKey.wasPressedThisFrame)
                {
                    Resume();
                    Set(Tahap.Persiapan, "Baca catatan di meja kasir");
                    Notice("Radio dan kamera ada di meja piket, dekat pintu.", 6);
                }
                return;
            }
            if (Stage == Tahap.Selesai || paused)
            {
                if (k.rKey.wasPressedThisFrame) SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
                if (k.qKey.wasPressedThisFrame) Application.Quit();
                if (!paused) return;
                if (k.cKey.wasPressedThisFrame) subtitles = !subtitles;
                if (k.fKey.wasPressedThisFrame) ambience.flicker = !ambience.flicker;
                if (k.minusKey.wasPressedThisFrame) player.sensitivity = Mathf.Max(.025f,player.sensitivity-.015f);
                if (k.equalsKey.wasPressedThisFrame) player.sensitivity = Mathf.Min(.35f,player.sensitivity+.015f);
                if (k.escapeKey.wasPressedThisFrame) Resume();
                else PausePanel();
                return;
            }
            if (!Playing) return;
            if (k.escapeKey.wasPressedThisFrame && !jobs.Monitoring)
            {
                paused = true;
                PausePanel();
                return;
            }
            if (Time.time > messageUntil) message.text = "";
            if (!subtitles || Time.time > captionUntil) caption.text = "";
            timer += Time.deltaTime;
            hintTimer += Time.deltaTime;
            TickDoll();
        }

        void Set(Tahap next, string text = null)
        {
            Stage = next;
            doll.roam.ResetState();
            timer = hintTimer = 0;
            doll.Frozen = doll.Reaching = false;
            if (text != null) goal = text;
            objective.text = goal + (Stage == Tahap.Stok ? "    " + stock + " / " + trays.Length : "");
        }

        public void Notice(string text, float duration = 3)
        {
            message.text = text;
            messageUntil = Time.time + duration;
        }

        public void Sound(AudioSource source, string text)
        {
            source.Play();
            if (!subtitles) return;
            Vector3 delta = player.transform.InverseTransformPoint(source.transform.position);
            string side = Mathf.Abs(delta.x) > Mathf.Abs(delta.z) ? (delta.x > 0 ? "kanan" : "kiri")
                : (delta.z > 0 ? "depan" : "belakang");
            caption.text = "[ " + text + "  /  " + side + " ]";
            captionUntil = Time.time + 1.6f;
        }

        public void ShowPrompt(Benda item)
        {
            string text = "";
            if (item) switch (item.jenis)
            {
                case Jenis.Stok: text = Stage == Tahap.Persiapan ? "Baca catatan dulu" : item.Complete ? "Sudah tercatat" : "E   Hitung kaleng    " + item.Count + " / " + item.kaleng.Length; break;
                case Jenis.Bel: text = "E   Bunyikan bel"; break;
                case Jenis.Kunci: text = "E   Ambil kunci"; break;
                case Jenis.Lampu: text = "E   Sakelar gudang"; break;
                case Jenis.Pintu: text = "E   Turunkan pintu"; break;
                case Jenis.Gembok: text = "E   Kunci toko"; break;
                case Jenis.Catatan: text = "E   Baca daftar tugas"; break;
                case Jenis.Kait: text = "E   Periksa kait kunci"; break;
                default: text = jobs.Prompt(item); break;
            }
            prompt.text = text;
        }

        public void Interact(Benda item)
        {
            if (!Playing) return;
            switch (item.jenis)
            {
                case Jenis.Catatan:
                    if (Stage == Tahap.Persiapan) Set(Tahap.Stok, "Hitung stok di tiga baki");
                    Notice("Hitung stok   /   Rapikan toko   /   Ambil kunci   /   Matikan lampu gudang", 6);
                    break;
                case Jenis.Kait:
                    Notice(Stage <= Tahap.Ambil ? "Kunci masih di sini. Selesaikan tugas dulu." : "Kaitnya kosong.");
                    break;
                case Jenis.Stok:
                    if (Stage != Tahap.Stok || item.Complete) return;
                    counting = true;
                    item.CountOne();
                    cans.transform.position = item.transform.position;
                    Sound(cans,"Kaleng bergeser");
                    if (item.Complete)
                    {
                        stock++;
                        Set(Tahap.Stok);
                        Notice("Tercatat   /   " + item.kaleng.Length + " kaleng");
                        if (stock == trays.Length)
                        {
                            Set(Tahap.BeresStok, "Stok tercatat. Ada bunyi dari lorong...");
                            ambience.Flicker();
                        }
                    }
                    break;
                case Jenis.Bel:
                    if (Time.time - lastBell < .48f) return;
                    Ring();
                    doll.curiosity = 1;
                    if (Stage == Tahap.Menunggu || Stage == Tahap.Kabur)
                    {
                        called = true;
                        Notice("Ada yang ikut mendengar. Coba membelakangi kasir.",4);
                    }
                    break;
                case Jenis.Kunci:
                    if (Stage != Tahap.Kunci) return;
                    drop.transform.position = key.transform.position;
                    Sound(drop,"Kunci diambil");
                    key.gameObject.SetActive(false);
                    Set(Tahap.Gudang,"Matikan lampu di dalam gudang");
                    break;
                case Jenis.Lampu:
                    if (Stage != Tahap.Gudang)
                    {
                        Notice(warehouseLights.activeSelf ? "Ambil kunci dulu." : "Lampunya sudah mati.");
                        return;
                    }
                    lever.localRotation = Quaternion.Euler(29,0,0);
                    Sound(switchSound,"Klik");
                    warehouseLights.SetActive(false);
                    ambience.Blackout(chase);
                    foreach (var light in aisleLights) light.SetActive(false);
                    finalCan.SetParent(doll.grip,false);
                    finalCan.localPosition = Vector3.zero;
                    finalCan.gameObject.SetActive(true);
                    gate.SetActive(false);
                    routeIndex = 4;
                    Set(Tahap.Keluar,"Keluar lewat pintu depan");
                    break;
                case Jenis.Pintu:
                    if (Stage == Tahap.Keluar && Outside())
                    {
                        Set(Tahap.Tutup,"Tunggu pintu menutup");
                        StartCoroutine(CloseShop());
                    }
                    else if (Stage < Tahap.Tutup)
                        Notice(Stage == Tahap.Keluar ? "Tarik dari luar toko." : "Selesaikan tugas dulu.");
                    break;
                case Jenis.Gembok:
                    if (Stage != Tahap.KunciPintu || !Outside()) return;
                    shackle.localPosition += Vector3.down * .055f;
                    Sound(locking,"Gembok terkunci");
                    Set(Tahap.Akhir,"Toko terkunci");
                    prompt.text = "";
                    StartCoroutine(End());
                    break;
                default:
                    jobs.Use(item);
                    break;
            }
        }

        bool Outside() => player.transform.position.z < shutter.position.z - .42f;

        void Ring()
        {
            lastBell = Time.time;
            Sound(bell,"Ting!");
            bellButton.localPosition = buttonRest + Vector3.down*.027f;
            Invoke(nameof(ResetBell),.17f);
        }

        void ResetBell() => bellButton.localPosition = buttonRest;

        IEnumerator CloseShop()
        {
            gate.SetActive(true);
            Sound(rolling,"Pintu berderak");
            Vector3 start = shutter.position;
            while (timer < 1.55f)
            {
                shutter.position = start + Vector3.down * (shutterDrop * Mathf.SmoothStep(0,1,timer/1.55f));
                yield return null;
            }
            shutter.position = start + Vector3.down * shutterDrop;
            padlock.SetActive(true);
            Set(Tahap.KunciPintu,"Pasang gembok");
        }

        IEnumerator End()
        {
            yield return new WaitForSeconds(1.8f);
            if (chase && !jobs.Berbagi) Sound(jobs.ketuk,"Ketukan dari teras");
            else Ring();
            if (jobs.Berbagi)
            {
                yield return new WaitForSeconds(.55f);
                Ring();
            }
            yield return ambience.Farewell(chase);
            yield return new WaitForSeconds(2.3f);
            Stage = Tahap.Selesai;
            if (jobs.Berbagi)
                Panel("TEMAN SHIFT", "Dua denting bel dari dalam.\nSatu kaleng meluncur ke kakimu.\nSatu buat dia, satu buatmu.", "R   Main lagi       Q   Keluar");
            else if (chase)
                Panel("KETINGGALAN", "Tokonya sudah terkunci.\nLalu ada yang mengetuk dari sebelahmu.\nDia ikut keluar?!", "R   Main lagi       Q   Keluar");
            else
                Panel("KASIR BARU", "Dari dalam terdengar satu bunyi bel.\nBesok, biar dia saja yang jaga.", "R   Main lagi       Q   Keluar");
        }

        void PlaceKey(Transform point)
        {
            key.transform.SetParent(point,false);
            key.transform.localPosition = Vector3.zero;
            key.transform.localRotation = Quaternion.identity;
            key.GetComponent<Collider>().enabled = true;
            drop.transform.position = point.position;
            Sound(drop, chase ? "Kunci jatuh di lantai" : "Kunci menyentuh meja");
            Set(Tahap.Kunci, chase ? "Ambil kunci di lantai gudang" : "Ambil kunci di meja kasir");
        }

        void CopyStock(bool watched)
        {
            if (!counting) return;
            if (retreating)
            {
                if (atCorner && doll.Go(doll.peek, true)) atCorner = false;
                if (!atCorner && doll.Go(behindShelf, true))
                {
                    retreating = false;
                    timer = 0;
                }
                return;
            }
            if (copied >= copies.Length || timer < .75f + doll.Hesitation) return;
            if (watched)
            {
                if (!noticed) Sound(sting,"Kayu berderit");
                doll.Startle();
                noticed = retreating = true;
                doll.Reaching = false;
                return;
            }
            if (!atCorner)
            {
                atCorner = doll.Go(doll.peek);
                return;
            }
            if (!doll.Go(doll.copy)) return;
            doll.Face(copies[copied].transform.position);
            doll.Reaching = true;
            if (timer < 3.8f) return;
            var can = copies[copied++];
            can.SetActive(true);
            cans.transform.position = can.transform.position;
            Sound(cans,"Kaleng disusun");
            timer = 0;
            doll.Reaching = false;
            retreating = copied == copies.Length;
        }

        void TickDoll()
        {
            Transform[] path = doll.route;
            Vector3 pos = player.transform.position;
            bool watched = !player.hands.Hidden && doll.Seen(player.mata);
            if (Stage >= Tahap.Kabur && Stage <= Tahap.Celah && Time.time >= jingleTime)
            {
                Sound(keys,"Gemerincing kunci");
                jingleTime = Time.time + 4.5f;
            }
            switch (Stage)
            {
                case Tahap.Persiapan:
                    if (doll.roam.Interested || timer > 14) doll.roam.Think(watched);
                    break;
                case Tahap.Stok:
                    if (doll.roam.Interested || copied >= copies.Length || !counting && timer > 5)
                        doll.roam.Think(watched);
                    else CopyStock(watched);
                    break;
                case Tahap.BeresStok:
                    if (atCorner)
                    {
                        if (doll.Go(doll.peek,true)) atCorner = false;
                    }
                    else if (doll.Go(behindShelf,true))
                    {
                        Set(Tahap.Rapikan);
                        jobs.Begin();
                    }
                    break;
                case Tahap.Rapikan:
                    if (jobs.Tick(watched))
                    {
                        routeIndex = 2;
                        Set(Tahap.Ambil,"Ambil kunci di kasir");
                    }
                    break;
                case Tahap.Ambil:
                    if (!atCorner) { atCorner = doll.Go(doll.peek); break; }
                    if (!doll.Go(path[routeIndex])) break;
                    if (routeIndex > 0) { routeIndex--; break; }
                    key.transform.SetParent(doll.grip,false);
                    key.transform.localPosition = Vector3.zero;
                    routeIndex = 1;
                    Set(Tahap.Kabur,"Pancing dengan bel atau ikuti kuncinya");
                    Notice("Kunciku dibawa?!",3);
                    break;
                case Tahap.Kabur:
                    if (timer < doll.Hesitation) { doll.Frozen = true; doll.Face(pos); break; }
                    doll.Frozen = false;
                    if (doll.Go(path[routeIndex],true) && ++routeIndex == path.Length)
                    {
                        routeIndex = path.Length-1;
                        Set(Tahap.Menunggu);
                    }
                    break;
                case Tahap.Menunggu:
                    doll.Face(pos);
                    if (Vector3.Distance(pos,doll.transform.position)<2.3f + doll.fear*.45f)
                    {
                        chase = true;
                        Set(Tahap.Celah);
                    }
                    else if (called && !watched && Vector3.Dot(player.transform.forward,
                        (bell.transform.position-pos).normalized) < .18f)
                    {
                        called = false;
                        routeIndex = path.Length-2;
                        Set(Tahap.Datang);
                    }
                    else if (hintTimer > 13)
                    {
                        Notice(called ? "Punggungi meja kasir dan dengarkan langkahnya." : "Bunyikan bel kasir atau dekati dia di pintu gudang.",5);
                        hintTimer = 0;
                    }
                    break;
                case Tahap.Datang:
                    if (watched)
                    {
                        routeIndex++;
                        doll.Startle();
                        Set(Tahap.Kabur);
                        Notice("Dia malu kalau dilihat. Coba bel lagi.",4);
                        break;
                    }
                    if (subtitles && timer > .45f && timer < 1.5f)
                    {
                        caption.text = "[ Langkah kayu mendekat ]";
                        captionUntil = Time.time + 1.2f;
                    }
                    if (doll.Go(path[routeIndex]))
                    {
                        if (routeIndex > 0) routeIndex--;
                        else Set(Tahap.Taruh);
                    }
                    break;
                case Tahap.Taruh:
                    doll.Face(bell.transform.position);
                    doll.Reaching = true;
                    if (watched)
                    {
                        routeIndex = 1;
                        doll.Startle();
                        Set(Tahap.Kabur);
                        Notice("Hampir! Tunggu suara kunci jatuh.");
                    }
                    else if (timer >= bellDelay + .5f*doll.fear) PlaceKey(onDesk);
                    break;
                case Tahap.Celah:
                    if (doll.Go(doll.gap,true)) PlaceKey(onFloor);
                    break;
                case Tahap.Kunci:
                case Tahap.Gudang:
                    if (Stage == Tahap.Gudang && timer > 2)
                    {
                        doll.roam.Think(watched);
                        break;
                    }
                    if (!chase && !revealed)
                    {
                        doll.Reaching = true;
                        if (timer < .95f) return;
                        Ring();
                        revealed = true;
                        routeIndex = 1;
                    }
                    doll.Reaching = false;
                    if (!chase && Stage == Tahap.Kunci && timer < 3.3f)
                    {
                        if (playful && !watched && timer > 1.6f && Time.time-lastBell > .49f)
                        {
                            doll.Reaching = true;
                            Ring();
                        }
                        doll.Face(pos);
                        doll.Frozen = watched;
                        break;
                    }
                    doll.Frozen = false;
                    if (!chase && routeIndex < path.Length)
                    {
                        if (doll.Go(path[routeIndex],true)) routeIndex++;
                    }
                    else doll.Go(doll.hiding,true);
                    break;
                case Tahap.Keluar:
                    objective.text = Outside() ? "Hadap toko dan tarik pintu dari luar" : goal;
                    if (returned) { doll.Face(pos); return; }
                    if (timer < .7f) return;
                    if (routeIndex > 1 && pos.z < path[routeIndex].position.z - .5f)
                    {
                        if (doll.Go(path[routeIndex],true)) routeIndex--;
                    }
                    else if (routeIndex == 1 && doll.Go(doll.copy))
                    {
                        finalCan.SetParent(returnPoint,false);
                        finalCan.localPosition = Vector3.zero;
                        cans.transform.position = returnPoint.position;
                        Sound(cans,"Kaleng dikembalikan");
                        doll.Face(pos);
                        doll.Frozen = returned = true;
                        Notice("Oh... cuma mau balikin satu kaleng.",4);
                    }
                    break;
            }
        }

    }
}
