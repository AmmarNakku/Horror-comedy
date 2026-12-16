using UnityEngine;
using UnityEngine.AI;

namespace TutupToko
{
    [RequireComponent(typeof(Boneka))]
    public class Jelajah : MonoBehaviour
    {
        public enum Perilaku { Mengikuti, Mengintip, Terkejut, Bersembunyi, Menyelidiki, Menari }
        public Transform[] persembunyian;
        public ShiftMalam shift;
        public float jarakIkut = 2.1f;
        public Perilaku State { get; private set; }
        public bool Dancing => State == Perilaku.Menari;
        public bool Interested => target && Time.time < interestedUntil;
        public Transform Cover { get; private set; }

        Boneka doll;
        Barang target;
        float interestedUntil, deadline, nextDecision;
        Vector3 destination;

        void Awake() => doll = GetComponent<Boneka>();

        public void Hear(Barang source)
        {
            target = source;
            interestedUntil = Time.time + 15;
            doll.curiosity = 1;
        }

        public void ResetState()
        {
            State = Perilaku.Mengikuti;
            Cover = null;
            deadline = nextDecision = 0;
            doll.Frozen = doll.Reaching = false;
        }

        Transform FindCover(Vector3 eye)
        {
            Transform best = null;
            float shortest = float.PositiveInfinity;
            foreach (var spot in persembunyian)
            {
                if (!spot || (spot.position - eye).sqrMagnitude < 5) continue;
                Vector3 face = spot.position + Vector3.up * 1.66f;
                if (!Physics.Linecast(eye, face, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)) continue;
                float cost = Vector3.Distance(spot.position,transform.position) + Random.value * 1.3f;
                if (cost >= shortest || !doll.CanReach(spot.position)) continue;
                shortest = cost;
                best = spot;
            }
            return best;
        }

        public void Sembunyi()
        {
            Cover=FindCover(shift.player.mata.transform.position);
            doll.Frozen=doll.Reaching=false;
            if (!Cover) { ResetState(); return; }
            State=Perilaku.Bersembunyi;
            deadline=Time.time+4.5f;
        }

        public void Think(bool watched)
        {
            if (shift.sutradara.Lihat(watched)) return;
            var player = shift.player;
            Vector3 eye = player.mata.transform.position;
            Vector3 pos = player.transform.position;
            if (State == Perilaku.Terkejut)
            {
                doll.Face(pos);
                if (Time.time < deadline) return;
                Cover = FindCover(eye);
                if (!Cover && watched) return;
                doll.Frozen = false;
                State = Cover ? Perilaku.Bersembunyi : Perilaku.Mengikuti;
                deadline = Time.time + 4.5f;
            }
            if (State == Perilaku.Bersembunyi)
            {
                bool reached = doll.Go(Cover,true);
                if (reached) doll.Face(pos);
                if (Time.time < deadline && (!reached || !watched)) return;
                ResetState();
            }
            if (watched && !Dancing)
            {
                State = Perilaku.Terkejut;
                deadline = Time.time + .45f + doll.Hesitation;
                doll.Startle();
                doll.Reaching = false;
                doll.Frozen = true;
                shift.Sound(shift.sting,"Kain berdesir");
                return;
            }
            if (Interested && !target.Held)
            {
                Vector3 point = target.transform.position;
                Vector3 offset = transform.position - point;
                offset.y = 0;
                State = Perilaku.Menyelidiki;
                if (offset.magnitude > 1.15f || Physics.Linecast(doll.head.position,point + Vector3.up*.38f,
                    Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))
                {
                    doll.WalkTo(point);
                    return;
                }
                doll.Face(point);
                if (target.Music)
                {
                    State = Perilaku.Menari;
                    interestedUntil = Time.time + 2;
                }
                else if (target.jenis == Barang.Jenis.Camilan && !watched)
                {
                    shift.Sound(target.impact,"Bungkus berdesir");
                    target.gameObject.SetActive(false);
                    target = null;
                    shift.Notice("Lho... keripikku?");
                }
                else doll.Reaching = true;
                return;
            }
            doll.Reaching = false;
            if (Time.time >= nextDecision)
            {
                nextDecision = Time.time + .43f;
                float distance = jarakIkut + doll.fear - doll.confidence * .75f;
                destination = pos - player.transform.forward * distance;
                if (!NavMesh.SamplePosition(destination,out var behind,1.1f,NavMesh.AllAreas))
                    destination = pos;
                else destination = behind.position;
                State = Perilaku.Mengikuti;
            }
            if ((transform.position-pos).sqrMagnitude < 2 || doll.WalkTo(destination))
            {
                State = Perilaku.Mengintip;
                doll.Face(pos);
            }
        }
    }
}
