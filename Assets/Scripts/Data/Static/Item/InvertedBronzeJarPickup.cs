using System.Collections;
using UnityEngine;

public class InvertedBronzeJarPickup : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private float pickupRange = 2f;
    [SerializeField] private KeyCode pickupKey = KeyCode.E;

    [Header("Idle Shake")]
    [SerializeField] private float shakeAmplitude = 0.08f;
    [SerializeField] private float shakeFrequency = 8f;
    [SerializeField] private float hopHeight = 0.12f;

    [Header("New Animation Settings")]
    [Tooltip("悬浮旋转持续时间")]
    [SerializeField] private float levitateDuration = 1.0f;
    [Tooltip("悬浮时上升的高度")]
    [SerializeField] private float levitateHeight = 1.5f;
    [Tooltip("悬浮时的旋转速度")]
    [SerializeField] private float rotateSpeed = 360f;
    [Tooltip("最后飞走的速度")]
    [SerializeField] private float flyAwaySpeed = 20f;

    [Header("Quest Item (Optional)")]
    [SerializeField] private Item questItem;
    [SerializeField] private int questItemAmount = 1;

    private Transform player;
    private Vector3 startPosition;
    private Quaternion startRotation;
    private float shakeTimer;
    private bool isPickingUp;
    private Rigidbody cachedRigidbody;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        startPosition = transform.position;
        startRotation = transform.rotation;
        cachedRigidbody = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        // 如果正在捡起，停止 Update 里的抖动逻辑，交由协程控制
        if (isPickingUp)
        {
            return;
        }

        UpdateIdleShake();

        if (player == null) return;

        float distance = Vector3.Distance(transform.position, player.position);
        if (distance <= pickupRange && Input.GetKeyDown(pickupKey))
        {
            StartCoroutine(PickupSequence());
        }
    }

    private void UpdateIdleShake()
    {
        shakeTimer += Time.deltaTime * shakeFrequency;

        float jitterX = (Mathf.PerlinNoise(shakeTimer, 0f) - 0.5f) * 2f * shakeAmplitude;
        float jitterZ = (Mathf.PerlinNoise(0f, shakeTimer) - 0.5f) * 2f * shakeAmplitude;
        float hop = Mathf.Abs(Mathf.Sin(shakeTimer)) * hopHeight;

        transform.position = startPosition + new Vector3(jitterX, hop, jitterZ);
        transform.rotation = startRotation;
    }

    private IEnumerator PickupSequence()
    {
        isPickingUp = true;

        // 1. 关闭碰撞和物理，防止飞升时乱撞
        Collider col = GetComponent<Collider>();
        if (col != null) col.enabled = false;

        if (cachedRigidbody != null)
        {
            cachedRigidbody.isKinematic = true; // 设为动力学，完全由代码控制位移
            cachedRigidbody.useGravity = false;
        }

        // 2. 触发任务逻辑 (绝对保留)
        NotifyQuestItemCollected();

        // 3. 阶段一：悬浮 + 旋转 (持续 1 秒)
        float timer = 0f;
        Vector3 initialPos = transform.position;
        Quaternion initialRot = transform.rotation;

        while (timer < levitateDuration)
        {
            timer += Time.deltaTime;
            float progress = timer / levitateDuration;

            // 平滑上升
            float currentY = Mathf.Lerp(0, levitateHeight, Mathf.SmoothStep(0, 1, progress));
            transform.position = initialPos + Vector3.up * currentY;

            // 自身旋转
            transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime, Space.World);

            yield return null;
        }

        // 4. 阶段二：直接向 Y 轴正方向飞走
        float flyTimer = 0f;
        while (flyTimer < 1.0f) // 飞个1秒左右就销毁，保证飞出视野
        {
            flyTimer += Time.deltaTime;
            // 纯粹的 Y 轴位移
            transform.position += Vector3.up * flyAwaySpeed * Time.deltaTime;
            // 继续保持旋转
            transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime, Space.World);
            yield return null;
        }

        // 5. 销毁
        Destroy(gameObject);
    }

    private void NotifyQuestItemCollected()
    {
        if (QuestManager.Instance == null || questItem == null)
        {
            return;
        }

        QuestManager.Instance.OnItemCollected(questItem, questItemAmount);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, pickupRange);
    }
}