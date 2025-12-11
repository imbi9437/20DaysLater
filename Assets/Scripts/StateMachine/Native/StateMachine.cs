using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StateMachine<T>
{
    private IState<T> prevState;
    private IState<T> currentState;
    private T owner;

    public StateMachine(T owner)
    {
        this.owner = owner;
    }
    
    public void ChangeState(IState<T> newState)
    {
        prevState = currentState;
        currentState?.Exit(owner);
        currentState = newState;
        currentState?.Enter(owner);
    }
    
    public void RollBackState() => ChangeState(prevState);
    
    public void Update() => currentState?.Update(owner);
}
