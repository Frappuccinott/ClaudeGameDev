using System.Collections.Generic;
using UnityEngine;

namespace StartGate
{
    /// <summary>
    /// Her adaya ve çalışana rastgele isim ile görünüş verir. Aynı kişi kartta, masada ve Demo Day'de aynı görünür.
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
            return look;
        }

        public GameObject Spawn(Employee e, Transform slot, BodyPose pose) => EmployeeFactory.Spawn(Of(e), slot, pose);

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
