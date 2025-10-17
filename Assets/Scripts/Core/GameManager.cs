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
    Playing,
    /// <summary>
    /// 游戏暂停，菜单打开
    /// </summary>
    Paused,
    /// <summary>
    /// 升级
    /// </summary>
    LevelUp,
    /// <summary>
    /// 游戏结束或者失败（关闭游戏）
    /// </summary>
    GameOver,
    /// <summary>
    /// 游戏胜利
    /// </summary>
    GameEnd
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

    //private ModuleManager moduleManager;
    //private SkillManager skillManager;

    // 假设有技能池
    //public List<SkillData_SO> allSkills;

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
    }

    void InitCore()
    {

    }

    private void Update()
    {

    }

    public void StartGame()
    {

    }

    public void PauseGame()
    {
        Time.timeScale = 0;
        CurrentState = GameState.Paused;
    }

    public void ResumeGame()
    {
        Time.timeScale = 1;
        CurrentState = GameState.Playing;
    }

    public void OnPlayerLevelUp()
    {
        PauseGame();
        CurrentState = GameState.LevelUp;

        // 随机选3个未学技能

    }

    // public void OnSkillChosen(SkillData_SO skill)
}