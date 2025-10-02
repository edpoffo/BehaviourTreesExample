using System;
using System.Collections.Generic;
using System.Linq;
using BehaviourTrees.Nodes;
using BehaviourTrees.Nodes.RootNodes;
using UnityEngine;
using UnityEngine.Serialization;

namespace BehaviourTrees
{
    public class BehaviourTreeManager : MonoBehaviour
    {
        public BtNode rootNode;

        public float speed;
        public float detectionRange;
        public float attackRange;
        public float maxHp;
        public float currentHp;
        public float lowLifePercentage;
        
        public Vector3 startPosition;
        public List<Transform> patrolPoints;
        public Transform target;

        [HideInInspector] public List<Transform> enemiesNearMe;
        
        private void Start()
        {
            InitializeTree();
            
            currentHp = maxHp;
            startPosition = transform.position;
        }

        private void InitializeTree()
        {
            rootNode = new GuardRootNode();
            
            rootNode.Setup();
            rootNode.SetManager(this);
        }

        private void Update()
        {
            Tick();
        }

        public void Tick()
        {
            switch (rootNode.Process())
            {
                case EBtStatus.Running:
                    rootNode.Reset();
                    break;
                case EBtStatus.Success:
                    rootNode.Reset();
                    break;
                case EBtStatus.Failure:
                    rootNode.Reset();
                    break;
                case EBtStatus.Unknown:
                    Debug.LogError("Root Returned \"Unknown\".");
                    rootNode.Reset();
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        public bool FindEnemiesNearMe()
        {
            var colliders = Physics2D.OverlapCircleAll(transform.position, detectionRange, 1).ToList();
            
            enemiesNearMe = new List<Transform>();  // <-- *

            foreach (var c in colliders)
            {
                if (c.gameObject.CompareTag("Player"))
                {
                    enemiesNearMe.Add(c.transform);
                }
            }

            if (enemiesNearMe.Count <= 0 || (!enemiesNearMe.Contains(target) && target))
            {
                target = null;
                return false;
            }

            if (!target)
            {
                var bestDistance = detectionRange * 2f;
                Transform bestTarget = null;
                foreach (var c in enemiesNearMe)
                {
                    var d = Vector2.Distance(transform.position, c.position);
                    if (d < bestDistance)
                    {
                        bestDistance = d;
                        bestTarget = c;
                    }
                    
                    target = bestTarget;
                }
            }
            
            return enemiesNearMe.Count > 0;
        }

        public bool MoveTowards(Vector2 targetPosition)
        {
            var moveDistance = speed * Time.deltaTime;

            if (Vector2.Distance(targetPosition, transform.position) > moveDistance)
            {
                transform.position +=
                    (Vector3)(moveDistance * (targetPosition - (Vector2)transform.position).normalized);
                return false;
            }
            else
            {
                transform.position = targetPosition;
                return true;
            }
        }

        public void FleeFrom(Vector2 targetPosition)
        {
            var moveDistance = speed * Time.deltaTime;
            
            transform.position += (Vector3)(moveDistance * ((Vector2)transform.position - targetPosition).normalized);
            
        }

        public bool IsTargetInRangeOfAttack()
        {
            return Vector2.Distance(transform.position, target.position) <= attackRange;
        }
    }
}
