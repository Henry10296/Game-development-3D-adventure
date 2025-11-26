using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

  public static class ServiceLocator 
  {
        private static readonly Dictionary<Type, object> _services = new();
        private static readonly Dictionary<Type, Task<object>> _loadingTasks = new();

        public static void Register<T>(T service) where T : class
        {
            if (service == null)
            {
                Debug.LogError($" Cannot register null service: {typeof(T).Name}");
                return;
            }

            _services[typeof(T)] = service;
            Debug.Log($"Registered service: {typeof(T).Name}");
        }

        public static T Get<T>() where T : class
        {
            if (_services.TryGetValue(typeof(T), out var s))
                return s as T;

            Debug.LogWarning($"⚠️ Service {typeof(T).Name} not found. Returning null (maybe not initialized yet)");
            return null;
        }
        /// <summary>
        /// 清除所有注册的服务（用于重置或测试）
        /// </summary>
        public static void Clear()
        {
            _services.Clear();
            _loadingTasks.Clear();
        }
  }

  public static class Service
  {
      public static void Register<T>(T service) where T : class => ServiceLocator.Register(service);
      public static T Get<T>() where T : class => ServiceLocator.Get<T>();

      // 快捷访问接口
      public static IEventBus Events => Get<IEventBus>();
  }