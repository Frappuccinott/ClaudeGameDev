using UnityEngine;

/// <summary>
/// Arka plan müziğini döngüde çalar. Sahneye elle eklemek gerekmez, oyun açılınca kendini kurar.
/// Sahne değişince kesilmez; ses Time.timeScale'e uymadığı için durdurma ve hızlandırma müziği etkilemez.
/// </summary>
public class MusicPlayer : MonoBehaviour
{
    const string ClipPath = "Audio/OfficeTheme";
    const float LoudestVolume = 0.5f;
    const int DefaultLevel = 7;             // 0,35
    public const int MaxLevel = 10;
    const string MutedKey = "MusicMuted", LevelKey = "MusicLevel";

    static AudioSource source;

    /// <summary>Müzik kapalı mı. Seçim kaydedilir, oyun yeniden açılınca hatırlanır.</summary>
    public static bool Muted
    {
        get => PlayerPrefs.GetInt(MutedKey, 0) == 1;
        set
        {
            PlayerPrefs.SetInt(MutedKey, value ? 1 : 0);
            if (source != null) source.mute = value;
        }
    }

    /// <summary>Müziğin ses düzeyi, 0 ile MaxLevel arası. Seçim kaydedilir.</summary>
    public static int Level
    {
        get => PlayerPrefs.GetInt(LevelKey, DefaultLevel);
        set
        {
            PlayerPrefs.SetInt(LevelKey, Mathf.Clamp(value, 0, MaxLevel));
            if (source != null) source.volume = Volume;
        }
    }

    static float Volume => LoudestVolume * Level / MaxLevel;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Install()
    {
        var clip = Resources.Load<AudioClip>(ClipPath);
        if (clip == null)
        {
            Debug.LogWarning($"Müzik bulunamadı: Resources/{ClipPath}");
            return;
        }

        var player = new GameObject("MusicPlayer").AddComponent<MusicPlayer>();
        DontDestroyOnLoad(player.gameObject);

        source = player.gameObject.AddComponent<AudioSource>();
        source.clip = clip;
        source.loop = true;
        source.volume = Volume;
        source.spatialBlend = 0f;
        source.mute = Muted;
        source.Play();
    }
}
