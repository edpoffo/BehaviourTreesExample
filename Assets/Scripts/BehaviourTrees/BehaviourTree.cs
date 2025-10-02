using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

namespace BehaviourTrees
{
    public enum EBtStatus
    {
        Unknown,    // Caso ela esteja em uma situação de erro (Por motivos de debug)
        Running,    // Caso ela esteja atualmente funcionando
        Success,    // Caso ela tenha resolvido com sucesso
        Failure,    // Caso ela tenha falhado na sua execução
    }

    public abstract class BtNode
    {
        public abstract string name { get; protected set; }

        public BtNode parentNode;
        public List<BtNode> childNodes =  new();
        protected BehaviourTreeManager MyManager;
        protected int CurrentChildIndex = 0;

        public abstract void Setup();

        /// <summary>
        /// Esta função adiciona um outro nó como "filho" deste
        /// </summary>
        public virtual void AddChild(BtNode child, [CanBeNull] string n = null)
        {
            if (n != null) child.name = n;
            child.parentNode = this;
            childNodes.Add(child);
            
            child.Setup();
        }

        public virtual void Reset()
        {
            CurrentChildIndex = 0;
            foreach (var child in childNodes)
                child.Reset();
        }
        
        public virtual EBtStatus Process()
        {
            Debug.LogWarning("Node " + name + " with parent " + parentNode.name + " is returning Unknown.");
            return EBtStatus.Unknown;
        }
        
        public void SetManager(BehaviourTreeManager manager)
        {
            MyManager = manager;
            foreach (var child in childNodes)
            {
                child.SetManager(manager);
            }
        }
    }
    public abstract class BtLeaf : BtNode
    {
        public override void AddChild(BtNode child, string n = null)
        {
            Debug.LogError("A Leaf can't have children, please, change inherited type.");
        }

        public override void Reset()
        {
            CurrentChildIndex = 0;
        }
    }

    /// <summary>
    /// Este é um nó compósito que executa os filhos em ordem,
    /// um após o outro parando e retornando Failure ao falhar qualquer filho.
    /// Caso tenha recebido sucesso, continua a execução para o próximo filho.
    /// </summary>
    public abstract class BtSequence : BtNode
    {
        public override EBtStatus Process()
        {
            for (; CurrentChildIndex < childNodes.Count; CurrentChildIndex++)
            {
                switch (childNodes[CurrentChildIndex].Process())
                {
                    case EBtStatus.Success:
                        continue;
                    case EBtStatus.Running:
                        Reset();
                        return EBtStatus.Running;
                    case EBtStatus.Failure:
                        Reset();
                        return EBtStatus.Failure;
                    case EBtStatus.Unknown:
                        return EBtStatus.Unknown;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }

            Reset();
            return EBtStatus.Success;
        }
    }

    /// <summary>
    /// Este é um nó compósito que executa os filhos em ordem,
    /// parando e retornando no primeiro que retornar Success.
    /// </summary>
    public abstract class BtSelector : BtNode
    {
        public override EBtStatus Process()
        {
            for (; CurrentChildIndex < childNodes.Count; CurrentChildIndex++)
            {
                switch (childNodes[CurrentChildIndex].Process())
                {
                    case EBtStatus.Success:
                        Reset();
                        return EBtStatus.Success;
                    case EBtStatus.Running:
                        Reset();
                        return EBtStatus.Running;
                    case EBtStatus.Failure:
                        continue;
                    case EBtStatus.Unknown:
                        return EBtStatus.Unknown;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }

            Reset();
            return EBtStatus.Failure;
        }
    }

    public class Inverter : BtNode
    {
        public override string name { get; protected set; }

        public Inverter(BtNode child)
        {
            AddChild(child);
        }
        
        public override void Setup()
        {
            //
        }

        public override EBtStatus Process()
        {
            switch (childNodes[0].Process())
            {
                case EBtStatus.Success:
                    Reset();
                    return EBtStatus.Failure;
                case EBtStatus.Running:
                    Reset();
                    return EBtStatus.Running;
                case EBtStatus.Failure:
                    Reset();
                    return EBtStatus.Success;
                case EBtStatus.Unknown:
                    return EBtStatus.Unknown;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }
}

