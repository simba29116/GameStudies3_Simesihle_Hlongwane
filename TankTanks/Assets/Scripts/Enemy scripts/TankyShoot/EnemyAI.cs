using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    public enum AIState
    {
        Roam,
        Patrol,
        Chase,
        Investigate
    }

    [Header("References")]
    public Transform player;
    private NavMeshAgent agent;

    [Header("Vision")]
    public float viewDistance = 15f;
    [Range(0, 360)]
    public float viewAngle = 90f;
    public LayerMask obstacleMask;

    [Header("Movement")]
    public float patrolSwitchTime = 20f;
    public float roamRadius = 10f;

    [Header("Patrol")]
    public float patrolDistance = 15f;
    public float wallCheckDistance = 2f;
    public LayerMask wallMask;

    private Vector3 patrolStartPosition;
    private Vector3 patrolTargetPosition; 

    [Header("Combat")]
    public float shootingDistance = 10f;

    [Header("Movement Speeds")]
    public float roamSpeed = 3.5f;
    public float patrolSpeed = 4f;
    public float chaseSpeed = 6f;

    [HideInInspector] public bool canShootPlayer;

    private AIState currentState;

    private int patrolIndex;
    private float stateTimer;

    private Vector3 lastKnownPosition;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        currentState = AIState.Patrol;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

        if (playerObj != null)
        {
            player = playerObj.transform;
        }

        patrolStartPosition = transform.position;
        patrolTargetPosition =
            patrolStartPosition + transform.forward * patrolDistance;

        agent.SetDestination(patrolTargetPosition);
    }

    private void Update()
    {
        stateTimer += Time.deltaTime;

        bool seesPlayer = CanSeePlayer();

        if (seesPlayer)
        {
            lastKnownPosition = player.position;
            currentState = AIState.Chase;
        }

        switch (currentState)
        {
            case AIState.Roam:
                HandleRoam();
                break;

            case AIState.Patrol:
                HandlePatrol();
                break;

            case AIState.Chase:
                HandleChase();
                break;

            case AIState.Investigate:
                HandleInvestigate();
                break;
        }

        canShootPlayer =
            seesPlayer &&
            Vector3.Distance(transform.position, player.position) <= shootingDistance;
    }

    void HandleRoam()
    {
        agent.speed = roamSpeed;
       
        if (!agent.pathPending && agent.remainingDistance < 1f)
        {
            PickRoamPoint();
        }

        if (stateTimer >= patrolSwitchTime)
        {
            stateTimer = 0f;

            currentState = AIState.Patrol;

            // Pick a random facing direction
            transform.Rotate(0f, Random.Range(-90f, 90f), 0f);

            patrolStartPosition = transform.position;

            patrolTargetPosition =
                transform.position +
                transform.forward * patrolDistance;

            agent.SetDestination(patrolTargetPosition);
        }
    }

    void HandlePatrol()
    {
        agent.speed = patrolSpeed;
      
        CheckForWall();

        if (!agent.pathPending && agent.remainingDistance < 1f)
        {
            Vector3 temp = patrolStartPosition;
            patrolStartPosition = patrolTargetPosition;
            patrolTargetPosition = temp;

            agent.SetDestination(patrolTargetPosition);
        }

        if (stateTimer >= patrolSwitchTime)
        {
            stateTimer = 0f;

            currentState = AIState.Roam;
            PickRoamPoint();
        }
    }

    void HandleChase()
    {
        agent.speed = chaseSpeed;

        agent.SetDestination(player.position);

        if (!CanSeePlayer())
        {
            currentState = AIState.Investigate;
            agent.SetDestination(lastKnownPosition);
        }
    }

    void HandleInvestigate()
    {
        agent.speed = patrolSpeed;

        if (!agent.pathPending && agent.remainingDistance < 1f)
        {
            currentState = AIState.Roam;
            PickRoamPoint();
        }
    }

    void PickRoamPoint()
    {
        Vector3 randomDirection =
            Random.insideUnitSphere * roamRadius;

        randomDirection += transform.position;

        if (NavMesh.SamplePosition(
            randomDirection,
            out NavMeshHit hit,
            roamRadius,
            NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }
    }

    bool CanSeePlayer()
    {
        if (player == null)
            return false;

        Vector3 direction =
            (player.position - transform.position).normalized;

        float distance =
            Vector3.Distance(transform.position, player.position);

        if (distance > viewDistance)
            return false;

        float angle =
            Vector3.Angle(transform.forward, direction);

        if (angle > viewAngle * 0.5f)
            return false;

        if (Physics.Raycast(
            transform.position + Vector3.up,
            direction,
            out RaycastHit hit,
            viewDistance))
        {
            return hit.transform == player;
        }

        return false;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, viewDistance);

        Vector3 left =
            Quaternion.Euler(0, -viewAngle / 2, 0)
            * transform.forward;

        Vector3 right =
            Quaternion.Euler(0, viewAngle / 2, 0)
            * transform.forward;

        Gizmos.color = Color.blue;

        Gizmos.DrawLine(
            transform.position,
            transform.position + left * viewDistance);

        Gizmos.DrawLine(
            transform.position,
            transform.position + right * viewDistance);
    }
    void CheckForWall()
    {
        Vector3 origin =
            transform.position + Vector3.up * 0.5f;

        if (Physics.Raycast(
            origin,
            transform.forward,
            wallCheckDistance,
            wallMask))
        {
            TurnAroundObstacle();
        }
    }
    void TurnAroundObstacle()
    {
        Vector3 origin =
            transform.position + Vector3.up * 0.5f;

        bool leftBlocked =
            Physics.Raycast(
                origin,
                -transform.right,
                2f,
                wallMask);

        bool rightBlocked =
            Physics.Raycast(
                origin,
                transform.right,
                2f,
                wallMask);

        if (!leftBlocked)
        {
            transform.Rotate(0f, -90f, 0f);
        }
        else if (!rightBlocked)
        {
            transform.Rotate(0f, 90f, 0f);
        }
        else
        {
            transform.Rotate(0f, 180f, 0f);
        }

        patrolStartPosition = transform.position;

        patrolTargetPosition =
            transform.position +
            transform.forward * patrolDistance;

        agent.SetDestination(patrolTargetPosition);
    }
}
