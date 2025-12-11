using System.Collections;
using System.Collections.Generic;
using BehaviourTree;
using UnityEngine;

public struct AIStructure<T>
{
    public INode btRoot;
    public IState<T> state;

    public AIStructure(INode btRoot, IState<T> state)
    {
        this.btRoot = btRoot;
        this.state = state;
    }
}
