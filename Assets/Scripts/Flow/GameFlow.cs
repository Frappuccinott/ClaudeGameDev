using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum FlowSpeed { Paused, Normal, Fast }

public enum WorkArea { Code, CharacterDesign, SceneDesign, Animation }

/// <summary>
/// Oyunun akış hızını, tarihini ve dört iş alanının ilerlemesini tutar.
/// Hız Time.timeScale ile verilir, yani karakterin yürümesi de aynı akışa uyar.
/// Sahneye elle eklemek gerekmez, PointerInput olan her sahnede kendini kurar.
/// </summary>
public class GameFlow : MonoBehaviour
{
    const float FastMultiplier = 3f;
    // Bir kişinin her hız puanı için saniyelik ilerleme. Hızı 3 olan tek kişi alanı 100 saniyede bitirir.
    const float RatePerSpeed = 0.01f / 3f;

    // Normal akışta bir gün 2 saniye, bir ay yaklaşık 1 dakika sürer.
    const float SecondsPerDay = 2f;
    // Saat yalnızca mesaiyi gösterir: 09:00'dan 18:00'e kadar, saat başı ilerler.
    const int WorkStartHour = 9;
    const int WorkHours = 9;

    static readonly DateTime StartDate = new DateTime(2026, 1, 1);
    static readonly int AreaCount = Enum.GetValues(typeof(WorkArea)).Length;

    readonly float[] progress = new float[AreaCount];
    // Normal akışta saniyelik ilerleme (1 = tamamı). Ekipte kimsesi olmayan alan 0'dır, ilerlemez.
    readonly float[] rates = new float[AreaCount];
    FlowUI ui;
    float elapsedDays;

    public FlowSpeed Speed { get; private set; }

    /// <summary>Oyundaki tarih ve saat.</summary>
    public DateTime Now { get; private set; } = StartDate.AddHours(WorkStartHour);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Register()
    {
        SceneManager.sceneLoaded -= Install;
        SceneManager.sceneLoaded += Install;
    }

    static void Install(Scene scene, LoadSceneMode mode)
    {
        // GameManager olan sahnede takvim, maaş ve işe alma GameManager'dadır.
        if (FindAnyObjectByType<StartGate.GameManager>() != null) return;
        if (FindAnyObjectByType<PointerInput>() == null || FindAnyObjectByType<GameFlow>() != null) return;
        new GameObject("GameFlow").AddComponent<GameFlow>();
    }

    void Awake()
    {
        ui = gameObject.AddComponent<FlowUI>();
        ui.Create();
        ui.SpeedRequested += SetSpeed;
        SetSpeed(FlowSpeed.Normal);
    }

    void Update()
    {
        AdvanceClock();
        for (int i = 0; i < AreaCount; i++)
        {
            progress[i] = Mathf.Min(1f, progress[i] + rates[i] * Time.deltaTime);
            ui.SetProgress((WorkArea)i, progress[i]);
        }
    }

    void AdvanceClock()
    {
        elapsedDays += Time.deltaTime / SecondsPerDay;
        int day = Mathf.FloorToInt(elapsedDays);
        int hour = WorkStartHour + Mathf.FloorToInt((elapsedDays - day) * WorkHours);
        Now = StartDate.AddDays(day).AddHours(hour);
        ui.SetDate(Now);
    }

    void OnDestroy()
    {
        // timeScale sahne değişince sıfırlanmaz.
        Time.timeScale = 1f;
    }

    public float GetProgress(WorkArea area) => progress[(int)area];

    /// <summary>Kişi kendi alanında çalışmaya başlar. Aynı alandaki kişilerin hızları toplanır.</summary>
    public void AddWorker(Candidate worker) => rates[(int)worker.Area] += worker.Speed * RatePerSpeed;

    public void SetSpeed(FlowSpeed speed)
    {
        Speed = speed;
        Time.timeScale = speed switch
        {
            FlowSpeed.Paused => 0f,
            FlowSpeed.Fast => FastMultiplier,
            _ => 1f
        };
        ui.SetSpeed(speed);
    }
}
