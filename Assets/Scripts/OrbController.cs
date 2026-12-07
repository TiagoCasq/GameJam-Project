using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SocialPlatforms;

public class OrbController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private List<Transform> routePoints = new();

    [Header("Settings")]
    [SerializeField] private float patrolWaitTime = 2f;
    [SerializeField] private float stopAtDistance = 0.5f;

    private NavMeshAgent _agent;
    private int _currentPatrolIndex;
    private bool _isWaiting;

    private GhostHandler MainHandler;

    private void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
    }
    private void Start()
    {
        GotoTheNextPoint();
        MainHandler = GhostHandler.Instance;

        bool HasAttachment = MainHandler.GetAttachment();

        if (HasAttachment)
        {
            routePoints = MainHandler.GetPositions();
        }
    }

    void FixedUpdate()
    {
        Patrol();
    }

    private void Patrol()
    {
        if (_isWaiting) return;
        if (!_agent.pathPending && _agent.remainingDistance <= stopAtDistance)
        {
            StartCoroutine(WaitAtPatrolPoint());
        }
    }

    private IEnumerator WaitAtPatrolPoint()
    {
        _isWaiting = true;
        _agent.isStopped = true;

        yield return new WaitForSeconds(patrolWaitTime);

        _agent.isStopped = false;
        GotoTheNextPoint();
        _isWaiting = false;
    }
    private void GotoTheNextPoint()
    {

        if (routePoints.Count == 0) return;

        _agent.SetDestination(routePoints[_currentPatrolIndex].position);
        _currentPatrolIndex = (_currentPatrolIndex + 1) % routePoints.Count;
    }
}
