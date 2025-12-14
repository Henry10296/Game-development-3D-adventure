using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 10f;
    public float lifetime = 5f;
    public Vector3 direction = Vector3.forward;
    public GameObject hitEffect;
    public float damage = 10f;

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
            Debug.Log("检测到敌人");
            EnemyHealth Health = other.GetComponent<EnemyHealth>();
            if (Health != null)
            {
                // 扣除血量
                Debug.Log("拿到health");
                Health.TakeDamage(damage);
            }
            var enemy = other.GetComponent<IEnemy>();
            if (enemy != null)
                enemy.TakeDamage(damage);
            
            if (hitEffect != null)
            {
                // 1. 实例化并拿到引用
                GameObject effectInstance = Instantiate(hitEffect, transform.position, Quaternion.identity);

                // 2. 在实例上获取 ParticleSystem
                var ps = effectInstance.GetComponent<ParticleSystem>();
                // 如果特效挂在子物体上，用 GetComponentInChildren：
                // var ps = effectInstance.GetComponentInChildren<ParticleSystem>();

                if (ps != null)
                {
                    ps.Play();
                    // 可选：在粒子播完后销毁特效
                    Destroy(effectInstance, ps.main.duration);
                }

                Debug.Log("hiteffect");
            }

            Destroy(gameObject);

        }
        
    }
}
public interface IEnemy
{
    void TakeDamage(float amount);
}