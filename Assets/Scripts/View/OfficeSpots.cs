using UnityEngine;

namespace StartGate
{
    /// <summary>
    /// Kişilerin durabileceği hazır yerler (BlenderSource/startgate_building.py ile aynı sayılar).
    /// Kullanım: var yer = OfficeSpots.Jury[0]; slot.SetPositionAndRotation(yer.position, yer.rotation);
    /// </summary>
    public static class OfficeSpots
    {
        static Pose At(float x, float y, float z, float rotY) => new Pose(new Vector3(x, y, z), Quaternion.Euler(0, rotY, 0));

        /// <summary>Hazır masalar, oturarak. 0 = kurucu. Market olan sahnede yalnızca kurucununki kullanılır, ötekileri oyuncu koyar (Workplaces).</summary>
        public static readonly Pose[] Desks =
        {
            At(-3, 0, -2.3f, 0), At(-1.4f, 0, -2.3f, 0), At(0.2f, 0, -2.3f, 0), At(-3, 0, 0.7f, 0), At(-1.4f, 0, 0.7f, 0), At(0.2f, 0, 0.7f, 0),
        };

        /// <summary>Masası olmayanın ayakta beklediği yer.</summary>
        public static readonly Pose[] Waiting =
        {
            At(1.2f, 0, -2.2f, 90), At(2.9f, 0, -2.1f, 180), At(2.2f, 0, -2, 180), At(1.7f, 0, -3.3f, 0), At(2.4f, 0, -3.4f, 0), At(3.1f, 0, -3.5f, 0),
        };

        /// <summary>Toplantı masası, oturarak.</summary>
        public static readonly Pose[] Meeting =
        {
            At(3.49f, 0, 0.81f, 240), At(2.6f, 0, 1.33f, 180), At(1.71f, 0, 0.81f, 120), At(1.71f, 0, -0.22f, 60), At(2.6f, 0, -0.73f, 0), At(3.49f, 0, -0.22f, 300),
        };

        /// <summary>Demo Day sahnesi, ayakta (amfi, koridorun sonunda).</summary>
        public static readonly Pose Presenter = At(10.4f, 0, 9.3f, 225);

        /// <summary>Üç jüri, oturarak.</summary>
        public static readonly Pose[] Jury = { At(7.35f, 0, 6.94f, 41), At(7.89f, 0, 6.47f, 41), At(8.43f, 0, 6, 41) };

        /// <summary>Amfide oturan ekip.</summary>
        public static readonly Pose[] Audience =
        {
            At(5.6f, -0.03f, 10.3f, 180), At(6.4f, -0.03f, 10.3f, 180), At(7.4f, 0.43f, 11, 180), At(4.7f, 0.43f, 11, 180), At(6, 0.89f, 11.7f, 180), At(8.1f, 0.89f, 11.7f, 180),
        };

        /// <summary>Kapıdan amfiye yürüyüş yolu: kapı, turnike, ofis kapısı önü, koridor sonu, amfi.</summary>
        public static readonly Vector3[] Walk =
        {
            new Vector3(5.7f, 0, -7.4f), new Vector3(5.1f, 0, -5.6f), new Vector3(5.1f, 0, -2.9f), new Vector3(5.7f, 0, 4.4f), new Vector3(6.6f, 0, 8.6f),
        };

        /// <summary>Koridordan ofise giriş kapısının içi.</summary>
        public static readonly Vector3 OfficeDoor = new Vector3(3.6f, 0, -2.9f);
    }
}
