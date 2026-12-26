using System.Collections.Generic;
using UnityEngine;

namespace StartGate
{
    /// <summary>
    /// Oyunun aşamasına göre herkese nerede ne yapacağını söyler, kamerayı oraya çevirir. Yürüme ve oturma PersonBrain'de.
    /// Yeni gelen kapıdan girer, toplantıda herkes masaya yürür, ayrılan kapıdan çıkar.
    /// </summary>
    public class OfficeView : MonoBehaviour
    {
        GameManager game;
        Transform people;
        readonly List<EmployeeLook> jury = new List<EmployeeLook>();
        public IReadOnlyList<EmployeeLook> Jury => jury;

        const int FounderId = -1;
        readonly Dictionary<int, PersonBrain> persons = new Dictionary<int, PersonBrain>();
        readonly List<GameObject> juryBodies = new List<GameObject>();
        bool dirty, onStage;
        float nextEntry;                 // F2 ile birden çok kişi gelirse sırayla girsinler

        public void Init(GameManager manager)
        {
            game = manager;
            for (int i = 0; i < 3; i++) jury.Add(EmployeeFactory.Roll(i % 2 == 0 ? Role.Tasarimci : Role.Programci, jury));
            game.Restarted += Listen;
            Listen();
        }

        void Listen()
        {
            if (people != null) Destroy(people.gameObject);
            people = new GameObject("Ekip").transform;
            persons.Clear();
            juryBodies.Clear();
            onStage = false;
            game.State.PhaseChanged += OnPhase;
            game.State.Joined += _ => dirty = true;
            OnPhase(game.State.Phase);
        }

        void OnPhase(Phase phase)
        {
            dirty = true;
            if (game.View == null) return;
            if (phase == Phase.DemoDay) game.View.ShowStage();
            else if (phase == Phase.ProjeSec || phase == Phase.Uretim) game.View.ShowOffice();
        }

        /// <summary>Ekipten biri ayrılınca çağrılır.</summary>
        public void Refresh() => dirty = true;

        void LateUpdate()
        {
            if (!BuildMode.Placing && Workplaces.Refresh(game.State)) dirty = true;       // eşya kondu, taşındı ya da ekip değişti
            if (!dirty || game.Arriving) return;      // açılışta kurucuyu Arrival getirir
            dirty = false;

            var phase = game.State.Phase;
            var team = game.State.Team;
            bool stage = phase == Phase.DemoDay || phase == Phase.Cikis;

            foreach (int id in new List<int>(persons.Keys))
                if (id != FounderId && !team.Exists(e => e.Id == id))
                {
                    if (persons[id] != null) persons[id].Leave();
                    persons.Remove(id);
                }

            if (stage != onStage)
            {
                foreach (var j in juryBodies) Destroy(j);
                juryBodies.Clear();
                if (stage)
                    for (int i = 0; i < jury.Count; i++)
                    {
                        var j = Create(jury[i]);
                        j.Place(OfficeSpots.Jury[i], PersonBrain.Task.Wait);
                        j.enabled = false;                                   // jüri yerinden kalkmaz
                        juryBodies.Add(j.gameObject);
                    }
            }

            if (stage)
            {
                Of(FounderId, game.Looks.Founder, out _).Place(OfficeSpots.Presenter, PersonBrain.Task.Stage, false);
                for (int i = 0; i < team.Count; i++)
                    Of(team[i].Id, game.Looks.Of(team[i]), out _).Place(OfficeSpots.Audience[i], PersonBrain.Task.Meeting);
                onStage = true;
                return;
            }

            bool meeting = phase == Phase.Toplanti;
            var task = meeting ? PersonBrain.Task.Meeting : phase == Phase.Uretim ? PersonBrain.Task.Work : PersonBrain.Task.Wait;
            Send(FounderId, game.Looks.Founder, 0, meeting, task, false, 0);
            for (int i = 0; i < team.Count; i++)
                Send(team[i].Id, game.Looks.Of(team[i]), team[i].Desk, meeting, task, true, 0.25f * (i + 1));
            onStage = false;
        }

        /// <summary>Açılış: kurucu start noktasında belirir, route ile ofise girer ve masasına oturur.</summary>
        public PersonBrain BringFounder(Vector3 start, IEnumerable<Vector3> route)
        {
            var founder = Of(FounderId, game.Looks.Founder, out _);
            founder.Enter(start, route, OfficeSpots.Desks[0], PersonBrain.Task.Work, 0);
            return founder;
        }

        void Send(int id, EmployeeLook look, int desk, bool meeting, PersonBrain.Task task, bool fromStreet, float wait)
        {
            var spot = OfficeSpots.Meeting[desk];
            bool sits = meeting || Workplaces.TryGetSeat(desk, out spot);
            if (!sits) { spot = OfficeSpots.Waiting[desk]; task = PersonBrain.Task.Wait; }   // masası yok, ayakta bekler
            var p = Of(id, look, out bool isNew);
            if (isNew && fromStreet)
            {
                nextEntry = Mathf.Max(nextEntry, Time.time);
                p.Enter(spot, task, nextEntry - Time.time, sits);
                nextEntry += 2.2f;                       // döner kapıdan teker teker geçsinler
            }
            else if (isNew || onStage) p.Place(spot, task, sits);
            else p.Go(spot, task, wait, sits);
        }

        PersonBrain Of(int id, EmployeeLook look, out bool isNew)
        {
            isNew = !persons.TryGetValue(id, out var p) || p == null;
            if (isNew) persons[id] = p = Create(look);
            return p;
        }

        PersonBrain Create(EmployeeLook look)
        {
            var rig = EmployeeFactory.SpawnRig(look, people);
            var brain = rig.gameObject.AddComponent<PersonBrain>();
            brain.Init(rig);
            return brain;
        }
    }
}
