using UnityEngine;

public class MonsterPickup : MonoBehaviour
{
    /// <summary>
    /// 这tm是hp
    /// </summary>
    public float hp;
    
    public Transform target;


    void Awake()
    {
        target = GetComponent<Transform>();
    }
    /// <summary>
    /// 傻逼怪物给老子爆金币，我草泥马
    /// </summary>
    public void DiaplayPickup()
    {
        
    }
}
