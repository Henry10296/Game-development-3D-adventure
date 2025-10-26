using System.Collections.Generic;
using UnityEngine;
public enum StateID
{
    Idle,//空闲
    Walking,//行走
    Running,//奔跑
    Jumping,//跳跃
    Attacking,//攻击
    Die
    
    
}
public class StateMachine 
{
    private IState currentState;//当前状态
    public StateID CurrentStateID { get; private set; }//当前状态ID
    public Dictionary<IState, StateID> StatesDictionary = new Dictionary<IState, StateID>();//状态字典
    public void ChangeState(IState newState)
    {
        if (currentState != null)
        {
            currentState.Exit();
        }
        currentState = newState;
        currentState.Enter();
    }
    public void Update()
    {
        if (currentState != null)
        {
            currentState.Execute();
        }
    }
    /// <summary>
    /// 根据状态ID添加状态和动画
    /// </summary>
    /// <param name="stateID"></param>
    /// <param name="state"></param>
    public void AddState(StateID stateID, IState state)
    {
        StatesDictionary.Add(state, stateID);
    }
}
public interface IState//状态
{
    /// <summary>
    /// 状态入口
    /// </summary>
    void Enter();
   /// <summary>
   /// 状态实现
   /// </summary>
    void Execute();
   /// <summary>
   /// 状态退出
   /// </summary>
   void Exit();
}