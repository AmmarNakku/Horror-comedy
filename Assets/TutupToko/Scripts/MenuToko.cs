using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TutupToko
{
    public class MenuToko : MonoBehaviour
    {
        public enum Layar { Utama, KasirBaru, Ketinggalan, TemanShift }

        [Serializable]
        public class Tampilan
        {
            public GameObject ilustrasi, judul;
            public Camera kamera;
            public Transform fokus, kepala;
            public Color aksen;
        }

        public ShiftMalam shift;
        public Tampilan[] layar;
        public RectTransform layout;
        public GameObject panduan, navigasi;
        public Text[] pilihan;
        public RawImage sapuan;
        public Text petunjuk;
        public CanvasGroup tinta;
        public AudioSource geser, pilih;

        static bool ulang;
        Layar current;
        int selected;
        Vector2 mousePosition;
        Quaternion pose;
        float opened;
        bool ending => current != Layar.Utama;
        Tampilan View => layar[(int)current];

        int skipFrame;
        int Count => ending ? 3 : 4;

        public void ReturnFromSettings()
        {
            skipFrame = Time.frameCount;
            gameObject.SetActive(true);
            mousePosition = Mouse.current?.position.ReadValue() ?? Vector2.zero;
        }

        public void Buka()
        {
            if (ulang)
            {
                ulang = false;
                shift.MulaiShift();
                return;
            }
            Show(Layar.Utama);
        }

        public void Show(Layar page)
        {
            current = page;
            Time.timeScale = 0;
            geser.ignoreListenerPause = pilih.ignoreListenerPause = true;
            AudioListener.pause = true;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            shift.hud.SetActive(false);
            shift.menu.SetActive(false);
            shift.player.mata.enabled = false;
            if (ending)
            {
                shift.doll.gameObject.SetActive(false);
                shift.ambience.balasan.gameObject.SetActive(false);
                var hands = shift.player.hands;
                hands.torch.gameObject.SetActive(false);
                hands.socket.gameObject.SetActive(false);
                hands.photo.SetActive(false);
                hands.beam.SetActive(false);
            }
            gameObject.SetActive(true);
            foreach (var v in layar)
            {
                bool show = v == View;
                v.ilustrasi.SetActive(show);
                v.judul.SetActive(show);
            }
            if (View.kepala) pose = View.kepala.localRotation;
            opened = Time.unscaledTime;
            tinta.alpha = 0;
            mousePosition = Mouse.current?.position.ReadValue() ?? Vector2.zero;
            pilihan[0].text = ending ? "Main lagi" : "Mulai shift";
            pilihan[1].text = ending ? "Menu utama" : "Cara bermain";
            pilihan[2].text = ending ? "Keluar" : "Pengaturan";
            pilihan[3].gameObject.SetActive(!ending);
            sapuan.color = View.aksen;
            Guide(false);
            Select(0,false);
            PositionView();
        }

        void PositionView()
        {
            float time = Time.unscaledTime-opened;
            var c = View.kamera;
            var eye = c.transform;
            float ratio = c.aspect;
            var canvas = (RectTransform)layout.parent;
            float scale = Mathf.Min(canvas.rect.height/720,canvas.rect.width/1230);
            layout.localScale = Vector3.one * scale;
            var direction = View.fokus.position-eye.position;
            float offset = Mathf.Atan(.435f*ratio*Mathf.Tan(c.fieldOfView*Mathf.Deg2Rad*.5f));
            eye.rotation = Quaternion.LookRotation(direction) *
                Quaternion.Euler(.32f*Mathf.Sin(time*.57f),-offset*Mathf.Rad2Deg+.45f*Mathf.Sin(time*.37f),-2);
            if (View.kepala)
                View.kepala.localRotation = pose*Quaternion.Euler(1.4f*Mathf.Sin(time*1.57f),2*Mathf.Sin(time*.85f),2*Mathf.Sin(time*.77f));
            tinta.alpha = Mathf.Clamp01(time * 3.5f);
        }

        void Select(int index,bool sound=true)
        {
            if (sound && index!=selected) geser.Play();
            selected = index;
            for(int i=0;i<pilihan.Length;i++)
                pilihan[i].color = i==index ? new Color(.06f,.07f,.06f) : new Color(.93f,.91f,.81f);
            var y = pilihan[index].rectTransform.anchoredPosition.y;
            sapuan.rectTransform.anchoredPosition = new Vector2(sapuan.rectTransform.anchoredPosition.x,y);
        }

        void Guide(bool show)
        {
            panduan.SetActive(show);
            navigasi.SetActive(!show);
            View.judul.SetActive(!show);
            petunjuk.text = show ? "ESC    Kembali" : "W  /  S     Pilih          E     Konfirmasi";
        }

        public void Ulangi()
        {
            ulang = true;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        public static void Keluar()
        {
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
            #else
            Application.Quit();
            #endif
        }

        void Choose()
        {
            pilih.Play();
            if (!ending && selected==2)
            {
                gameObject.SetActive(false);
                shift.jeda.Open(true);
                return;
            }
            if (selected==Count-1)
            {
                Keluar();
                return;
            }
            if (ending)
            {
                ulang = selected==0;
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
                return;
            }
            if (selected==1)
            {
                Guide(true);
                return;
            }
            View.ilustrasi.SetActive(false);
            shift.player.mata.enabled = true;
            gameObject.SetActive(false);
            shift.MulaiShift();
        }

        void Update()
        {
            PositionView();
            if (Time.frameCount==skipFrame) return;
            var k = Keyboard.current;
            var mouse = Mouse.current;
            bool click = mouse != null && mouse.leftButton.wasPressedThisFrame;
            bool enter = k != null && (k.eKey.wasPressedThisFrame || k.enterKey.wasPressedThisFrame);
            if (panduan.activeSelf)
            {
                if (click || enter || k != null && k.escapeKey.wasPressedThisFrame) Guide(false);
                return;
            }
            if (mouse != null)
            {
                Vector2 pos = mouse.position.ReadValue();
                if (Time.unscaledTime-opened<=.35f) mousePosition=pos;
                if (click || (Time.unscaledTime-opened>.35f && pos!=mousePosition))
                {
                    mousePosition = pos;
                    for(int i=0;i<Count;i++)
                    {
                        if (!RectTransformUtility.RectangleContainsScreenPoint(pilihan[i].rectTransform,pos)) continue;
                        Select(i);
                        if (click) { Choose(); return; }
                    }
                }
            }
            if (k==null) return;
            if (k.wKey.wasPressedThisFrame || k.upArrowKey.wasPressedThisFrame) Select((selected+Count-1)%Count);
            if (k.sKey.wasPressedThisFrame || k.downArrowKey.wasPressedThisFrame) Select((selected+1)%Count);
            if (ending && k.rKey.wasPressedThisFrame) { Select(0); Choose(); }
            else if (ending && k.qKey.wasPressedThisFrame) { Select(2); Choose(); }
            else if (enter) Choose();
        }
    }
}
