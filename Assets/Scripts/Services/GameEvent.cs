using System;
/// <summary>
/// 事件的接口，任何使用的事件都可以被EventBus处理
/// </summary>
public interface IGameEvent { }

public static class GameEvent
{




    #region 玩家

    /// <summary>
    /// 玩家生命值改变
    /// </summary>
    public struct PlayerHealthChangedEvent : IGameEvent
    {
        public float CurrentHealth;
        public float MaxHealth;

        public PlayerHealthChangedEvent(float currentHealth, float maxHealth)
        {
            CurrentHealth = currentHealth;
            MaxHealth = maxHealth;
        }
    }

    /// <summary>
    /// 玩家升级
    /// </summary>
    public struct PlayerLevelUpEvent : IGameEvent
    {
        public int NewLevel;
        public int PreviousLevel;

        public PlayerLevelUpEvent(int newLevel, int previousLevel)
        {
            NewLevel = newLevel;
            PreviousLevel = previousLevel;
        }
    }

    /// <summary>
    /// 玩家蓄气值改变
    /// </summary>
    public struct PlayerPneumaChangedEvent : IGameEvent
    {
        public float CurrentPneuma;
        public float MaxPneuma;

        public PlayerPneumaChangedEvent(float currentPneuma, float maxPneuma)
        {
            CurrentPneuma = currentPneuma;
            MaxPneuma = maxPneuma;
        }
    }

    #endregion

    #region 敌人

    /// <summary>
    /// 敌人击杀
    /// </summary>
    public struct EnemyDefeatedEvent : IGameEvent
    {
        public int EnemyID;

        public EnemyDefeatedEvent(int enemyID)
        {
            EnemyID = enemyID;
        }
    }

    #endregion

    #region UI

    /// <summary>
    /// 游戏暂停
    /// </summary>
    public struct OnGamePausedEvent : IGameEvent
    {

    }

    /// <summary>
    /// 返回
    /// </summary>
    public struct OnGameResumedEvent : IGameEvent
    {

    }

    /// <summary>
    /// UI关闭
    /// </summary>
    public struct OnUIClosed : IGameEvent
    {

    }

    /// <summary>
    /// 升级界面
    /// </summary>
    public struct OnLevelUpUIOpenedEvent : IGameEvent
    {

    }

    #endregion

    #region GameGlobalEvent

    public struct GameStateChangedEvent : IGameEvent
    {
        public GameState NewState;

        public GameStateChangedEvent(GameState newState)
        {
            NewState = newState;
        }


    }
}

#endregion
 