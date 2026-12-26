using System.Collections.Generic;
using UnityEngine;

namespace StartGate
{
    /// <summary>
    /// Ofisteki bir kişinin davranışı. OfficeView "şuraya git, orada şunu yap" der (Go / Place),
    /// kişi yolu bulur, yürür, oturur. Masadayken arada düşünür ya da kısa mola verir.
    /// </summary>
    public class PersonBrain : MonoBehaviour
    {
        public enum Task { Work, Wait, Meeting, Stage, Leave }

        const float Pace = 1.9f, TurnSpeed = 540, StepRate = 1.35f;
        static PersonBrain onBreak;                       // aynı anda tek kişi mola verir

        readonly Queue<Vector3> path = new Queue<Vector3>();
        PersonRig rig;
        Pose seat;
        bool sits = true;
        Task task;
        float delay, timer, breakLeft;
        bool walking, away;

        public bool Arrived => !walking && delay <= 0;

        public void Init(PersonRig r) { rig = r; timer = Random.Range(6f, 16f); }

        /// <summary>Yürümeden yerleştirir: oyun başı ve Demo Day.</summary>
        public void Place(Pose spot, Task t, bool sitting = true)
        {
            EndBreak();
            path.Clear(); walking = false; delay = 0;
            seat = spot; task = t; sits = sitting;
            transform.SetPositionAndRotation(spot.position, spot.rotation);
            Act(0);
        }

        /// <summary>Dışarıdan gelir: kapı, turnike, koridor, ofis kapısı, sonra yeri.</summary>
        public void Enter(Pose spot, Task t, float wait)
        {
            transform.position = OfficePaths.Street;
            seat = spot; task = t; sits = true; delay = wait;
            path.Clear();
            foreach (var p in OfficePaths.FromStreet) path.Enqueue(p);
            AddPath(OfficeSpots.OfficeDoor, spot.position);
            walking = true;
            rig.Play(Move.Idle);
        }

        /// <summary>Bulunduğu yerden yeni yerine yürür.</summary>
        public void Go(Pose spot, Task t, float wait = 0)
        {
            bool same = seat.position == spot.position && !away;
            EndBreak();
            seat = spot; task = t; sits = true;
            if (same) { if (!walking) Act(0.4f); return; }     // yeri değişmedi, sadece işi değişti
            delay = wait;
            bool outside = transform.position.x > 4.2f || transform.position.z < -4;
            if (outside) { AddToQueueEnd(spot.position); }
            else { path.Clear(); AddPath(transform.position, spot.position); }
            walking = true;
        }

        /// <summary>Ekipten ayrılır: kapıdan çıkar ve kaybolur.</summary>
        public void Leave()
        {
            EndBreak();
            task = Task.Leave;
            path.Clear();
            AddPath(transform.position, OfficeSpots.OfficeDoor);
            for (int i = OfficePaths.FromStreet.Length - 1; i >= 0; i--) path.Enqueue(OfficePaths.FromStreet[i]);
            path.Enqueue(OfficePaths.Street);
            walking = true; delay = 0;
        }

        // Daha koridordayken hedefi değişti: koridoru bitirsin, ofis kapısından yeni yerine dönsün
        void AddToQueueEnd(Vector3 target)
        {
            var keep = new List<Vector3>();
            foreach (var p in path) { keep.Add(p); if (p == OfficeSpots.OfficeDoor) break; }
            path.Clear();
            foreach (var p in keep) path.Enqueue(p);
            if (!keep.Contains(OfficeSpots.OfficeDoor)) path.Enqueue(OfficeSpots.OfficeDoor);
            AddPath(OfficeSpots.OfficeDoor, target);
        }

        void AddPath(Vector3 from, Vector3 to) { foreach (var p in OfficePaths.Find(from, to)) path.Enqueue(p); }

        void Update()
        {
            float dt = Time.deltaTime;
            if (delay > 0) { delay -= dt; return; }
            if (walking) { Step(dt); return; }
            if (away)
            {
                if ((breakLeft -= dt) <= 0) { AddPath(transform.position, seat.position); EndBreak(); walking = true; }
                return;
            }
            transform.rotation = Quaternion.RotateTowards(transform.rotation, seat.rotation, TurnSpeed * dt);
            if (task == Task.Work || task == Task.Wait) Live(dt);
        }

        void Step(float dt)
        {
            rig.Play(Move.Walk, 0.25f, StepRate);
            float left = Pace * dt;
            while (left > 0 && path.Count > 0)
            {
                var to = path.Peek() - transform.position;
                if (to.magnitude <= left) { left -= to.magnitude; transform.position = path.Dequeue(); continue; }
                transform.position += to.normalized * left;
                left = 0;
                to.y = 0;
                if (to.sqrMagnitude > 1e-4f)
                    transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(to), TurnSpeed * dt);
            }
            if (path.Count > 0) return;
            walking = false;
            if (task == Task.Leave) { Destroy(gameObject); return; }
            if (away) rig.Play(Random.value < 0.5f ? Move.Talk : Move.Idle); else Act(0.45f);
        }

        void Act(float fade)
        {
            if (!sits) rig.Play(task == Task.Stage ? Move.Talk : Move.Idle, fade);
            else if (task == Task.Work) rig.Play(Move.Type, fade);
            else if (task == Task.Meeting) rig.Play(Random.value < 0.5f ? Move.SitTalk : Move.Sit, fade);
            else rig.Play(Move.Sit, fade);
            timer = task == Task.Meeting ? Random.Range(2f, 5f) : Random.Range(8f, 20f);
        }

        // Masadaki küçük hayat: çoğunlukla çalış, arada arkana yaslan, bazen kahveye ya da tahtaya git
        void Live(float dt)
        {
            if ((timer -= dt) > 0) return;
            var game = GameManager.Instance;
            bool tired = game != null && game.State.Energy < 45;
            if (onBreak == null && Random.value < (task == Task.Wait || tired ? 0.45f : 0.2f))
            {
                onBreak = this; away = true;
                breakLeft = Random.Range(3f, 6f);
                bool coffee = game != null && game.State.HasCoffee;
                AddPath(transform.position, coffee ? OfficePaths.Coffee : OfficePaths.Board);
                walking = true;
                return;
            }
            rig.Play(Random.value < 0.7f ? Move.Sit : Move.SitTalk, 0.4f);
            timer = Random.Range(2f, 4f);
            thinking = !thinking;
            if (!thinking) Act(0.4f);
        }
        bool thinking;

        void EndBreak() { away = false; thinking = false; if (onBreak == this) onBreak = null; }
        void OnDestroy() { if (onBreak == this) onBreak = null; }

        void LateUpdate()
        {
            if (task == Task.Meeting && !walking && delay <= 0 && (timer -= Time.deltaTime) <= 0) Act(0.4f); // sırayla konuşurlar
        }
    }

    /// <summary>Ofisin yürüyüş yolları. Masaların ve toplantı masasının arasından geçen elle konmuş noktalar.</summary>
    public static class OfficePaths
    {
        public static readonly Vector3 Street = new Vector3(5.7f, 0, -9.2f);
        public static readonly Vector3[] FromStreet = { OfficeSpots.Walk[0], OfficeSpots.Walk[1], OfficeSpots.Walk[2], OfficeSpots.OfficeDoor };
        public static readonly Vector3 Coffee = new Vector3(-3.35f, 0, 2.95f), Board = new Vector3(-0.95f, 0, 3.1f);

        static readonly List<Vector3> nodes = new List<Vector3>();
        static readonly List<List<int>> links = new List<List<int>>();

        static int Node(float x, float z) { nodes.Add(new Vector3(x, 0, z)); links.Add(new List<int>()); return nodes.Count - 1; }
        static void Link(int a, int b) { links[a].Add(b); links[b].Add(a); }

        static OfficePaths()
        {
            int door = Node(OfficeSpots.OfficeDoor.x, OfficeSpots.OfficeDoor.z);
            int south = Node(1.15f, -3.0f), middle = Node(1.15f, -0.4f), north = Node(1.15f, 2.55f), hall = Node(2.6f, -1.9f);
            Link(door, south); Link(door, hall); Link(south, middle); Link(south, hall); Link(middle, hall); Link(middle, north);

            // Masa sıralarının arkasındaki koridorlar
            int a = south, b = middle, c = north;
            foreach (float x in new[] { 0.2f, -1.4f, -3f })
            {
                int s = Node(x, -3.0f), m = Node(x, -0.4f), n = Node(x, 2.55f);
                Link(a, s); Link(b, m); Link(c, n);
                a = s; b = m; c = n;
            }
            int coffee = Node(Coffee.x, Coffee.z), board = Node(Board.x, Board.z);
            Link(coffee, c); Link(board, Near(new Vector3(-1.4f, 0, 2.55f)));

            // Toplantı masasının çevresi
            var center = new Vector3(2.6f, 0, 0.3f);
            int first = -1, last = -1;
            for (int i = 0; i < 12; i++)
            {
                var p = center + Quaternion.Euler(0, i * 30, 0) * Vector3.forward * 1.42f;
                int r = Node(Mathf.Min(p.x, 3.8f), p.z);
                if (first < 0) first = r; else Link(last, r);
                last = r;
                if (i == 6) Link(r, hall);
                if (i == 9) Link(r, middle);
            }
            Link(last, first);
        }

        static int Near(Vector3 p)
        {
            int best = 0;
            for (int i = 1; i < nodes.Count; i++) if ((nodes[i] - p).sqrMagnitude < (nodes[best] - p).sqrMagnitude) best = i;
            return best;
        }

        /// <summary>En kısa yol (Dijkstra). Son nokta tam hedeftir.</summary>
        public static List<Vector3> Find(Vector3 from, Vector3 to)
        {
            int start = Near(from), end = Near(to), n = nodes.Count;
            var cost = new float[n]; var back = new int[n]; var done = new bool[n];
            for (int i = 0; i < n; i++) { cost[i] = float.MaxValue; back[i] = -1; }
            cost[start] = 0;
            while (true)
            {
                int k = -1;
                for (int i = 0; i < n; i++) if (!done[i] && cost[i] < float.MaxValue && (k < 0 || cost[i] < cost[k])) k = i;
                if (k < 0 || k == end) break;
                done[k] = true;
                foreach (int j in links[k])
                {
                    float d = cost[k] + Vector3.Distance(nodes[k], nodes[j]);
                    if (d < cost[j]) { cost[j] = d; back[j] = k; }
                }
            }
            var path = new List<Vector3> { to };
            for (int i = end; i >= 0; i = back[i]) path.Insert(0, nodes[i]);
            return path;
        }
    }
}
