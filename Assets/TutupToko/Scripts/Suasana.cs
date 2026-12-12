using System.Collections;
using UnityEngine;

namespace TutupToko
{
    public class Suasana : MonoBehaviour
    {
        public ShiftMalam shift;
        public Transform fan, jarum, box, balasan, sisiTeras;
        public AudioSource buzz, tumble, thunder;
        public GameObject neon;
        public Light emergency;
        public bool flicker = true;
        float nextThunder, nextBuzz;
        bool flickering, dark;

        void Start()
        {
            nextThunder = Time.time + Random.Range(8,17);
            nextBuzz = Time.time + Random.Range(17,34);
        }

        void Update()
        {
            if (!shift.Playing) return;
            fan.Rotate(0,180*Time.deltaTime,0, Space.Self);
            jarum.Rotate(0,0,-6*Time.deltaTime);
            if (Time.time > nextThunder)
            {
                thunder.pitch = Random.Range(.8f,1.1f);
                thunder.Play();
                nextThunder = Time.time + Random.Range(26,55);
            }
            if (!dark && Time.time > nextBuzz)
            {
                Flicker();
                nextBuzz = Time.time + Random.Range(22,43);
            }
        }

        public void Flicker()
        {
            if (flicker && !dark && !flickering) StartCoroutine(Neon());
        }

        IEnumerator Neon()
        {
            flickering = true;
            buzz.Play();
            neon.SetActive(false);
            yield return new WaitForSeconds(Random.Range(.22f,.62f));
            if (!dark) neon.SetActive(true);
            flickering = false;
        }

        public void Blackout(bool chase)
        {
            dark = true;
            StartCoroutine(Scare(chase));
        }

        IEnumerator Scare(bool chase)
        {
            yield return new WaitForSeconds(.48f);
            if (chase || Random.value < .5f)
            {
                var start = box.position;
                var end = start + new Vector3(.57f,-1.67f,.12f);
                for (float t=0; t<1; t+=Time.deltaTime*1.6f)
                {
                    box.position = Vector3.Lerp(start,end,t*t);
                    box.localRotation = Quaternion.Euler(0,18,-90*t);
                    yield return null;
                }
                box.position = end;
                shift.Sound(tumble,"Kardus jatuh");
                shift.Notice("Aduh. Dia nabrak dus lagi.");
            }
            else
            {
                emergency.intensity = .15f;
                shift.Sound(shift.sting,"Kayu gemetar");
                yield return new WaitForSeconds(.85f);
                emergency.intensity = 1.15f;
                shift.Notice("Kamu juga takut gelap?");
            }
        }

        public IEnumerator Farewell(bool chase)
        {
            var eye = shift.player.mata.transform;
            // Leave the left side of the frame clear for the shift summary.
            float halfWidth = Mathf.Tan(shift.player.mata.fieldOfView * Mathf.Deg2Rad * .5f) * shift.player.mata.aspect;
            var framing = Quaternion.Euler(0, -Mathf.Atan(halfWidth * .42f) * Mathf.Rad2Deg, 0);
            if (shift.jobs.Berbagi)
            {
                shift.jobs.kalengHadiah.gameObject.SetActive(false);
                balasan.gameObject.SetActive(true);
                var start = balasan.position;
                shift.cans.transform.position = start;
                shift.Sound(shift.cans,"Kaleng menggelinding");
                for(float t=0;t<1;t+=Time.deltaTime)
                {
                    balasan.position = start + Vector3.back * (.95f * (1-(1-t)*(1-t)));
                    balasan.Rotate(720*Time.deltaTime,0,0,Space.World);
                    var look = Quaternion.LookRotation(balasan.position-eye.position) * framing;
                    eye.rotation = Quaternion.RotateTowards(eye.rotation,look,Time.deltaTime*84);
                    yield return null;
                }
            }
            else if (chase)
            {
                var puppet = shift.doll;
                puppet.transform.SetPositionAndRotation(sisiTeras.position,sisiTeras.rotation);
                puppet.Frozen = true;
                for(float t=0;t<1.5f;t+=Time.deltaTime)
                {
                    puppet.Face(eye.position);
                    var look = Quaternion.LookRotation(puppet.head.position-eye.position) * framing;
                    eye.rotation = Quaternion.RotateTowards(eye.rotation,look,Time.deltaTime*90);
                    yield return null;
                }
            }
        }
    }
}
