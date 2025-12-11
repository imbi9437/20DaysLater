using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IState<T>
{
    public void Enter(T owner);
    public void Update(T owner);
    public void Exit(T owner);
}
