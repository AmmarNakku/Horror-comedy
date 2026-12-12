using UnityEngine;

namespace TutupToko
{
    [RequireComponent(typeof(Rigidbody),typeof(BoxCollider))]
    public class Barang : MonoBehaviour
    {
        public enum Jenis { Kaleng, Radio, Kamera, Camilan, Boneka, Dus }
        public Jenis jenis;
        public AudioSource impact, music;
        public GameObject indikator;
        public bool Held { get; private set; }
        public bool Music => music && music.isPlaying;
        public BoxCollider Shape { get; private set; }

        Rigidbody body;
        Vector3 home;
        Quaternion rotation;
        Transform shelf;
        float lastImpact;

        void Awake()
        {
            Shape = GetComponent<BoxCollider>();
            body = GetComponent<Rigidbody>();
            home = transform.position;
            rotation = transform.rotation;
            shelf = transform.parent;
        }

        public void Pick(Transform hand)
        {
            Held = true;
            body.isKinematic = true;
            Shape.enabled = false;
            transform.SetParent(hand,false);
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;
        }

        public void Put(Vector3 point, Quaternion angle, Vector3 speed)
        {
            transform.SetParent(shelf,true);
            transform.SetPositionAndRotation(point,angle);
            Shape.enabled = true;
            body.isKinematic = false;
            body.position = point;
            body.rotation = angle;
            body.linearVelocity = speed;
            body.angularVelocity = Vector3.zero;
            Held = false;
        }

        public void ToggleRadio()
        {
            if (Music) music.Stop();
            else music.Play();
            indikator.SetActive(Music);
        }

        void OnCollisionEnter(Collision collision)
        {
            if (collision.relativeVelocity.sqrMagnitude < .55f || Time.time < lastImpact + .26f) return;
            impact.pitch = Random.Range(.85f,1.16f);
            impact.Play();
            lastImpact = Time.time;
        }

        void FixedUpdate()
        {
            if (!Held && body.position.y < -2) Put(home,rotation,Vector3.zero);
        }
    }
}
