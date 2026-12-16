using UnityEngine;
using UnityEngine.AI;

namespace TutupToko
{
    public class Boneka : MonoBehaviour
    {
        public Transform torso, head, grip;
        public AudioSource footsteps;
        public Transform[] route;
        public Transform peek, copy, gap, hiding;
        public Jelajah roam;
        public float walkSpeed = 1.55f;
        public float runSpeed = 3.6f;
        [Range(0,1)] public float curiosity = .4f;
        [Range(0,1)] public float confidence = .42f;
        [Range(0,1)] public float fear;
        public float Hesitation => .75f + fear * .85f - curiosity * .48f;

        public void Startle()
        {
            fear = Mathf.Min(1, fear + .32f);
            confidence = Mathf.Max(.1f, confidence - .12f);
        }

        public void Befriend()
        {
            confidence = Mathf.Min(1, confidence + .2f);
            fear *= .5f;
        }

        float walking, stride, stepTimer, stare, drift;
        Vector3 rest;
        public bool Reaching { get; set; }
        public bool Sapa { get; set; }
        public bool Frozen { get; set; }

        NavMeshPath path, probe;
        readonly Vector3[] corners = new Vector3[48];
        int corner, length;
        float retryAt;
        Vector3 lastGoal = Vector3.positiveInfinity;

        void Awake()
        {
            path = new NavMeshPath();
            probe = new NavMeshPath();
            rest = torso.localPosition;
        }

        public bool Seen(Camera camera)
        {
            var eye = camera.transform;
            Vector3 delta = head.position - eye.position;
            bool clear = Vector3.Dot(delta.normalized, eye.forward) > .835f &&
                !Physics.Linecast(eye.position, head.position, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            float dt = Time.deltaTime;
            fear = Mathf.MoveTowards(fear,0,dt*.04f);
            curiosity = Mathf.MoveTowards(curiosity,clear ? .12f : 1,dt*.13f);
            stare = clear ? stare + dt : 0;
            return stare > .1f + confidence*.22f;
        }

        public void Face(Vector3 point)
        {
            Vector3 delta = point - transform.position;
            delta.y = 0;
            if (delta.sqrMagnitude > .001f)
                transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(delta), Time.deltaTime * 420);
        }

        bool Route(Vector3 goal, NavMeshPath result)
        {
            goal.y = 0;
            return NavMesh.SamplePosition(transform.position,out var origin,1.1f,NavMesh.AllAreas)
                && NavMesh.SamplePosition(goal,out var end,1.25f,NavMesh.AllAreas)
                && NavMesh.CalculatePath(origin.position,end.position,NavMesh.AllAreas,result)
                && result.status == NavMeshPathStatus.PathComplete;
        }

        public bool CanReach(Vector3 goal) => Route(goal,probe);
        public bool Go(Transform goal, bool run = false) => WalkTo(goal.position,run);

        public bool WalkTo(Vector3 goal, bool run = false)
        {
            if ((lastGoal-goal).sqrMagnitude > .01f || length == 0 && Time.time > retryAt)
            {
                lastGoal = goal;
                retryAt = Time.time + .4f;
                corner = 0;
                length = Route(goal,path) ? path.GetCornersNonAlloc(corners) : 0;
                for(int i=0;i<length;i++) corners[i].y = 0;
            }
            if (length == 0) return false;
            while (corner < length && (corners[corner]-transform.position).sqrMagnitude < .0025f) corner++;
            if (corner >= length) return true;
            Face(corners[corner]);
            walking = run ? 1.65f : 1;
            transform.position = Vector3.MoveTowards(transform.position, corners[corner],
                (run ? runSpeed + fear : walkSpeed * (.85f + .32f * confidence)) * Time.deltaTime);
            stepTimer -= Time.deltaTime;
            if (stepTimer <= 0)
            {
                footsteps.pitch = Random.Range(.86f,1.08f);
                footsteps.Play();
                stepTimer = .64f / walking;
            }
            return false;
        }

        void LateUpdate()
        {
            if (Time.timeScale == 0) return;
            float blend = 1 - Mathf.Exp(-12 * Time.deltaTime);
            drift = Mathf.Lerp(drift, walking, blend);
            stride += Time.deltaTime * (2.7f + drift * 2f);
            float bob = Frozen ? .013f : .054f;
            Vector3 offset = Vector3.up * (Mathf.Sin(stride) * bob + drift * .06f);
            Vector3 tilt = new Vector3(drift * 7f, 0, Mathf.Sin(stride) * (2f + drift * 2f));
            if (Reaching)
            {
                tilt.x = 14f;
                offset.z = .11f;
            }
            if (Sapa)
            {
                tilt = new Vector3(Mathf.Sin(Time.time * 11f) * 13f, 0, 9f);
                offset.y += .1f;
            }
            else if (roam.Dancing)
            {
                float beat = Time.time * 10.47f;
                tilt = new Vector3(3f, Mathf.Sin(beat * .5f) * 17f, Mathf.Sin(beat) * 18f);
                offset += new Vector3(Mathf.Sin(beat) * .1f, Mathf.Abs(Mathf.Sin(beat)) * .11f, 0);
            }
            else if (Frozen) tilt = new Vector3(-7f, 0, -9f);
            torso.localPosition = Vector3.Lerp(torso.localPosition, rest + offset, blend);
            torso.localRotation = Quaternion.Slerp(torso.localRotation, Quaternion.Euler(tilt), blend);
            walking = 0;
        }
    }
}
