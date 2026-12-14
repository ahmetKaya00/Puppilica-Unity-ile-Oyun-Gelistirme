using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

public enum EnemyState
{
    Patrol,
    Chase,
    Search,
    Attack
}

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(EnemyVision))]
public abstract class BaseEnemy : MonoBehaviour, IDamageable
{
    [SerializeField] protected EnemyDataSO enemyData;
    [SerializeField]private List<Transform> waypoints = new List<Transform>();
    protected float currentHealth;

    public UnityEvent onDamageTaken;
    public UnityEvent onEnemyDied;

    protected NavMeshAgent agent;
    protected EnemyVision vision;
    protected Transform currentTarget;

    private EnemyState currentState = EnemyState.Patrol;
    private int currentWaypointIndex = 0;
    private float waitTimer = 0f;
    private Vector3 lastKnownPosition;

    private float nextAttackTime = 0f;


    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        vision = GetComponent<EnemyVision>();
    }


    protected virtual void Start()
    {
        if(enemyData == null)
        {
            Debug.Log($"{gameObject.name} objesine EnemyDataSO atanmış!");
            return;
        }

        currentHealth = enemyData.maxHealth;

        agent.speed = enemyData.patrolSpeed;
        agent.stoppingDistance = enemyData.attackRange;

        if(waypoints.Count > 0)
        {
            agent.SetDestination(waypoints[0].position);
        }
    }

    protected virtual void Update()
    {
        if (enemyData == null || !agent.isOnNavMesh) return;
        Transform visiblePlayer = vision.FindVisibleTarget(enemyData.viewRadius, enemyData.viewAngle);
        if(visiblePlayer != null)
        {
            currentTarget = visiblePlayer;
            lastKnownPosition = visiblePlayer.position;

            float distance = Vector3.Distance(transform.position, currentTarget.position);

            if(distance <= enemyData.attackRange)
            {
                SwitchState(EnemyState.Attack);
            }
            else
            {
                SwitchState(EnemyState.Chase);
            }
        }else if(currentState == EnemyState.Chase || currentState == EnemyState.Attack){
            currentTarget = null;
            SwitchState(EnemyState.Search);
        }

        switch(currentState)
        {
            case EnemyState.Patrol:
                HandlePatrol();
                break; 
            case EnemyState.Chase:
                HandleChase();
                break;
            case EnemyState.Search:
                HandleSearch();
                break;
            case EnemyState.Attack:
                HandleAttack();
                break;
        }
    }

    private void SwitchState(EnemyState newState)
    {
        if (currentState == newState) return;
        currentState = newState;

        switch(currentState)
        {
            case EnemyState.Patrol:
                agent.speed = enemyData.patrolSpeed;
                agent.stoppingDistance = 0.2f;
                Debug.Log($"<color=white>[AI]</color> {enemyData.enemyName} devriyeye döndü!");
                break;
            case EnemyState.Chase:
                agent.speed = enemyData.chaseSpeed;
                agent.stoppingDistance = enemyData.attackRange;
                Debug.Log($"<color=white>[AI-ALARM]</color> {enemyData.enemyName} oyuncuyu kovalıyor!");
                break;
            case EnemyState.Search:
                agent.speed = enemyData.chaseSpeed;
                agent.stoppingDistance = 0.5f;
                agent.SetDestination(lastKnownPosition);
                Debug.Log($"<color=white>[AI-ARAMA]</color> {enemyData.enemyName} hedefi kaybetti, son görülen noktaya bakıyor.");
                break;
            case EnemyState.Attack:
                agent.stoppingDistance = enemyData.attackRange;
                Debug.Log($"<color=white>[AI-SALDIRI]</color> {enemyData.enemyName} oyuncuya saldırıyor!");
                break;
        }
    }

    private void HandlePatrol()
    {
        if (waypoints.Count == 0) return;
        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            waitTimer += Time.deltaTime;
            if (waitTimer >= enemyData.waypointWaitTime)
            {
                waitTimer = 0f;
                currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Count;
                agent.SetDestination(waypoints[currentWaypointIndex].position);
            }
        }
    }

    private void HandleChase()
    {
        if (currentTarget != null) 
        {
            agent.SetDestination(currentTarget.position);
        }
    }

    private void HandleSearch()
    {
        if(!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            waitTimer += Time.deltaTime;
            if(waitTimer >= 2.0f)
            {
                waitTimer = 0f;
                if(waypoints.Count > 0)
                    agent.SetDestination(waypoints[currentWaypointIndex].position);

                SwitchState(EnemyState.Patrol);
            }
        }
    }

    private void HandleAttack()
    {
        if (currentTarget == null) return;
        Vector3 dir = (currentTarget.position - transform.position).normalized;
        dir.y = 0f;
        if(dir != Vector3.zero)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), Time.deltaTime * 10f);
        }

        if(Time.time >= nextAttackTime)
        {
            Attack();
            nextAttackTime = Time.time + enemyData.attackCooldown;
        }
    }
    private void FaceTarget()
    {
        Vector3 direction = (currentTarget.position - transform.position).normalized;
        direction.y = 0f;
        if (direction != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 8f);
        }
    }

    public virtual void TakeDamage(float damageAmount)
    {
        currentHealth -= damageAmount;
        Debug.Log($"<color=yellow>[Hasar] {enemyData.enemyName} ({gameObject.name}) {damageAmount} hasar aldı! Kalan can: {currentHealth}</color>");

        onDamageTaken?.Invoke();
        if (currentHealth <= 0 )
        {
            Die();
        }
    }

    public abstract void Attack();

    protected virtual void Die()
    {
        Debug.Log($"<color=red>[Ölüm] {enemyData.enemyName} ({gameObject.name}) öldü!</color>");
        
        onEnemyDied?.Invoke();

        GameEvent.RaiseEnemyKilled(enemyData.enemyName, 100);

        Destroy(gameObject);
    }

    private void OnDrawGizmos()
    {
        if(enemyData == null) return;

        Gizmos.color = new Color(1f, 1f, 0f, 0.3f);
        Gizmos.DrawWireSphere(transform.position, enemyData.viewRadius);

        Vector3 leftBoundary = Quaternion.Euler(0, -enemyData.viewAngle / 2f, 0) * transform.forward;
        Vector3 rightBoundary = Quaternion.Euler(0, enemyData.viewAngle / 2f, 0) * transform.forward;

        Gizmos.color = Color.cyan;
        Gizmos.DrawRay(transform.position + Vector3.up * 1.5f, leftBoundary * enemyData.viewRadius);
        Gizmos.DrawRay(transform.position + Vector3.up * 1.5f, rightBoundary * enemyData.viewRadius);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, enemyData.attackRange);

        if(waypoints != null && waypoints.Count > 0)
        {
            Gizmos.color = Color.green;
            for (int i = 0; i < waypoints.Count; i++)
            {
                if (waypoints[i] == null) continue;
                Vector3 nextWp = waypoints[(i + 1) % waypoints.Count].position;
                Gizmos.DrawLine(waypoints[i].position, nextWp);
            }
        }
    }
}
