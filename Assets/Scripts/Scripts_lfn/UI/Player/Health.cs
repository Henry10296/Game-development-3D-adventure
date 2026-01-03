// // Health.cs
// using System;
// using UnityEngine;
// using Action = System.Action;
//
// public class Health : MonoBehaviour
// {
//     [SerializeField] private float maxHealth = 100f;
//     public float MaxHealth => maxHealth;
//
//
//     public float CurrentHealth;
//
//     public bool IsDead => CurrentHealth <= 0f;
//
//     // 当生命变化：参数依次为 (当前值, 最大值, 变化量delta)
//     //public event Action<float, float, float> OnHealthChanged;
//     // 当死亡
//     public event Action OnDied;
//     public IEventBus _eventBus;
//
//     private void Awake()
//     {
//         CurrentHealth = maxHealth;
//         _eventBus = Service.Events;
//     }
//
//     public void SetMaxHealth(float newMax, bool keepRatio = true)
//     {
//         newMax = Mathf.Max(1f, newMax);
//         if (keepRatio)
//         {
//             float ratio = CurrentHealth / maxHealth;
//             maxHealth = newMax;
//             CurrentHealth = Mathf.Clamp(newMax * ratio, 0f, maxHealth);
//         }
//         else
//         {
//             maxHealth = newMax;
//             CurrentHealth = Mathf.Clamp(CurrentHealth, 0f, maxHealth);
//         }
//         OnHealthChanged?.Invoke(CurrentHealth, maxHealth, 0f);
//     }
//
//     public void Heal(float amount)
//     {
//         if (IsDead || amount <= 0f) return;
//         float before = CurrentHealth;
//         CurrentHealth = Mathf.Clamp(CurrentHealth + amount, 0f, maxHealth);
//         OnHealthChanged?.Invoke(CurrentHealth, maxHealth, CurrentHealth - before);
//     }
//
//     public void TakeDamage(float amount)
//     {
//         if (IsDead || amount <= 0f) return;
//         float before = CurrentHealth;
//         CurrentHealth = Mathf.Clamp(CurrentHealth - amount, 0f, maxHealth);
//         OnHealthChanged?.Invoke(CurrentHealth, maxHealth, CurrentHealth - before);
//     
//         // 触发死亡事件
//         if (IsDead) OnDied?.Invoke();
//     }
//
//     public void Kill()
//     {
//         if (IsDead) return;
//         float before = CurrentHealth;
//         CurrentHealth = 0f;
//         OnHealthChanged?.Invoke(CurrentHealth, maxHealth, CurrentHealth - before);
//         OnDied?.Invoke();
//     }
//     
//     /*//发布
//     private void fabu()
//     {
//         //受到伤害，计算=>当前生命值-伤害值
//         _eventBus.Publish(new GameEvent.PlayerHealthChangedEvent(1,2));
//     }
//     //订阅
//     private void OnEnable()
//     {
//         _eventBus.Subscribe<GameEvent.PlayerHealthChangedEvent>(OnPlayerHealthChanged);
//     }
//     //订阅后的执行
//     private void OnPlayerHealthChanged(GameEvent.PlayerHealthChangedEvent e)
//     {
//         e.CurrentHealth=1; //当前生命值
//         e.MaxHealth=2; //最大生命值
//     }*/
// }