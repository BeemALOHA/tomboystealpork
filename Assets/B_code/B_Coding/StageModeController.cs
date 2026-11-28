using UnityEngine;
using TMPro;
using UnityEngine.UI;

/// <summary>
/// ตัวคุมโหมดผ่านด่าน:
/// - นับเวลาถอยหลัง แต่แสดงผลเป็น "ระยะทางอีก ... m"
/// - เมื่อถึงเป้าหมาย (เวลาหมด) จะเสกประตูจบด่าน (GoalDoor) ออกมา 2 จุด (เลนบน / เลนล่าง)
/// - เมื่อตัวละครเข้าประตู จะขึ้นหน้าต่าง Win พร้อมโชว์คะแนนรอบนี้
/// </summary>
public class StageModeController : MonoBehaviour
{
    public static StageModeController Instance { get; private set; }

    [Header("ตั้งค่าเวลาและระยะทางของด่าน")]
    [Tooltip("เวลาของด่านนี้ (วินาที)")]
    public float stageDuration = 30f;
    [Tooltip("ตัวคูณแปลงวินาทีเป็นระยะทางที่แสดงผล (เช่น 10 = 30 วินาที แสดงเป็น 300 m)")]
    public float metersPerSecondDisplay = 10f;
    [Tooltip("รูปแบบข้อความระยะทางที่เหลือ ({0} คือตัวเลขระยะทาง)")]
    public string distanceFormat = "ระยะทางอีก {0} m";

    [Header("UI ระยะทางคงเหลือ")]
    public TMP_Text remainingDistanceTMP;
    public Text remainingDistanceLegacy;

    [Header("ประตูจบด่าน (2 จุด: เลนบน / เลนล่าง)")]
    [Tooltip("Prefab ประตูที่มีสคริปต์ GoalDoor แปะอยู่")]
    public GameObject goalDoorPrefab;
    [Tooltip("จุดเสกประตูเลนบน (นอกจอฝั่งขวา)")]
    public Transform doorSpawnPointTop;
    [Tooltip("จุดเสกประตูเลนล่าง (นอกจอฝั่งขวา)")]
    public Transform doorSpawnPointBottom;

    [Header("หน้าต่าง Win และคะแนนรอบนี้")]
    [Tooltip("Panel หน้าต่าง Win ที่ซ่อนไว้ตอนเริ่มด่าน")]
    public GameObject winPanel;
    public TMP_Text winScoreTextTMP;
    public Text winScoreTextLegacy;
    public string winScoreFormat = "คะแนนรอบนี้: {0}";

    private float remainingTime;
    private bool doorSpawned;
    private bool stageCleared;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        remainingTime = Mathf.Max(0f, stageDuration);
        if (winPanel != null)
            winPanel.SetActive(false);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    private void Start()
    {
        UpdateRemainingDistanceUI();
    }

    private void Update()
    {
        if (stageCleared) return;
        if (GameManager.Instance != null && !GameManager.Instance.IsPlaying) return;

        if (remainingTime > 0f)
        {
            remainingTime -= Time.deltaTime;
            if (remainingTime <= 0f)
            {
                remainingTime = 0f;
                SpawnGoalDoors();
            }
            UpdateRemainingDistanceUI();
        }
    }

    private void UpdateRemainingDistanceUI()
    {
        int metersLeft = Mathf.CeilToInt(remainingTime * metersPerSecondDisplay);
        string text = string.Format(distanceFormat, metersLeft);

        if (remainingDistanceTMP != null)
            remainingDistanceTMP.text = text;

        if (remainingDistanceLegacy != null)
            remainingDistanceLegacy.text = text;
    }

    private void SpawnGoalDoors()
    {
        if (doorSpawned) return;
        doorSpawned = true;

        if (goalDoorPrefab == null)
        {
            Debug.LogWarning("StageModeController: ยังไม่ได้ใส่ goalDoorPrefab ใน Inspector");
            return;
        }

        if (doorSpawnPointTop != null)
            Instantiate(goalDoorPrefab, doorSpawnPointTop.position, Quaternion.identity);

        if (doorSpawnPointBottom != null)
            Instantiate(goalDoorPrefab, doorSpawnPointBottom.position, Quaternion.identity);
    }

    /// <summary>
    /// เรียกโดย GoalDoor เมื่อตัวละครชนประตูจบด่าน
    /// </summary>
    public void CompleteStage()
    {
        if (stageCleared) return;
        stageCleared = true;

        int finalScore = GetCurrentRunScore();

        if (ScoreSystem.Instance != null)
            ScoreSystem.Instance.IsScoring = false;

        Time.timeScale = 0f;

        // เสียงชนะ (เล่นได้แม้ timeScale = 0)
        SoundManager.StopBgm();
        SoundManager.Play(SoundManager.Instance?.winSfx);

        if (winPanel != null)
            winPanel.SetActive(true);

        string scoreText = string.Format(winScoreFormat, finalScore);
        if (winScoreTextTMP != null)
            winScoreTextTMP.text = scoreText;
        if (winScoreTextLegacy != null)
            winScoreTextLegacy.text = scoreText;
    }

    private int GetCurrentRunScore()
    {
        if (ScoreSystem.Instance != null)
            return ScoreSystem.Instance.TotalScore;

        if (GameManager.Instance != null)
            return GameManager.Instance.Score;

        return 0;
    }
}