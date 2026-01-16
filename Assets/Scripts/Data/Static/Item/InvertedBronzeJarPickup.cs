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
    [Tooltip("������ת����ʱ��")]
    [SerializeField] private float levitateDuration = 1.0f;
    [Tooltip("����ʱ�����ĸ߶�")]
    [SerializeField] private float levitateHeight = 1.5f;
    [Tooltip("����ʱ����ת�ٶ�")]
    [SerializeField] private float rotateSpeed = 360f;
    [Tooltip("�����ߵ��ٶ�")]
    [SerializeField] private float flyAwaySpeed = 20f;

    [Header("Audio (Optional)")]
    [SerializeField] private AudioSource pickupAudioSource;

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
        // ������ڼ���ֹͣ Update ��Ķ����߼�������Э�̿���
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

        // 1. �ر���ײ���������ֹ����ʱ��ײ
        Collider col = GetComponent<Collider>();
        if (col != null) col.enabled = false;

        if (cachedRigidbody != null)
        {
            cachedRigidbody.isKinematic = true; // ��Ϊ����ѧ����ȫ�ɴ������λ��
            cachedRigidbody.useGravity = false;
        }

        // 2. ���������߼� (���Ա���)
        if (pickupAudioSource != null)
        {
            pickupAudioSource.Play();
        }

        NotifyQuestItemCollected();

        // 3. �׶�һ������ + ��ת (���� 1 ��)
        float timer = 0f;
        Vector3 initialPos = transform.position;
        Quaternion initialRot = transform.rotation;

        while (timer < levitateDuration)
        {
            timer += Time.deltaTime;
            float progress = timer / levitateDuration;

            // ƽ������
            float currentY = Mathf.Lerp(0, levitateHeight, Mathf.SmoothStep(0, 1, progress));
            transform.position = initialPos + Vector3.up * currentY;

            // ������ת
            transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime, Space.World);

            yield return null;
        }

        // 4. �׶ζ���ֱ���� Y �����������
        float flyTimer = 0f;
        while (flyTimer < 1.0f) // �ɸ�1�����Ҿ����٣���֤�ɳ���Ұ
        {
            flyTimer += Time.deltaTime;
            // ����� Y ��λ��
            transform.position += Vector3.up * flyAwaySpeed * Time.deltaTime;
            // ����������ת
            transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime, Space.World);
            yield return null;
        }

        // 5. ����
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