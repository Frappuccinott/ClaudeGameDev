using UnityEngine;

namespace StartGate
{
    /// <summary>
    /// Kim hangi masada oturuyor. Masa sırası Employee.Desk'tir, 0 kurucu.
    /// Masası, sandalyesi ve bilgisayarı tamam olan boş yerler sırayla dağıtılır. Market olmayan sahnede hazır yerler (OfficeSpots) kullanılır.
    /// </summary>
    public static class Workplaces
    {
        static readonly Furniture[] desks = new Furniture[GameConfig.MaxTeam];
        static readonly Pose[] seats = new Pose[GameConfig.MaxTeam];
        static bool active;

        /// <summary>BuildMode açılınca true: masaları artık oyuncu koyuyor.</summary>
        public static void SetActive(bool on)
        {
            active = on;
            System.Array.Clear(desks, 0, desks.Length);
        }

        /// <summary>Oturacağı yer. Yeri yoksa false.</summary>
        public static bool TryGetSeat(int desk, out Pose seat)
        {
            seat = active ? seats[desk] : OfficeSpots.Desks[desk];
            return !active || desks[desk] != null;
        }

        /// <summary>Boş yerleri dağıtır, eşyaların etkisini GameState'e yazar. Birinin yeri değiştiyse true.</summary>
        public static bool Refresh(GameState state)
        {
            if (!active) return false;
            bool changed = false;
            for (int i = 0; i < desks.Length; i++)
            {
                if (ReferenceEquals(desks[i], null)) continue;
                if (IsUsed(state, i) && desks[i] != null && desks[i].isActiveAndEnabled && desks[i].IsWorkplace) continue;
                desks[i] = null;
                changed = true;
            }

            changed |= Seat(state, 0);
            foreach (var e in state.Team)
            {
                changed |= Seat(state, e.Desk);
                e.HasWorkplace = desks[e.Desk] != null;
            }
            return changed;
        }

        static bool IsUsed(GameState state, int desk)
        {
            if (desk == 0) return true;
            foreach (var e in state.Team) if (e.Desk == desk) return true;
            return false;
        }

        static bool Seat(GameState state, int desk)
        {
            bool changed = false;
            if (desks[desk] == null)
            {
                desks[desk] = Free();
                changed = desks[desk] != null;
            }

            var table = desks[desk];
            state.SetGear(desk, Furniture.DeskGroup, table != null ? table.Level : 0);
            state.SetGear(desk, Furniture.ChairGroup, table != null ? table.Part(Furniture.ChairGroup).Level : 0);
            state.SetGear(desk, Furniture.PcGroup, table != null ? table.Part(Furniture.PcGroup).Level : 0);
            if (table == null) return changed;

            var seat = table.Seat;
            if (seat.position != seats[desk].position || seat.rotation != seats[desk].rotation) changed = true;
            seats[desk] = seat;
            return changed;
        }

        static Furniture Free()
        {
            foreach (var f in Furniture.All)
                if (System.Array.IndexOf(desks, f) < 0 && f.IsWorkplace) return f;
            return null;
        }

        /// <summary>Oturacak yeri olmayan varsa oyuncuya uyarı, yoksa null.</summary>
        public static string Warning(GameManager game)
        {
            if (!active) return null;
            int waiting = desks[0] == null ? 1 : 0;
            string who = waiting > 0 ? "Senin" : null;
            foreach (var e in game.State.Team)
            {
                if (desks[e.Desk] != null) continue;
                waiting++;
                if (who == null) who = game.Looks.Of(e).name;
            }
            if (waiting == 0) return null;
            if (waiting > 1) who = waiting + " kişi";

            foreach (var f in Furniture.All)
            {
                if (f.Group != Furniture.DeskGroup || f.IsWorkplace) continue;
                bool chair = f.Part(Furniture.ChairGroup) == null, pc = f.Part(Furniture.PcGroup) == null;
                return $"{who} için masa hazır değil: {(chair && pc ? "sandalye ve bilgisayar" : chair ? "sandalye" : "bilgisayar")} eksik.";
            }
            return $"{who} için oturacak masa yok. Marketten masa, sandalye ve bilgisayar al.";
        }
    }
}
