using UnityEngine;

/// <summary>
/// ประตูจบด่าน: เลื่อนเข้าหาตัวละครตามความเร็วโลก และเรียก Win เมื่อตัวละครชน
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class GoalDoor : MonoBehaviour
{
    [Tooltip("ความเร็วสำรองกรณีไม่มี GameManager ในฉาก")]
    public float fallbackMoveSpeed = 6f;

    private bool hasReachedGoal;

    private void Reset()
    {
        Collider2D col = GetComponent<Collider2D>();
        col.isTrigger = true;
    }

    private void Update()
    {
        if (hasReachedGoal) return;
        if (GameManager.Instance != null && !GameManager.Instance.IsPlaying) return;

        float speed = GameManager.Instance != null ? GameManager.Instance.Speed : fallbackMoveSpeed;
        transform.position += Vector3.left * speed * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasReachedGoal) return;

        RunnerController runner = other.GetComponentInParent<RunnerController>();
        if (runner == null || runner.IsDead) return;

        hasReachedGoal = true;

        if (StageModeController.Instance != null)
        {
            StageModeController.Instance.CompleteStage();
        }
    }
}