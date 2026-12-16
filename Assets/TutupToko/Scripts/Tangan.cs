using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace TutupToko
{
    [RequireComponent(typeof(Penjaga))]
    public class Tangan : MonoBehaviour
    {
        public Transform socket, arm, torch;
        public GameObject beam, slit, photo;
        public Camera lens;
        [UnityEngine.Serialization.FormerlySerializedAs("print")]
        public RawImage photoPreview;
        public AudioSource click, shutter;
        public Light flash;
        public Barang Held { get; private set; }
        public bool Hidden => slit.activeSelf;
        Penjaga player;
        ShiftMalam shift;
        RenderTexture film;
        Vector3 initial, posisiSenter;
        Quaternion grip;
        Vector2 lag;
        float reachUntil, pickupUntil, clickUntil, phase, gait;
        float lastShot;
        bool takingPhoto;

        void Awake()
        {
            player = GetComponent<Penjaga>();
            shift = player.shift;
            initial = socket.localPosition;
            grip = socket.localRotation;
            posisiSenter = torch.localPosition;
        }

        void OnDestroy()
        {
            if (!film) return;
            film.Release();
            Destroy(film);
        }

        public void Gerak(float stride, float amount, Vector2 turn)
        {
            phase = stride;
            gait = amount;
            lag = Vector2.Lerp(lag,Vector2.ClampMagnitude(turn,3),1-Mathf.Exp(-Time.deltaTime*12));
        }

        public void Reach()
        {
            if (!Held && !shift.jobs.BawaSapu) reachUntil=Time.time+.34f;
        }

        void LateUpdate()
        {
            if (!shift.Playing || shift.jobs.Monitoring || takingPhoto) return;
            float breath = player.gerak ? Mathf.Sin(Time.time*2.4f)*.004f : 0;
            float lift = Mathf.Cos(2*phase)*gait*.012f;
            float side = Mathf.Sin(phase)*gait*.016f;
            float tap = Mathf.Sin(Mathf.Clamp01((clickUntil-Time.time)/.21f)*Mathf.PI);
            torch.localPosition = posisiSenter+new Vector3(-side,breath-lift,.008f*gait);
            torch.localRotation = Quaternion.Euler(-6+breath*115+lag.y-6*tap,11-lag.x,side*110);
            float pick = Mathf.SmoothStep(0,1,(pickupUntil-Time.time)/.32f);
            bool reaching = !Held && Time.time<reachUntil && !shift.jobs.BawaSapu;
            if (arm.gameObject.activeSelf!=(Held || reaching)) arm.gameObject.SetActive(Held || reaching);
            float reach = reaching ? Mathf.Sin((reachUntil-Time.time)/.34f*Mathf.PI) : 0;
            var rest = new Vector3(side-.004f*lag.x,breath-lift+.003f*lag.y,0);
            var reachPose = new Vector3(-.21f*reach,-.26f+.35f*reach,.16f*reach);
            socket.localPosition = initial+rest+(reaching ? reachPose : new Vector3(-.10f,-.125f,.12f)*pick);
            socket.localRotation = grip * Quaternion.Euler(22*pick-21*reach+lag.y,-18*reach-lag.x,side*120-24*reach-13*pick);
        }

        public bool Handle(Keyboard keys, RaycastHit hit, Benda item)
        {
            if (keys.fKey.wasPressedThisFrame)
            {
                clickUntil=Time.time+.21f;
                beam.SetActive(!beam.activeSelf);
                click.Play();
            }
            if (photo.activeSelf && Time.time-lastShot > 3.4f) photo.SetActive(false);
            bool interact = keys.eKey.wasPressedThisFrame;
            bool action = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
            if (!Held)
            {
                if (shift.jobs.BawaSapu || !hit.collider) return false;
                var prop = hit.collider.GetComponentInParent<Barang>();
                if (!prop) return false;
                shift.Prompt = "E   Ambil " + prop.name;
                if (interact)
                {
                    Held = prop;
                    pickupUntil=Time.time+.32f;
                    reachUntil=0;
                    arm.gameObject.SetActive(true);
                    prop.Pick(socket);
                    click.Play();
                }
                return true;
            }
            if (takingPhoto) return true;
            if (action) Use();
            if (Hidden)
            {
                shift.Prompt = "Klik kiri   Keluar dari dus";
                return true;
            }
            string extra = Held.jenis switch
            {
                Barang.Jenis.Radio => "    Klik kiri   Radio",
                Barang.Jenis.Dus => "    Klik kiri   Sembunyi",
                Barang.Jenis.Kamera => "    Klik kiri   Foto",
                _ => ""
            };
            bool give = item && item.jenis == Benda.Jenis.Hadiah &&
                Held.jenis == Barang.Jenis.Kaleng && !shift.jobs.Berbagi;
            shift.Prompt = (give ? "E   Beri Si Tudung minuman" : "E   Taruh") + "    G   Lepas" + extra;
            if (takingPhoto) return true;
            if (give && interact)
            {
                shift.Interact(item);
                Held.gameObject.SetActive(false);
                ClearHand();
            }
            else if (interact || keys.gKey.wasPressedThisFrame)
                Release(interact);
            return true;
        }

        void Use()
        {
            switch (Held.jenis)
            {
                case Barang.Jenis.Radio:
                    Held.ToggleRadio();
                    if (Held.Music) shift.doll.roam.Hear(Held);
                    break;
                case Barang.Jenis.Dus:
                    slit.SetActive(!Hidden);
                    click.Play();
                    break;
                case Barang.Jenis.Kamera:
                    if (!takingPhoto) StartCoroutine(Snap());
                    break;
            }
        }

        IEnumerator Snap()
        {
            takingPhoto = true;
            if (!film)
            {
                film = new RenderTexture(720,540,24);
                lens.targetTexture = film;
                photoPreview.texture = film;
            }
            shutter.Play();
            flash.enabled = lens.enabled = true;
            arm.gameObject.SetActive(false);
            Held.gameObject.SetActive(false);
            torch.gameObject.SetActive(false);
            yield return new WaitForEndOfFrame();
            flash.enabled = lens.enabled = false;
            torch.gameObject.SetActive(true);
            arm.gameObject.SetActive(true);
            Held.gameObject.SetActive(true);
            photo.SetActive(true);
            lastShot = Time.time;
            takingPhoto = false;
        }

        void ClearHand()
        {
            Held = null;
            arm.gameObject.SetActive(false);
            slit.SetActive(false);
        }

        void Release(bool place)
        {
            var eye = player.mata.transform;
            Vector3 half = Held.Shape.size*.5f;
            var angle = transform.rotation;
            Vector3 center;
            if (place)
            {
                if (!Physics.Raycast(eye.position,eye.forward,out var surface,player.reach,
                        Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore) || surface.normal.y < .8f)
                {
                    shift.Notice("Arahkan ke lantai atau meja.",1.6f);
                    return;
                }
                center = surface.point + Vector3.up*(half.y+.014f);
            }
            else center = eye.position + transform.forward*(.52f+half.z) - Vector3.up*.35f;

            if (Physics.Linecast(eye.position,center,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)
                || Physics.CheckBox(center,half*.99f,angle,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))
            {
                shift.Notice("Ruangnya sempit. Coba geser sedikit.",1.6f);
                return;
            }
            Held.Put(center,angle,place ? Vector3.zero : transform.forward*1.7f);
            shift.doll.roam.Hear(Held);
            ClearHand();
            Reach();
        }
    }
}
