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
        Vector3 initial;
        float lastShot;
        bool takingPhoto;

        void Awake()
        {
            player = GetComponent<Penjaga>();
            shift = player.shift;
            initial = socket.localPosition;
        }

        void OnDestroy()
        {
            if (!film) return;
            film.Release();
            Destroy(film);
        }

        void LateUpdate()
        {
            if (!shift.Playing || shift.jobs.Monitoring) return;
            float sway = Mathf.Sin(Time.time*2.4f)*.005f;
            socket.localPosition = initial + new Vector3(0,sway,0);
            torch.localRotation = Quaternion.Euler(-6+sway*110,11,0);
        }

        public bool Handle(Keyboard keys, RaycastHit hit, Benda item)
        {
            if (keys.fKey.wasPressedThisFrame)
            {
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
                shift.prompt.text = "E   Ambil " + prop.name;
                if (interact)
                {
                    Held = prop;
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
                shift.prompt.text = "Klik kiri   Keluar dari dus";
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
            shift.prompt.text = (give ? "E   Beri Si Kayu minuman" : "E   Taruh") + "    G   Lepas" + extra;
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
        }
    }
}
