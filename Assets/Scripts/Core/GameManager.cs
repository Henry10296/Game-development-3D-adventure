using System;
using System.Collections.Generic;
using UnityEngine;

public enum GameState
{
    /// <summary>
    /// 主菜单
    /// </summary>
    MainMenu=1<<0,
    /// <summary>
    /// 游戏进行中
    /// </summary>
    Playing=1<<1,
    /// <summary>
    /// 过场动画
    /// </summary>
    Cutscene=1<<2,
    /// <summary>
    /// 游戏暂停，菜单打开
    /// </summary>
    Paused=1<<3,
    /// <summary>
    /// 升级
    /// </summary>
    LevelUp=1<<4,
    /// <summary>
    /// 游戏结束或者失败（关闭游戏）
    /// </summary>
    GameOver=1<<5,
    /// <summary>
    /// 游戏胜利
    /// </summary>
    GameEnd=1<<6,
}

public class GameManager : MonoBehaviour
{
    /// <summary>
    /// 使用unity官方的单例，后面需要用DI
    /// </summary>
    public static GameManager Instance;

    /// <summary>
    /// 游戏状态
    /// </summary>
    public GameState CurrentState { get; private set; } = GameState.MainMenu;

    [SerializeField] private PlayerManager _playerManager;
    // 假设有技能池
    //public List<SkillData_SO> allSkills;

    /// <summary>
    /// 注册单例（Game）
    /// </summary>
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitCore();
        }
        else
        {
            Destroy(gameObject);
        }
        SubscribeEvents();
    }

    /// <summary>
    /// 初始化核心系统
    /// </summary>
    void InitCore()
    {

    }
    /// <summary>
    /// 事件订阅
    /// </summary>
    void SubscribeEvents()
    {
        EventBus.Subscribe<GameEvent.PlayerLevelUpEvent>(OnPlayerLevelUp);
    }
    /// <summary>
    /// 释放事件订阅
    /// </summary>
    private void OnApplicationQuit()
    {
        EventBus.Unsubscribe<GameEvent.PlayerLevelUpEvent>(OnPlayerLevelUp);
    }

    #region 游戏状态管理
    public void StartGame()
    {
        CurrentState = GameState.Playing;
        //todo:进入序章
        //SceneLoader.LoadScene("PrologueScene");//加载序章场景
    }
    
    public void LoadGame()
    {
        CurrentState = GameState.Playing;
        //todo:加载存档
        //加载画面
        //SceneLoader.LoadScene("SavedGameScene");//加载存档场景
        
    }

    public void PauseGame()
    {
        Time.timeScale = 0;
        CurrentState = GameState.Paused;
        //ui显示暂停菜单
    }

    public void ResumeGame()
    {
        Time.timeScale = 1;
        CurrentState = GameState.Playing;
        //ui隐藏暂停菜单
    }
    #endregion

    #region 事件处理
    /// <summary>
    /// 人物升级处理
    /// </summary>
    /// <param name="evt"></param>
    private void OnPlayerLevelUp(GameEvent.PlayerLevelUpEvent evt)
    {
        //处理升级事件
        Debug.Log("Player leveled up! Show level up UI.");
        Time.timeScale = 0;
        CurrentState = GameState.LevelUp;
        // 随机选3个未学技能,让玩家选择
        //todo:显示升级UI，学技能后ResumeGame

    }

    #endregion
    
    public GameState ReturnCurrentState()=> CurrentState;

}