using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static TutupToko.Benda.Jenis;

namespace TutupToko
{
    public class Pekerjaan : MonoBehaviour
    {
        public enum Tugas { Kulkas, Lantai, Rekaman }
        public ShiftMalam shift;
        public Transform[] jalurKulkas, jalurSapu, jalurKasir;
        public Transform sapu, tangan, pintuKulkas, kalengHadiah, sapuKayu;
        public GameObject[] sampah, minuman, isiKulkas;
        public Camera[] kamera;
        public GameObject overlay;
        public Text nomor;
        public AudioSource gesek, beep, engsel, ketuk;
        public bool Monitoring => channel >= 0;
        public int Selesai => index;
        public string NamaTugas(int posisi) => order[posisi] switch
        {
            Tugas.Kulkas => "Isi kulkas",
            Tugas.Lantai => "Sapu lantai",
            _ => "Periksa CCTV"
        };
        public float SweepProgress => BawaSapu ? held : 0;
        public bool BolehGanggu => Active && !leaving && Sekarang != Tugas.Rekaman && !BawaSapu;
        public bool Berbagi { get; private set; }
        public Tugas Sekarang => order[index];
        public bool Active => shift.Stage == ShiftMalam.Tahap.Rapikan;
        public bool BawaSapu { get; private set; }

        readonly Tugas[] order = { Tugas.Kulkas, Tugas.Lantai, Tugas.Rekaman };
        Transform[] route;
        Boneka doll;
        int index, next, count, channel = -1;
        float held, caughtUntil, sweepTime, stareTime, helping;
        int cameraFrame;
        bool arrived, leaving, spotted, helped;
        Benda pile;
        Vector3 handleStart;
        Quaternion handleAngle;

        void Awake()
        {
            doll = shift.doll;
            for (int i = order.Length - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (order[i],order[j]) = (order[j],order[i]);
            }
            handleStart = sapu.localPosition;
            handleAngle = sapu.localRotation;
        }

        public void Begin()
        {
            doll.roam.ResetState();
            next = count = 0;
            arrived = leaving = spotted = false;
            stareTime = 0;
            doll.Frozen = doll.Reaching = false;
            switch (Sekarang)
            {
                case Tugas.Kulkas:
                    route = jalurKulkas;
                    foreach (var drink in minuman) drink.SetActive(true);
                    shift.Sound(engsel, "Kulkas berderit");
                    shift.Notice("Minumannya menggelinding ke lorong belakang.");
                    break;
                case Tugas.Lantai:
                    route = jalurSapu;
                    foreach (var litter in sampah) litter.SetActive(true);
                    shift.Sound(gesek, "Kertas berserakan");
                    break;
                default:
                    route = jalurKasir;
                    shift.Sound(beep, "Alarm CCTV");
                    break;
            }
            Goal();
        }

        void Goal()
        {
            string task = Sekarang switch
            {
                Tugas.Kulkas => count == minuman.Length ? "Kembalikan minuman ke kulkas di kiri" :
                    $"Cari kaleng di lantai dekat gudang    {count} / {minuman.Length}",
                Tugas.Lantai => BawaSapu ? $"Sapu kertas di depan rak    {count} / {sampah.Length}" :
                    "Ambil sapu di sebelah pintu masuk",
                _ => "Periksa monitor CCTV di meja kasir"
            };
            shift.objective.text = task;
        }

        public string Prompt(Benda item)
        {
            if (item.jenis == Hadiah)
                return Berbagi ? "Untuk Si Tudung" : "E   Sisihkan satu minuman untuk Si Tudung";
            if (!Active || leaving) return "";
            switch (item.jenis)
            {
                case Layar when Sekarang == Tugas.Rekaman: return "E   Lihat CCTV";
                case Minum when Sekarang == Tugas.Kulkas: return "E   Ambil kaleng";
                case Pendingin when Sekarang == Tugas.Kulkas && count == minuman.Length: return "E   Isi kulkas dan tutup pintu";
                case Sapu when Sekarang == Tugas.Lantai: return "E   Ambil sapu";
                case Kertas when BawaSapu: return $"Tahan E   Sapu    {Mathf.FloorToInt(held * 100)}%";
                default: return "";
            }
        }

        public void Use(Benda item)
        {
            if (item.jenis == Hadiah && !Berbagi && shift.Stage < ShiftMalam.Tahap.Tutup)
            {
                Berbagi = true;
                kalengHadiah.gameObject.SetActive(true);
                shift.Sound(shift.cans, "Kaleng ditaruh");
                doll.Befriend();
                shift.Notice("Yang ini buat kamu. Jangan diambil semua, ya.");
                return;
            }
            if (Prompt(item) == "" || !Active) return;
            switch (item.jenis)
            {
                case Layar:
                    CameraView(0);
                    break;
                case Minum:
                    shift.cans.transform.position = item.transform.position;
                    shift.Sound(shift.cans, "Kaleng diambil");
                    item.gameObject.SetActive(false);
                    count++;
                    Goal();
                    break;
                case Pendingin:
                    foreach (var drink in isiKulkas) drink.SetActive(true);
                    shift.Sound(engsel, "Pintu kulkas menutup");
                    Finish("Dia masih bingung pilih rasa.");
                    break;
                case Sapu:
                    BawaSapu = true;
                    sapu.GetComponent<Collider>().enabled = false;
                    sapu.SetParent(tangan,false);
                    sapu.localPosition = Vector3.zero;
                    sapu.localRotation = Quaternion.identity;
                    Goal();
                    break;
            }
        }

        void CameraView(int value)
        {
            cameraFrame = Time.frameCount;
            if (Monitoring) kamera[channel].enabled = false;
            channel = value;
            shift.player.mata.enabled = !Monitoring;
            overlay.SetActive(Monitoring);
            shift.Prompt = "";
            beep.Play();
            if (!Monitoring)
            {
                stareTime = 0;
                doll.Frozen = false;
                Goal();
                return;
            }
            kamera[channel].enabled = true;
            nomor.text = $"REC    /    CAM 0{channel+1}     {kamera[channel].name.ToUpperInvariant()}";
            shift.objective.text = "Temukan Si Tudung yang mengintip monitor";
        }

        void Monitor()
        {
            if (cameraFrame == Time.frameCount) return;
            var k = Keyboard.current;
            if (k.escapeKey.wasPressedThisFrame)
            {
                CameraView(-1);
                return;
            }
            if (k.eKey.wasPressedThisFrame || k.dKey.wasPressedThisFrame)
                CameraView((channel + 1) % kamera.Length);
            if (k.aKey.wasPressedThisFrame)
                CameraView((channel + kamera.Length - 1) % kamera.Length);
            if (channel == kamera.Length - 1 && arrived)
            {
                doll.Face(kamera[channel].transform.position);
                doll.Frozen = true;
                stareTime += Time.deltaTime;
                if (stareTime > .85f)
                {
                    CameraView(-1);
                    Finish("Lho, dia juga lagi lihat CCTV?");
                }
            }
            else stareTime = 0;
        }

        void Finish(string line)
        {
            leaving = true;
            shift.sutradara.Cut();
            sapuKayu.gameObject.SetActive(false);
            next = Mathf.Min(next - 1, route.Length - 2);
            doll.Frozen = doll.Reaching = false;
            shift.Notice(line,4);
            shift.objective.text = "Dengarkan desir Si Tudung";
            doll.Befriend();
        }

        void Sweep()
        {
            var item = shift.player.Target();
            if (!item || item.jenis != Kertas || !Keyboard.current.eKey.isPressed)
            {
                held = 0;
                sapu.localRotation = Quaternion.identity;
                return;
            }
            if (pile != item)
            {
                pile = item;
                held = 0;
            }
            held += Time.deltaTime * .8f;
            sapu.localRotation = Quaternion.Euler(0,0,Mathf.Sin(held*13)*21);
            if (Time.time >= sweepTime)
            {
                gesek.transform.position = item.transform.position;
                shift.Sound(gesek,"Sapu bergesek");
                sweepTime = Time.time + .52f;
            }
            if (held < 1) return;
            held = 0;
            item.gameObject.SetActive(false);
            Clean();
        }

        void Clean()
        {
            count++;
            Goal();
            if (count < sampah.Length) return;
            BawaSapu = false;
            sapu.SetParent(transform,false);
            sapu.localPosition = handleStart;
            sapu.localRotation = handleAngle;
            sapu.GetComponent<Collider>().enabled = true;
            Finish(helped ? "Dia menyapu satu tumpukan buatku." : "Bersih. Kok suara sapunya masih ada?");
        }

        public bool Tick(bool watched)
        {
            if (leaving)
            {
                if (next >= 0)
                {
                    if (doll.Go(route[next],true)) next--;
                    return false;
                }
                if (++index == order.Length) return true;
                Begin();
                return false;
            }
            if (Sekarang == Tugas.Rekaman)
            {
                if (!Monitoring) return false;
                if (!arrived && doll.Go(route[next], true)) arrived = ++next == route.Length;
                Monitor();
                return false;
            }
            if (!arrived && (Sekarang == Tugas.Kulkas ? count == 0 : !BawaSapu))
                return false;
            if (arrived && (!BawaSapu || helped || count == 0))
            {
                doll.roam.Think(watched);
                if (BawaSapu) Sweep();
                return false;
            }
            if (!Monitoring && watched && !spotted)
            {
                spotted = true;
                doll.Startle();
                caughtUntil = Time.time + .85f + doll.fear;
                shift.Sound(shift.sting,"Kain berdesir");
            }
            doll.Frozen = Time.time < caughtUntil;
            if (doll.Frozen) doll.Face(shift.player.transform.position);
            else if (!arrived)
            {
                if (doll.Go(route[next])) arrived = ++next == route.Length;
            }
            else
            {
                doll.Face(Sekarang == Tugas.Kulkas ? pintuKulkas.position : shift.player.transform.position);
                doll.Reaching = Sekarang == Tugas.Kulkas;
            }
            if (BawaSapu)
            {
                if (arrived && !helped && sampah[0].activeSelf && count > 0 && doll.confidence > .25f)
                {
                    if ((!watched || helping > 0) && doll.Go(jalurSapu[jalurSapu.Length-1])) HelpSweep();
                }
                if (BawaSapu) Sweep();
            }
            return false;
        }

        void HelpSweep()
        {
            if (helping == 0)
            {
                sapuKayu.gameObject.SetActive(true);
                gesek.transform.position = sampah[0].transform.position;
                shift.Sound(gesek,"Ada sapu kedua");
            }
            helping += Time.deltaTime;
            doll.Face(sampah[0].transform.position);
            sapuKayu.localRotation = Quaternion.Euler(-13,0,18*Mathf.Sin(helping*7));
            if (helping < 1.75f) return;
            helped = true;
            sampah[0].SetActive(false);
            sapuKayu.gameObject.SetActive(false);
            Clean();
        }

        void Update()
        {
            if (!shift.Playing || !Active && pintuKulkas.localRotation == Quaternion.identity) return;
            bool open = Active && Sekarang == Tugas.Kulkas && !leaving;
            pintuKulkas.localRotation = Quaternion.RotateTowards(pintuKulkas.localRotation,
                Quaternion.Euler(0,open ? -12 : 0,0),Time.deltaTime * 58);
        }
    }
}
