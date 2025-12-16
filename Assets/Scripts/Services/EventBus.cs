using System;
using System.Collections.Generic;

public class EventBus:IEventBus
{
    /// <summary>
    /// 事件表，存储事件类型和对应的委托
    /// </summary>
    private static readonly Dictionary<Type, Delegate> eventTable = new();

    /// <summary>
    /// 订阅事件
    /// </summary>
    /// <param name="listener"></param>
    /// <typeparam name="T"></typeparam>
    public void Subscribe<T>(Action<T> listener)
    {
        if (eventTable.TryGetValue(typeof(T), out var del))
            eventTable[typeof(T)] = Delegate.Combine(del, listener);
        else
            eventTable[typeof(T)] = listener;
    }

    /// <summary>
    /// 取消订阅事件
    /// </summary>
    /// <param name="listener"></param>
    /// <typeparam name="T"></typeparam>
    public  void Unsubscribe<T>(Action<T> listener)
    {
        if (eventTable.TryGetValue(typeof(T), out var del))
        {
            var currentDel = Delegate.Remove(del, listener);
            if (currentDel == null) eventTable.Remove(typeof(T));
            else eventTable[typeof(T)] = currentDel;
        }
    }

    /// <summary>
    /// 发布
    /// </summary>
    /// <param name="eventData"></param>
    /// <typeparam name="T"></typeparam>
    public  void Publish<T>(T eventData)
    {
        if (eventTable.TryGetValue(typeof(T), out var del))
            (del as Action<T>)?.Invoke(eventData);
    }
    /// <summary>
    /// 取消发布事件
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public  void UnPublish<T>()
    {
        if (eventTable.ContainsKey(typeof(T)))
        {
            eventTable.Remove(typeof(T));
        }
    }
}

public interface IEventBus
{
    public void Publish<T>(T eventData);
    public void Subscribe<T>(Action<T> listener);
}