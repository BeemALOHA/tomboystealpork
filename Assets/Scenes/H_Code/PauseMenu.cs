using UnityEngine;
using UnityEngine.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// ปุ่มหยุดเกม + หน้าหยุดเกม (เล่นต่อ / เริ่มใหม่ / ตั้งค่า / กลับเมนู)
/// ใส่ไว้ที่ Canvas ของฉากเกม  กด Esc เพื่อหยุด/เล่นต่อได้ด้วย
/// </summary>
public class PauseMenu : MonoBehaviour
{
    public static bool IsPaused { get; private set; }

    [Header("UI")]
    [Tooltip("ปุ่ม || มุมจอ (ซ่อนตอนหยุดเกม)")]
    public GameObject pauseButton;
    public GameObject pausePanel;
    public GameObject settingsPanel;

    [Tooltip("ชื่อฉากเมนูหลัก (ต้องอยู่ใน Build Profiles)")]
    public string mainMenuScene = "MainMenu";

    [Header("เพลงพื้นหลัง")]
    [Tooltip("AudioSource ของเพลงในด่าน (ว่างไว้ = ใช้ Bgm Source จาก SoundManager)")]
    public AudioSource bgmSource;

    AudioSource Bgm => bgmSource != null ? bgmSource
                     : (SoundManager.Instance != null ? SoundManager.Instance.bgmSource : null);

    void Start()
    {
        IsPaused = false;
        if (pausePanel) pausePanel.SetActive(false);
        if (settingsPanel) settingsPanel.SetActive(false);
        if (pauseButton) pauseButton.SetActive(true);

        if (GameManager.Instance != null) GameManager.Instance.OnGameOver += HidePauseButton;
    }

    void OnDestroy()
    {
        IsPaused = false;
        if (GameManager.Instance != null) GameManager.Instance.OnGameOver -= HidePauseButton;
    }

    void Update()
    {
        if (!EscPressed()) return;
        if (settingsPanel && settingsPanel.activeSelf) CloseSettings();
        else if (IsPaused) Resume();
        else Pause();
    }

    // ---------- ปุ่ม ----------
    public void Pause()
    {
        if (GameManager.Instance != null && !GameManager.Instance.IsPlaying) return; // ตายแล้วไม่ต้องหยุด
        IsPaused = true;
        Time.timeScale = 0f;
        if (pausePanel) pausePanel.SetActive(true);
        if (settingsPanel) settingsPanel.SetActive(false);
        if (pauseButton) pauseButton.SetActive(false);

        if (Bgm != null && Bgm.isPlaying) Bgm.Pause();   // หยุดเพลงชั่วคราว
    }

    public void Resume()
    {
        IsPaused = false;
        Time.timeScale = 1f;
        if (pausePanel) pausePanel.SetActive(false);
        if (settingsPanel) settingsPanel.SetActive(false);
        if (pauseButton) pauseButton.SetActive(true);

        if (Bgm != null) Bgm.UnPause();   // เล่นเพลงต่อจากจุดเดิม
    }

    public void Restart()
    {
        IsPaused = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void BackToMenu()
    {
        IsPaused = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuScene);
    }

    public void OpenSettings()
    {
        if (pausePanel) pausePanel.SetActive(false);
        if (settingsPanel) settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        if (settingsPanel) settingsPanel.SetActive(false);
        if (pausePanel) pausePanel.SetActive(true);
    }

    void HidePauseButton()
    {
        if (pauseButton) pauseButton.SetActive(false);
    }

    static bool EscPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Escape);
#endif
    }
}
