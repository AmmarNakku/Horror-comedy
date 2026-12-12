using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TutupToko
{
    public class Jeda : MonoBehaviour
    {
        public ShiftMalam shift;
        public RectTransform layout;
        public GameObject daftar, opsi, struk;
        public Text judul, catatan, petunjuk, nomor;
        public Text[] aksi, setelan, nilai, tugas, rincian;
        public RawImage sorot, bar;
        public Color terang, tinta, emas;
        int index, firstFrame, confirm;
        bool fromTitle, settings;
        Vector2 mouse;
        const string Key = "Ketahuan.v1.";

        public void LoadSettings()
        {
            shift.player.sensitivity = Mathf.Clamp(PlayerPrefs.GetFloat(Key+"mouse",shift.player.sensitivity),.025f,.35f);
            shift.subtitles = PlayerPrefs.GetInt(Key+"teks",1)!=0;
            shift.ambience.flicker = PlayerPrefs.GetInt(Key+"neon",1)!=0;
            shift.player.gerak = PlayerPrefs.GetInt(Key+"gerak",1)!=0;
            AudioListener.volume = Mathf.Clamp01(PlayerPrefs.GetFloat(Key+"audio",1));
        }

        void Save()
        {
            PlayerPrefs.SetFloat(Key+"mouse",shift.player.sensitivity);
            PlayerPrefs.SetInt(Key+"teks",shift.subtitles ? 1:0);
            PlayerPrefs.SetInt(Key+"neon",shift.ambience.flicker ? 1:0);
            PlayerPrefs.SetInt(Key+"gerak",shift.player.gerak ? 1:0);
            PlayerPrefs.SetFloat(Key+"audio",AudioListener.volume);
            PlayerPrefs.Save();
        }

        public void Open(bool main)
        {
            fromTitle = main;
            firstFrame = Time.frameCount;
            gameObject.SetActive(true);
            struk.SetActive(!main);
            int done = StatusShift.Langkah(shift);
            for(int i=0;i<rincian.Length;i++) rincian[i].text=shift.jobs.NamaTugas(i);
            nomor.text = done+" / 6";
            for(int i=0;i<tugas.Length;i++)
            {
                tugas[i].color = i==done ? new Color(.69f,.19f,.10f) : tinta;
                tugas[i].text = i<done ? "Beres" : i==done ? "Sekarang" : "—";
            }
            Page(main,0);
        }

        void Page(bool options, int command)
        {
            settings = options;
            confirm = command;
            mouse = Mouse.current?.position.ReadValue() ?? Vector2.zero;
            opsi.SetActive(settings);
            daftar.SetActive(!settings);
            judul.text = settings ? "PENGATURAN" : confirm>0 ? "YAKIN?" : "JEDA";
            catatan.text = confirm>0 ? "Progres shift ini akan hilang." : settings ? "Tersimpan otomatis" : "Tutup Toko";
            petunjuk.text = settings ? "A / D    Ubah          Esc    Kembali" : "W / S    Pilih          E    Konfirmasi          Esc    Kembali";
            for(int i=0;i<aksi.Length;i++) aksi[i].gameObject.SetActive(confirm==0 || i<2);
            aksi[0].text = confirm==0 ? "Lanjutkan" : "Batal";
            aksi[1].text = confirm==0 ? "Pengaturan" : aksi[confirm].text;
            Select(0);
        }

        void Select(int n)
        {
            index = n;
            var list = settings ? setelan : aksi;
            for(int i=0;i<list.Length;i++)
            {
                list[i].color = n==i ? tinta : terang;
                if (settings && i<nilai.Length) nilai[i].color = n==i ? tinta : emas;
            }
            var bg = (settings ? bar : sorot).rectTransform;
            bg.anchoredPosition = new Vector2(bg.anchoredPosition.x,list[n].rectTransform.anchoredPosition.y);
            nilai[0].text = "<   "+Mathf.RoundToInt(AudioListener.volume*100)+"%   >";
            nilai[1].text = "<   "+shift.player.sensitivity.ToString("0.000")+"   >";
            nilai[2].text = shift.subtitles ? "Aktif" : "Mati";
            nilai[3].text = shift.ambience.flicker ? "Aktif" : "Mati";
            nilai[4].text = shift.player.gerak ? "Aktif" : "Mati";
        }

        void Back()
        {
            if (fromTitle)
            {
                gameObject.SetActive(false);
                shift.layar.ReturnFromSettings();
            }
            else if (settings || confirm>0) Page(false,0);
            else shift.Resume();
        }

        void Activate(int direction)
        {
            shift.layar.pilih.Play();
            if (settings)
            {
                switch(index)
                {
                    case 0: AudioListener.volume = Mathf.Clamp01(AudioListener.volume+.05f*direction); break;
                    case 1: shift.player.sensitivity = Mathf.Clamp(shift.player.sensitivity+.01f*direction,.025f,.35f); break;
                    case 2: shift.subtitles = !shift.subtitles; break;
                    case 3: shift.ambience.flicker = !shift.ambience.flicker; break;
                    case 4: shift.player.gerak = !shift.player.gerak; break;
                    default: Back(); return;
                }
                Select(index);
                Save();
                return;
            }
            if(index==0) {Back(); return;}
            if(confirm==0) {Page(index==1,index==1 ? 0:index); return;}
            if(confirm==2) shift.layar.Ulangi();
            if(confirm==3) SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            if(confirm==4) MenuToko.Keluar();
        }

        void LateUpdate()
        {
            var canvas = (RectTransform)layout.parent;
            layout.localScale = Vector3.one*Mathf.Min(canvas.rect.height/720,canvas.rect.width/1220);
            if (Time.frameCount==firstFrame) return;
            var k=Keyboard.current;
            var m=Mouse.current;
            if (k!=null && k.escapeKey.wasPressedThisFrame) { Back(); return; }
            var rows=settings ? setelan : aksi;
            int count=confirm==0 ? rows.Length : 2;
            int next=index;
            if(m!=null && (m.position.ReadValue()!=mouse || m.leftButton.wasPressedThisFrame))
            {
                mouse=m.position.ReadValue();
                for(int i=0;i<count;i++)
                {
                    var row=rows[i].rectTransform;
                    if(!RectTransformUtility.RectangleContainsScreenPoint(row,mouse)) continue;
                    next=i;
                    if(m.leftButton.wasPressedThisFrame)
                    {
                        RectTransformUtility.ScreenPointToLocalPointInRectangle(row,mouse,null,out var pt);
                        Select(i);
                        Activate(pt.x<row.rect.width*.83f ? -1:1);
                        return;
                    }
                }
            }
            if(k==null) return;
            if(k.wKey.wasPressedThisFrame || k.upArrowKey.wasPressedThisFrame) next=(index+count-1)%count;
            if(k.sKey.wasPressedThisFrame || k.downArrowKey.wasPressedThisFrame) next=(index+1)%count;
            if(next!=index) {shift.layar.geser.Play();Select(next);}
            if(!settings && confirm==0 && k.rKey.wasPressedThisFrame) Page(false,2);
            else if(!settings && confirm==0 && k.qKey.wasPressedThisFrame) Page(false,4);
            else if(settings && index<5 && (k.aKey.wasPressedThisFrame || k.leftArrowKey.wasPressedThisFrame)) Activate(-1);
            else if(k.enterKey.wasPressedThisFrame || k.eKey.wasPressedThisFrame ||
                settings && index<5 && (k.dKey.wasPressedThisFrame || k.rightArrowKey.wasPressedThisFrame)) Activate(1);
        }
    }
}
