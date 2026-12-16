using UnityEngine;
using static TutupToko.ShiftMalam.Tahap;

namespace TutupToko
{
    public class Sutradara : MonoBehaviour
    {
        public ShiftMalam shift;
        public AudioSource langkah, ketuk, kaleng, cegukan;
        public Transform[] asalSuara;
        public Transform kalengJatuh;
        [Min(4)] public float jedaMin = 12;
        [Min(6)] public float jedaMax = 21;
        [Min(.3f)] public float tatapan = .7f;
        [System.NonSerialized] public bool watched;
        public enum Adegan { Tenang, Langkah, SalahRak, Silau, Menyapa }
        public Adegan Aktif { get; private set; }
        public int Kejadian { get; private set; }

        float next, started, gaze, reactionAt;
        int beat;
        bool lastWasCan;
        Vector3 start, direction;
        Quaternion rot;

        public void Cut()
        {
            gaze = 0;
            if (shift.doll.Sapa) shift.doll.Frozen=false;
            shift.doll.Sapa = false;
            if (Aktif!=Adegan.Tenang) Rest();
            next = Mathf.Max(next,Time.time+5);
        }

        void Rest()
        {
            kalengJatuh.gameObject.SetActive(false);
            shift.doll.Sapa = false;
            Aktif = Adegan.Tenang;
            next = Time.time+Random.Range(jedaMin,Mathf.Max(jedaMin,jedaMax));
        }

        void Begin(Adegan scene)
        {
            Aktif = scene;
            started = Time.time;
            beat = 0;
            Kejadian++;
        }

        // Only take over the doll during free roaming. Scripted routes always win.
        public bool Lihat(bool seen)
        {
            var d=shift.doll;
            if (Aktif==Adegan.Menyapa)
            {
                d.Face(shift.player.transform.position);
                return true;
            }
            if (!seen || d.roam.Interested || d.roam.Dancing || Aktif!=Adegan.Tenang || Time.time<reactionAt)
            {
                gaze=0;
                return false;
            }
            gaze+=Time.deltaTime;
            if (gaze<tatapan) return false;
            gaze=0;
            reactionAt=Time.time+18;
            if (shift.jobs.Berbagi || d.confidence>.48f || Random.value<.45f)
            {
                Begin(Adegan.Menyapa);
                d.Sapa=true;
                d.Frozen=true;
                cegukan.transform.position=d.head.position;
                shift.Sound(cegukan,"Cegukan kecil");
            }
            else
            {
                Begin(Adegan.Silau);
                shift.ambience.Flicker();
                d.roam.Sembunyi();
            }
            return true;
        }

        public void Tick()
        {
            var stage=shift.Stage;
            if (shift.jobs.Monitoring || shift.player.hands.Hidden || shift.doll.roam.Dancing)
            {
                if (Aktif!=Adegan.Tenang) Cut();
                return;
            }
            float t=Time.time-started;
            switch(Aktif)
            {
                case Adegan.Menyapa:
                    if (t>.48f && beat==0)
                    {
                        beat++;
                        if(shift.message.text.Length==0) shift.Notice("Dia... mengangguk?",2);
                    }
                    if (t>1.65f) { shift.doll.roam.Sembunyi(); Rest(); }
                    return;
                case Adegan.Silau:
                    if (t>1) Rest();
                    return;
                case Adegan.Langkah:
                    if (beat<3 && t>beat*.41f)
                    {
                        langkah.transform.position=Vector3.MoveTowards(langkah.transform.position,shift.player.transform.position,.52f);
                        langkah.pitch=.82f+.08f*beat++;
                        if (beat==1) shift.Sound(langkah,"Ada desir kain");
                        else langkah.Play();
                    }
                    if (t>1.45f && beat==3)
                    {
                        beat++;
                        ketuk.transform.position = langkah.transform.position;
                        shift.Sound(ketuk,"Ketukan di rak");
                        if(!watched) shift.ambience.Flicker();
                    }
                    if (t>2.4f) Rest();
                    return;
                case Adegan.SalahRak:
                    float u = Mathf.Clamp01(t/1.45f);
                    float dist = 1.4f*(2*u-u*u);
                    kalengJatuh.SetPositionAndRotation(start+direction*dist,Quaternion.AngleAxis(dist*739,Vector3.Cross(Vector3.up,direction))*rot);
                    if (t>1.45f && beat==0)
                    {
                        beat++;
                        if(shift.message.text.Length==0) shift.Notice("Oh, kaleng. Kirain kepalanya.",2.4f);
                    }
                    if (t>2.3f && !InView(kalengJatuh.position)) Rest();
                    return;
            }
            if (Time.time<next || shift.message.text.Length!=0 || shift.doll.roam.Interested) return;
            if (!(stage==Persiapan || stage==Stok || shift.jobs.BolehGanggu || stage==Gudang)) return;
            if (watched) return;
            if (!lastWasCan && (Kejadian>0 || Random.value<.36f) && Roll()) return;
            var pos=shift.player.transform.position;
            var point=asalSuara[Random.Range(0,asalSuara.Length)];
            foreach(var spot in asalSuara)
                if (!InView(spot.position) && (spot.position-pos).sqrMagnitude<(point.position-pos).sqrMagnitude) point=spot;
            langkah.transform.position=point.position;
            lastWasCan=false;
            Begin(Adegan.Langkah);
        }

        bool InView(Vector3 point)
        {
            var p=shift.player.mata.WorldToViewportPoint(point);
            return p.z>0 && p.x>0 && p.x<1 && p.y>0 && p.y<1;
        }

        bool Roll()
        {
            var p=shift.player.transform;
            direction=p.right*(Random.value<.5f ? 1:-1);
            start=p.position+p.forward*1.85f-direction*.7f;
            start.y=.081f;
            if(InView(start)) return false;
            if(Physics.CheckCapsule(start,start+direction*1.4f,.076f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)
                || Physics.Linecast(shift.player.mata.transform.position,start,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)) return false;
            rot = Quaternion.LookRotation(direction,Vector3.Cross(Vector3.up,direction));
            kalengJatuh.SetPositionAndRotation(start,rot);
            kalengJatuh.gameObject.SetActive(true);
            kaleng.transform.position=start;
            shift.Sound(kaleng,"Kaleng menggelinding");
            lastWasCan=true;
            Begin(Adegan.SalahRak);
            return true;
        }
    }
}
