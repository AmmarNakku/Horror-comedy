using UnityEngine;
using UnityEngine.AI;

namespace TutupToko
{
    public class Boneka : MonoBehaviour
    {
        public Transform torso, head, leftArm, rightArm, leftLeg, rightLeg, grip;
        public AudioSource footsteps;
        public Transform[] route;
        public Transform peek, copy, gap, hiding;
        public Transform[] eyelids, elbows, knees;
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

        float walking, stride, stepTimer, stare;
        Vector3 rest;
        public bool Reaching { get; set; }
        public bool Sapa { get; set; }
        public bool Frozen { get; set; }

        NavMeshPath path, probe;
        readonly Vector3[] corners = new Vector3[48];
        int corner, length;
        float blinkAt, retryAt;
        Vector3 lastGoal = Vector3.positiveInfinity;

        void Awake()
        {
            path = new NavMeshPath();
            probe = new NavMeshPath();
            rest = torso.localPosition;
            blinkAt = Time.time + 3;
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
                stepTimer = .51f / walking;
            }
            return false;
        }

        void LateUpdate()
        {
            if (Time.timeScale == 0) return;
            stride += Time.deltaTime * walking * 6.2f;
            float sway = Mathf.Sin(stride) * walking;
            float breath = Mathf.Sin(Time.time * 2.5f);
            bool dance = roam && roam.Dancing;
            float beat = dance ? Mathf.Sin(Time.time * 10.47f) : 0;
            if(Time.time > blinkAt+.16f) blinkAt = Time.time + Random.Range(2.3f,5f);
            float blink = 1 - Mathf.Clamp01(Mathf.Abs(Time.time-blinkAt-.08f)/.08f);
            foreach(var lid in eyelids)
                lid.localScale = new Vector3(1,Frozen ? 1.11f : 1-.94f*blink,1);
            for(int i=0;i<knees.Length;i++)
            {
                float lift = i==0 ? sway : -sway;
                knees[i].localRotation = Quaternion.Euler(Mathf.Max(0,lift)*21+Mathf.Abs(beat)*16,0,0);
                elbows[i].localRotation = Quaternion.Euler(Sapa && i==1 ? -75 : dance ? -68 : Reaching ? -5 : -12-Mathf.Abs(lift)*9,0,0);
            }
            torso.localPosition = rest + Vector3.up * (.012f * breath + Mathf.Abs(sway) * .04f);
            leftLeg.localRotation = Quaternion.Euler(23*sway,0,0);
            rightLeg.localRotation = Quaternion.Euler(-23*sway,0,0);
            float blend = 1 - Mathf.Exp(-12 * Time.deltaTime);
            leftArm.localRotation = Quaternion.Slerp(leftArm.localRotation,
                Quaternion.Euler(Frozen ? -17 : Reaching ? -68 : -19*sway,0,dance ? -60+beat*28 : -8),blend);
            rightArm.localRotation = Quaternion.Slerp(rightArm.localRotation,
                Quaternion.Euler(Sapa ? -52 : Frozen ? 56 : Reaching ? -84 : -26 + 13*sway,0,
                    Sapa ? 102+Mathf.Sin(Time.time*14)*19 : dance ? 60+beat*28 : 9),blend);
            head.localRotation = Quaternion.Slerp(head.localRotation,
                Quaternion.Euler(Frozen ? -12 : 4*breath, 8*breath, Frozen ? 24 : -8+3*breath),blend);
            torso.localRotation = Quaternion.Euler(3 * walking, 0, Frozen ? -8 : 3*sway+beat*13);
            walking = 0;
        }
    }
}
