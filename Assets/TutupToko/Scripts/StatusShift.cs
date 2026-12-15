using UnityEngine;
using UnityEngine.UI;
using static TutupToko.ShiftMalam.Tahap;

namespace TutupToko
{
    public class StatusShift : MonoBehaviour
    {
        public ShiftMalam shift;
        public RectTransform panel, tombol, pesan, suara;
        public Text label, kunci, tanda;
        public Image[] tahap;
        public Image[] penandaTahap;
        public Image ikonTugas;
        public Sprite centang, titikAktif;
        public Sprite ikonStok, ikonKulkas, ikonSapu, ikonCctv, ikonKunci, ikonLampu, ikonPintu;
        public Image titik, tahan;
        public Color emas, pucat, hijau;
        public AudioSource cek;
        int last = -1;
        bool tampilBeres;
        string lastPrompt, lastMessage, lastSound;
        float since;

        public static int Langkah(ShiftMalam s)
        {
            if (s.Stage<=Stok) return 0;
            if (s.Stage<=Rapikan) return 1+s.jobs.Selesai;
            if (s.Stage<Gudang) return 4;
            return s.Stage<Akhir ? 5:6;
        }

        void LateUpdate()
        {
            int done=Langkah(shift);
            if (done!=last)
            {
                tampilBeres=last>=0 && done>last;
                if(tampilBeres) cek.Play();
                last=done;
                since=Time.time;
                label.text=done==6 ? "TOKO TUTUP" : "SHIFT MALAM";
                for(int i=0;i<tahap.Length;i++)
                {
                    tahap[i].color=i<done ? hijau : i==done ? emas : new Color(.08f,.12f,.11f);
                    var penanda=penandaTahap[i];
                    penanda.enabled=i<=done;
                    penanda.sprite=i<done ? centang : titikAktif;
                }
            }
            var ikon=IkonSaatIni();
            if(ikonTugas.sprite!=ikon) ikonTugas.sprite=ikon;
            float t=Time.time-since;
            if(t<2) panel.anchoredPosition=new Vector2(32-21*Mathf.Exp(-9*t),-28);
            tanda.gameObject.SetActive(tampilBeres && t<1.7f);
            if(t<1.7f) tanda.color=new Color(.19f,.30f,.20f,Mathf.Clamp01((1.7f-t)*3));
            string prompt=shift.Prompt;
            if (lastPrompt!=prompt)
            {
                lastPrompt=prompt;
                tombol.gameObject.SetActive(prompt.Length>0);
                var text=shift.prompt;
                string key=prompt.StartsWith("E   ") ? "E" : prompt.StartsWith("Tahan E") ? "Tahan E" : "";
                kunci.transform.parent.gameObject.SetActive(key.Length!=0);
                kunci.text=key;
                float w=key.Length==0 ? 0 : key.Length==1 ? 42 : 92;
                ((RectTransform)kunci.transform.parent).sizeDelta=new Vector2(w-8,31);
                text.text=key.Length==0 ? prompt : prompt.Substring(key.Length).TrimStart();
                text.rectTransform.anchoredPosition=new Vector2(w+13,0);
                tombol.sizeDelta=new Vector2(w+28+text.preferredWidth,46);
                titik.color=key.Length!=0 ? emas : pucat;
                titik.rectTransform.sizeDelta=Vector2.one*(key.Length!=0 ? 7:4);
            }
            tahan.rectTransform.sizeDelta=new Vector2(tombol.rect.width*Mathf.Clamp01(shift.jobs.SweepProgress),3);
            if(lastMessage!=shift.message.text)
            {
                lastMessage=shift.message.text;
                Fit(pesan,shift.message);
            }
            if(lastSound!=shift.caption.text)
            {
                lastSound=shift.caption.text;
                Fit(suara,shift.caption);
            }
            titik.gameObject.SetActive(!shift.jobs.Monitoring && !shift.player.hands.Hidden);
        }

        Sprite IkonSaatIni()
        {
            var stage=shift.Stage;
            if(stage<=BeresStok) return ikonStok;
            if(stage==Rapikan)
            {
                return shift.jobs.Sekarang switch
                {
                    Pekerjaan.Tugas.Kulkas => ikonKulkas,
                    Pekerjaan.Tugas.Lantai => ikonSapu,
                    _ => ikonCctv
                };
            }
            if(stage<Gudang) return ikonKunci;
            if(stage==Gudang) return ikonLampu;
            return ikonPintu;
        }

        static void Fit(RectTransform box, Text text)
        {
            box.gameObject.SetActive(text.text.Length>0);
            box.sizeDelta=new Vector2(text.preferredWidth+34,box.sizeDelta.y);
        }
    }
}
