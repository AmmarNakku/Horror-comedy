using UnityEngine;
using UnityEngine.InputSystem;

namespace TutupToko
{
    [RequireComponent(typeof(CharacterController))]
    public class Penjaga : MonoBehaviour
    {
        public Camera mata;
        public ShiftMalam shift;
        public float speed = 2.65f;
        [Range(.02f, .35f)] public float sensitivity = .115f;
        public float reach = 2.45f;
        public AudioSource steps;
        public Tangan hands;
        CharacterController motor;
        public bool gerak = true;
        public AudioClip ubin, semen, teras;
        public float batasGudang = 6f, batasTeras = -6;
        float pitch, stride, height, stepTimer, weight;

        void Awake()
        {
            motor = GetComponent<CharacterController>();
            height = mata.transform.localPosition.y;
        }

        void Update()
        {
            var keys = Keyboard.current;
            if (keys == null || !shift.Playing || shift.jobs.Monitoring) return;

            Vector2 turn=Vector2.zero;
            var mouse = Mouse.current;
            if (mouse != null && Cursor.lockState == CursorLockMode.Locked)
            {
                Vector2 look = mouse.delta.ReadValue() * sensitivity;
                turn=look;
                transform.Rotate(0, look.x, 0);
                pitch = Mathf.Clamp(pitch - look.y, -84, 84);
                mata.transform.localRotation = Quaternion.Euler(pitch, 0, 0);
            }
            else if (mouse != null && mouse.leftButton.wasPressedThisFrame)
                Cursor.lockState = CursorLockMode.Locked;

            Vector3 direction = new Vector3(keys.dKey.ReadValue() - keys.aKey.ReadValue(), 0,
                keys.wKey.ReadValue() - keys.sKey.ReadValue());
            var motion = transform.TransformDirection(direction.normalized) * speed;
            motor.Move((motion + Vector3.down * 3) * Time.deltaTime);
            bool walking = motion.sqrMagnitude > 0 && new Vector2(motor.velocity.x, motor.velocity.z).magnitude > .25f;
            if (walking)
            {
                stride += Time.deltaTime * Mathf.PI/.395f;
                stepTimer -= Time.deltaTime;
                if (stepTimer <= 0)
                {
                    float z=transform.position.z;
                    steps.clip=z>batasGudang ? semen : z<batasTeras ? teras : ubin;
                    steps.pitch = Random.Range(.9f, 1.1f);
                    steps.Play();
                    stepTimer = .395f;
                }
            }
            weight=Mathf.MoveTowards(weight,walking ? 1:0,Time.deltaTime*5.5f);
            float bob = gerak ? weight:0;
            mata.transform.localPosition = new Vector3(.012f*Mathf.Sin(stride)*bob,
                height - .013f*Mathf.Cos(2*stride)*bob,0);
            hands.Gerak(stride,bob,turn);

            var item = Target(out var hit);
            if (hands.Handle(keys,hit,item)) return;
            shift.ShowPrompt(item);
            if (item && keys.eKey.wasPressedThisFrame) shift.Interact(item);
        }

        public Benda Target() => Target(out _);

        Benda Target(out RaycastHit hit)
        {
            var eye = mata.transform;
            if (Physics.Raycast(eye.position, eye.forward, out hit, reach, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide))
                return hit.collider.GetComponentInParent<Benda>();
            return null;
        }
    }
}
