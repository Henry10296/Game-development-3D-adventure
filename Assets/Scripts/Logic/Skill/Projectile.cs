using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float damage;
    public float speed = 10f;
    public float lifetime = 5f;
    public Vector3 direction = Vector3.forward;
    public GameObject hitEffect;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.position += direction.normalized * speed * Time.deltaTime;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            var enemy = other.GetComponent<IEnemy>();
            if (enemy != null)
                enemy.TakeDamage(damage);

            if (hitEffect != null)
                Instantiate(hitEffect, transform.position, Quaternion.identity);

            Destroy(gameObject);
        }
        else if (!other.isTrigger)
        {
            Destroy(gameObject);
        }
    }
}
public interface IEnemy
{
    void TakeDamage(float amount);
}