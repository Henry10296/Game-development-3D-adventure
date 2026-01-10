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

    [Header("Flip + Throw")]
    [SerializeField] private float flipDuration = 0.25f;
    [SerializeField] private float flipAngle = 110f;
    [SerializeField] private Vector3 hingeLocalOffset = new Vector3(0.25f, 0f, 0f);
    [SerializeField] private Vector3 hingeLocalAxis = new Vector3(0f, 0f, 1f);
    [SerializeField] private float flipLiftHeight = 0.12f;
    [SerializeField] private float pickupLiftHeight = 0.06f;
    [SerializeField] private Vector3 throwDirection = new Vector3(0.35f, 1f, 0.2f);
    [SerializeField] private float throwForce = 6f;
    [SerializeField] private float throwTorque = 4f;
    [SerializeField] private float destroyDelay = 1.5f;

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
        if (isPickingUp)
        {
            return;
        }

        UpdateIdleShake();

        if (player == null)
        {
            return;
        }

        float distance = Vector3.Distance(transform.position, player.position);
        bool canPickup = distance <= pickupRange;

        if (canPickup && Input.GetKeyDown(pickupKey))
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
        Vector3 pickupPosition = transform.position + Vector3.up * pickupLiftHeight;
        Quaternion pickupRotation = transform.rotation;

        Collider col = GetComponent<Collider>();
        if (col != null)
        {
            col.enabled = false;
        }

        NotifyQuestItemCollected();

        yield return StartCoroutine(FlipOpen(pickupPosition, pickupRotation));
        ThrowAway();

        yield return new WaitForSeconds(destroyDelay);
        Destroy(gameObject);
    }

    private IEnumerator FlipOpen(Vector3 basePosition, Quaternion baseRotation)
    {
        float elapsed = 0f;

        while (elapsed < flipDuration)
        {
            float t = Mathf.Clamp01(elapsed / flipDuration);
            float eased = Mathf.SmoothStep(0f, 1f, t);
            float targetAngle = Mathf.Lerp(0f, flipAngle, eased);

            transform.position = basePosition;
            transform.rotation = baseRotation;

            Vector3 pivot = transform.TransformPoint(hingeLocalOffset);
            Vector3 axis = transform.TransformDirection(hingeLocalAxis.normalized);
            transform.RotateAround(pivot, axis, targetAngle);

            float lift = Mathf.Sin(eased * Mathf.PI) * flipLiftHeight;
            transform.position += Vector3.up * lift;

            elapsed += Time.deltaTime;
            yield return null;
        }
    }

    private void ThrowAway()
    {
        if (cachedRigidbody != null)
        {
            cachedRigidbody.isKinematic = false;
            cachedRigidbody.useGravity = true;
            cachedRigidbody.AddForce(throwDirection.normalized * throwForce, ForceMode.Impulse);
            cachedRigidbody.AddTorque(Random.onUnitSphere * throwTorque, ForceMode.Impulse);
            return;
        }

        Vector3 throwDir = throwDirection.normalized;
        transform.position += throwDir * 0.5f + Vector3.up * 0.2f;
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
