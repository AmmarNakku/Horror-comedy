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
        float pitch, stride, height, stepTimer;

        void Awake()
        {
            motor = GetComponent<CharacterController>();
            height = mata.transform.localPosition.y;
        }

        void Update()
        {
            var keys = Keyboard.current;
            if (keys == null || !shift.Playing || shift.jobs.Monitoring) return;

            var mouse = Mouse.current;
            if (mouse != null && Cursor.lockState == CursorLockMode.Locked)
            {
                Vector2 look = mouse.delta.ReadValue() * sensitivity;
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
                stride += Time.deltaTime * 8;
                stepTimer -= Time.deltaTime;
                if (stepTimer <= 0)
                {
                    steps.pitch = Random.Range(.9f, 1.1f);
                    steps.Play();
                    stepTimer = .395f;
                }
            }
            float y = height + (walking ? .019f * Mathf.Sin(stride) : 0);
            mata.transform.localPosition = Vector3.Lerp(mata.transform.localPosition, Vector3.up * y, Time.deltaTime * 16);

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
