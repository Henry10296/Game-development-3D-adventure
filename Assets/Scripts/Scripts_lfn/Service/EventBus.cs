/*using System;
using System.Collections.Generic;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace GameCore.Service
{
    #region 事件总线
    
    /// <summary>
    /// 事件总线接口
    /// </summary>
    public interface IEventBus
    {
        void Publish<T>(T eventData) where T : struct;
        void Subscribe<T>(Action<T> handler) where T : struct;
        void Unsubscribe<T>(Action<T> handler) where T : struct;
    }
    
    /// <summary>
    /// 事件总线实现
    /// </summary>
    public class EventBus : IEventBus
    {
        private readonly Dictionary<Type, List<Delegate>> eventHandlers = new Dictionary<Type, List<Delegate>>();
        
        public void Publish<T>(T eventData) where T : struct
        {
            var eventType = typeof(T);
            
            if (!eventHandlers.TryGetValue(eventType, out var handlers))
            {
                return;
            }
            
            // 创建副本避免迭代时修改集合
            var handlersCopy = new List<Delegate>(handlers);
            
            foreach (var handler in handlersCopy)
            {
                try
                {
                    (handler as Action<T>)?.Invoke(eventData);
                }
                catch (Exception e)
                {
                    Debug.LogError($"[EventBus] Error handling event {eventType.Name}: {e}");
                }
            }
            
            if (GameSettings.Instance.debugMode)
            {
                Debug.Log($"[EventBus] Published event: {eventType.Name}");
            }
        }
        
        public void Subscribe<T>(Action<T> handler) where T : struct
        {
            var eventType = typeof(T);
            
            if (!eventHandlers.TryGetValue(eventType, out var handlers))
            {
                handlers = new List<Delegate>();
                eventHandlers[eventType] = handlers;
            }
            
            if (!handlers.Contains(handler))
            {
                handlers.Add(handler);
                
                if (GameSettings.Instance.debugMode)
                {
                    Debug.Log($"[EventBus] Subscribed to event: {eventType.Name}");
                }
            }
        }
        
        public void Unsubscribe<T>(Action<T> handler) where T : struct
        {
            var eventType = typeof(T);
            
            if (eventHandlers.TryGetValue(eventType, out var handlers))
            {
                handlers.Remove(handler);
                
                if (handlers.Count == 0)
                {
                    eventHandlers.Remove(eventType);
                }
                
                if (GameSettings.Instance.debugMode)
                {
                    Debug.Log($"[EventBus] Unsubscribed from event: {eventType.Name}");
                }
            }
        }
    }
    
    #endregion
    
    #region 输入服务
    
    /// <summary>
    /// 输入服务接口
    /// </summary>
    public interface IInputService
    {
        bool GetKey(KeyCode key);
        bool GetKeyDown(KeyCode key);
        bool GetKeyUp(KeyCode key);
        float GetAxis(string axisName);
        float GetAxisRaw(string axisName);
        Vector2 GetMousePosition();
        bool GetMouseButton(int button);
        bool GetMouseButtonDown(int button);
        bool GetMouseButtonUp(int button);
    }
    
    /// <summary>
    /// Unity输入服务实现
    /// </summary>
    public class UnityInputService : IInputService, ITickable
    {
        private bool inputEnabled = true;
        
        public bool GetKey(KeyCode key)
        {
            return inputEnabled && Input.GetKey(key);
        }
        
        public bool GetKeyDown(KeyCode key)
        {
            return inputEnabled && Input.GetKeyDown(key);
        }
        
        public bool GetKeyUp(KeyCode key)
        {
            return inputEnabled && Input.GetKeyUp(key);
        }
        
        public float GetAxis(string axisName)
        {
            return inputEnabled ? Input.GetAxis(axisName) : 0f;
        }
        
        public float GetAxisRaw(string axisName)
        {
            return inputEnabled ? Input.GetAxisRaw(axisName) : 0f;
        }
        
        public Vector2 GetMousePosition()
        {
            return Input.mousePosition;
        }
        
        public bool GetMouseButton(int button)
        {
            return inputEnabled && Input.GetMouseButton(button);
        }
        
        public bool GetMouseButtonDown(int button)
        {
            return inputEnabled && Input.GetMouseButtonDown(button);
        }
        
        public bool GetMouseButtonUp(int button)
        {
            return inputEnabled && Input.GetMouseButtonUp(button);
        }
        
        public void EnableInput(bool enable)
        {
            inputEnabled = enable;
        }
        
        public void Tick()
        {
            // 可以在这里处理输入缓冲等
        }
    }
    
    #endregion
    
    #region 数据管理服务
    
    /// <summary>
    /// 数据管理接口
    /// </summary>
    public interface IDataManager
    {
        T LoadData<T>(string path) where T : ScriptableObject;
        T[] LoadAllData<T>(string path) where T : ScriptableObject;
        void SaveGameData(GameSaveData data);
        GameSaveData LoadGameData(string saveSlot);
        bool HasSaveData(string saveSlot);
    }
    
    /// <summary>
    /// 数据管理实现
    /// </summary>
    public class DataManager : IDataManager
    {
        private const string SAVE_PATH = "SaveData";
        
        public T LoadData<T>(string path) where T : ScriptableObject
        {
            return Resources.Load<T>(path);
        }
        
        public T[] LoadAllData<T>(string path) where T : ScriptableObject
        {
            return Resources.LoadAll<T>(path);
        }
        
        public void SaveGameData(GameSaveData data)
        {
            string json = JsonUtility.ToJson(data, true);
            string path = $"{Application.persistentDataPath}/{SAVE_PATH}/{data.saveSlot}.json";
            
            // 确保目录存在
            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path));
            
            System.IO.File.WriteAllText(path, json);
            
            Debug.Log($"[DataManager] Game saved to slot: {data.saveSlot}");
        }
        
        public GameSaveData LoadGameData(string saveSlot)
        {
            string path = $"{Application.persistentDataPath}/{SAVE_PATH}/{saveSlot}.json";
            
            if (!System.IO.File.Exists(path))
            {
                Debug.LogWarning($"[DataManager] Save file not found: {saveSlot}");
                return null;
            }
            
            string json = System.IO.File.ReadAllText(path);
            GameSaveData data = JsonUtility.FromJson<GameSaveData>(json);
            
            Debug.Log($"[DataManager] Game loaded from slot: {saveSlot}");
            
            return data;
        }
        
        public bool HasSaveData(string saveSlot)
        {
            string path = $"{Application.persistentDataPath}/{SAVE_PATH}/{saveSlot}.json";
            return System.IO.File.Exists(path);
        }
    }
    
    /// <summary>
    /// 游戏存档数据
    /// </summary>
    [System.Serializable]
    public class GameSaveData
    {
        public string saveSlot;
        public DateTime saveTime;
        
        // 玩家数据
        public Vector3 playerPosition;
        public float playerHealth;
        public float playerImprint;
        public int playerLevel;
        public int playerExp;
        
        // 任务数据
        public List<string> activeQuests;
        public List<string> completedQuests;
        public Dictionary<string, int> questObjectiveProgress;
        
        // 对话数据
        public List<string> completedDialogues;
        
        // 结局标记（对应GDD）
        public List<string> endingFlags;
        
        // 章节进度
        public int currentChapter;
        public string currentLocation;
    }
    
    #endregion
    
    #region VContainer配置
    
    /// <summary>
    /// 游戏生命周期范围
    /// </summary>
    public class GameLifetimeScope : LifetimeScope
    {
        [SerializeField] private GameSettings gameSettings;
        
        protected override void Configure(IContainerBuilder builder)
        {
            // 注册游戏设置
            builder.RegisterInstance(gameSettings);
            
            // 注册核心服务
            builder.Register<IEventBus, EventBus>(Lifetime.Singleton);
            builder.Register<IInputService, UnityInputService>(Lifetime.Singleton);
            builder.Register<IDataManager, DataManager>(Lifetime.Singleton);
            
            // 注册管理器
            builder.Register<GameCore.Logic.Dialogue.DialogueManager>(Lifetime.Singleton)
                   .AsImplementedInterfaces()
                   .AsSelf();
                   
            builder.Register<GameCore.Logic.Quest.QuestManager>(Lifetime.Singleton)
                   .AsImplementedInterfaces()
                   .AsSelf();
            
            // 注册入口点
            builder.RegisterEntryPoint<GameBootstrap>();
            
            Debug.Log("[GameLifetimeScope] Dependency injection configured");
        }
    }
    
    /// <summary>
    /// 游戏启动器
    /// </summary>
    public class GameBootstrap : IStartable
    {
        private readonly IEventBus eventBus;
        private readonly GameCore.Logic.Dialogue.DialogueManager dialogueManager;
        private readonly GameCore.Logic.Quest.QuestManager questManager;
        
        [Inject]
        public GameBootstrap(
            IEventBus eventBus,
            GameCore.Logic.Dialogue.DialogueManager dialogueManager,
            GameCore.Logic.Quest.QuestManager questManager)
        {
            this.eventBus = eventBus;
            this.dialogueManager = dialogueManager;
            this.questManager = questManager;
        }
        
        public void Start()
        {
            Debug.Log("[GameBootstrap] Game systems starting...");
            
            // 发布游戏开始事件
            eventBus.Publish(new GameStartedEvent());
            
            // 根据GDD，游戏从第一章开始
            StartChapter1();
        }
        
        private void StartChapter1()
        {
            // 根据GDD文档，第一章是"陨神之土"
            Debug.Log("[GameBootstrap] Starting Chapter 1: 陨神之土");
            
            // 启动第一个主线任务
            eventBus.Publish(new GameCore.Logic.Quest.StartQuestEvent 
            { 
                QuestID = "QUEST_CH1_MAIN_001" 
            });
        }
    }
    
    /// <summary>
    /// 游戏设置
    /// </summary>
    [CreateAssetMenu(fileName = "GameSettings", menuName = "GameData/GameSettings")]
    public class GameSettings : ScriptableObject
    {
        private static GameSettings instance;
        public static GameSettings Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = Resources.Load<GameSettings>("GameSettings");
                }
                return instance;
            }
        }
        
        [Header("调试设置")]
        public bool debugMode = true;
        public bool showFPS = true;
        
        [Header("游戏设置")]
        public float masterVolume = 1f;
        public float sfxVolume = 1f;
        public float musicVolume = 1f;
        public float voiceVolume = 1f;
        
        [Header("画质设置")]
        public int targetFrameRate = 60;
        public bool vsync = true;
        public int antiAliasing = 2;
        
        [Header("游戏玩法")]
        public float dialogueSpeed = 1f;
        public bool autoSave = true;
        public float autoSaveInterval = 300f; // 5分钟
    }
    
    /// <summary>
    /// 核心游戏事件
    /// </summary>
    public struct GameStartedEvent { }
    public struct GamePausedEvent { public bool isPaused; }
    public struct GameEndedEvent { public string endingType; }
    public struct ChapterStartedEvent { public int chapterNumber; public string chapterName; }
    public struct ChapterCompletedEvent { public int chapterNumber; }
    
    #endregion
}*/