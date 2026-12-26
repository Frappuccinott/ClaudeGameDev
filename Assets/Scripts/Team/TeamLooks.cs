using System.Collections.Generic;
using UnityEngine;

namespace StartGate
{
    /// <summary>
    /// Her adaya ve çalışana rastgele isim, yaş, kişilik ve görünüş verir. Yaş ile kişilik dengeyi etkilemez. Aynı kişi kartta, masada ve Demo Day'de aynı görünür.
    ///   kart:  looks.Of(aday)          -> isim, gömlek ve saç rengi
    ///   masa:  looks.Spawn(kisi, masaYeri, BodyPose.Sit)
    /// </summary>
    public class TeamLooks
    {
        public readonly EmployeeLook Founder = EmployeeFactory.Roll(Role.Kurucu);
        readonly GameState state;
        readonly Dictionary<int, EmployeeLook> looks = new Dictionary<int, EmployeeLook>();

        public TeamLooks(GameState state) { this.state = state; }

        public EmployeeLook Of(Employee e)
        {
            if (looks.TryGetValue(e.Id, out var look)) return look;
            look = EmployeeFactory.Roll(e.Role, InUse());
            looks[e.Id] = look;
            e.Name = look.name;
            e.Age = CandidateGenerator.RollAge();
            (e.Trait, e.TraitDescription) = CandidateGenerator.PickTrait(UsedTraits());
            return look;
        }

        public GameObject Spawn(Employee e, Transform slot, BodyPose pose) => EmployeeFactory.Spawn(Of(e), slot, pose);

        HashSet<string> UsedTraits()
        {
            var used = new HashSet<string>();
            foreach (var e in state.Team) used.Add(e.Trait);
            foreach (var e in state.Candidates) used.Add(e.Trait);
            return used;
        }

        // Ofistekiler ve karttaki adaylar: yeni gelen bunlardan hiçbirine benzemesin
        List<EmployeeLook> InUse()
        {
            var used = new List<EmployeeLook> { Founder };
            foreach (var e in state.Team) if (looks.TryGetValue(e.Id, out var l)) used.Add(l);
            foreach (var e in state.Candidates) if (looks.TryGetValue(e.Id, out var l)) used.Add(l);
            return used;
        }
    }
}
