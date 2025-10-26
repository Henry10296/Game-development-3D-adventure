using System;
using UnityEngine;

namespace Core
{
    public class UIManager : MonoBehaviour
    {
        /// <summary>
        /// 单例
        /// </summary>
        public UIManager Instance { get; private set; }
        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this.gameObject);
            }
            else
            {
                Instance = this;
                DontDestroyOnLoad(this.gameObject);
            }
        }
    }
}