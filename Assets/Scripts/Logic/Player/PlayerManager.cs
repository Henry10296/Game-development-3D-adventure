using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    [SerializeField] private PlayerStat statConfig;  // 绑定 ScriptableObject 配置
    private PlayerRuntimeStat _runtimeStat;           // 运行时实例

    private void Awake()
    {
        // 从配置拷贝一份运行时数据
       
    }

    private void Update()
    {
        // 示例：每帧减少蓄气
        _runtimeStat.pneuma = Mathf.Max(0, _runtimeStat.pneuma - Time.deltaTime * 2);
    }

    public PlayerRuntimeStat RuntimeStat => _runtimeStat;
}
