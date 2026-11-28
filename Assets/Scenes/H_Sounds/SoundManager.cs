using UnityEngine;

/// <summary>
/// เล่นเสียงเอฟเฟกต์ (ฟริบ / เหยียบผี / ตาย / กดปุ่ม)
/// วางไว้ 1 อันในฉาก แล้วลากไฟล์เสียงใส่ช่อง
/// เรียกจากสคริปต์อื่น เช่น  SoundManager.Play(SoundManager.Instance?.flipSfx);
/// ระดับเสียงรวมถูกคุมโดย Slider ในหน้าตั้งค่าอยู่แล้ว (AudioListener.volume)
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    [Header("เสียงเอฟเฟกต์")]
    public AudioClip flipSfx;
    public AudioClip stompSfx;
    public AudioClip deathSfx;
    public AudioClip buttonSfx;

    [Range(0f, 1f)] public float sfxVolume = 1f;

    AudioSource source;

    void Awake()
    {
        Instance = this;
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
        source.ignoreListenerPause = true;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    /// <summary>เล่นเสียง 1 ครั้ง (ซ้อนกันได้)</summary>
    public static void Play(AudioClip clip)
    {
        if (Instance == null || clip == null) return;
        Instance.source.PlayOneShot(clip, Instance.sfxVolume);
    }

    // ให้ปุ่ม UI เรียกได้จาก On Click
    public void PlayButton() => Play(buttonSfx);
}
