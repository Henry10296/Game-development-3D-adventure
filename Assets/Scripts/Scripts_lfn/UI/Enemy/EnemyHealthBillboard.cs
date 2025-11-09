using UnityEngine;

public class EnemyHealthBillboard : MonoBehaviour
{
    [SerializeField] private Transform target; 
    [SerializeField] private Vector3 offset = new Vector3(0, 2.0f, 0);
    private Camera cam;

    private void Start()
    {
        cam = Camera.main;
    }

    private void LateUpdate()
    {
        if (target == null) return;

        transform.position = target.position + offset;
        if (cam != null)
            transform.forward = (transform.position - cam.transform.position).normalized;
    }
}