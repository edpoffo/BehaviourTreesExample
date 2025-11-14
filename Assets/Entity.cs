using System;
using BehaviourTrees;
using UnityEngine;

public abstract class Entity : MonoBehaviour
{
    BehaviourTreeManager _behaviourTree;

    protected abstract BtNode RootNode { get; }

    private void Start()
    {
        _behaviourTree = GetComponent<BehaviourTreeManager>();
        _behaviourTree.rootNode = RootNode;
    }
}
