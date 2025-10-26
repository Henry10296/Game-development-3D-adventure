using UnityEngine;

public enum StateName
{
    idle=0,
    walk=1,
    fight=2,
}
public class StateMachine 
{
    private IState currentState;//当前状态
    public StateName stateName;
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

    public void AddState(StateName stateName, StoneIdleState p1)
    {
        throw new System.NotImplementedException();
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