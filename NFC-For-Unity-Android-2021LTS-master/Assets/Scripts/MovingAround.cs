using UnityEngine;
using UnityEngine.AI;

public class MovingAround : MonoBehaviour
{
    private NavMeshAgent agent;
    private Camera mainCam;
    private Animator animator;

    private bool isDragging = false;
    private float idleTimer = 0f;
    private float nextWanderTime;

    [Header("Movement Settings")]
    public float walkSpeed = 1.5f; 
    public float acceleration = 3f;

    [Header("Wander Settings")]
    public float wanderRadius = 5f;
    public float minWanderDelay = 3f;
    public float maxWanderDelay = 6f;

    [Header("Interaction Settings")]
    public float nearbyCheckRadius = 2f;
    public LayerMask characterLayer;

    public ColouredCharac ColouredCharac;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        mainCam = Camera.main;
        animator = GetComponentInChildren<Animator>();

        agent.speed = walkSpeed;
        agent.acceleration = acceleration;

        SetNextWanderTime();
    }

    void Update()
    {
#if UNITY_EDITOR || UNITY_STANDALONE
        HandleMouseInput();
#elif UNITY_ANDROID || UNITY_IOS
        HandleTouchInput();
#endif

        if (!isDragging && !agent.pathPending && agent.remainingDistance < 0.3f)
        {
            idleTimer += Time.deltaTime;
            if (idleTimer >= nextWanderTime)
            {
                WanderRandomly();
                SetNextWanderTime();
            }
        }

        UpdateAnimationState();
    }

    void HandleMouseInput()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = mainCam.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit) && hit.transform == transform)
            {
                isDragging = true;
                agent.isStopped = true;
            }
        }

        if (isDragging && Input.GetMouseButton(0))
        {
            MoveWithCursor(Input.mousePosition);
        }

        if (isDragging && Input.GetMouseButtonUp(0))
        {
            isDragging = false;
            SetDestinationUnderCursor(Input.mousePosition);
            CheckNearbyCharacters();
        }
    }

    void HandleTouchInput()
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            Ray ray = mainCam.ScreenPointToRay(touch.position);
            RaycastHit hit;

            switch (touch.phase)
            {
                case TouchPhase.Began:
                    if (Physics.Raycast(ray, out hit) && hit.transform == transform)
                    {
                        isDragging = true;
                        agent.isStopped = true;
                    }
                    break;

                case TouchPhase.Moved:
                    if (isDragging) MoveWithCursor(touch.position);
                    break;

                case TouchPhase.Ended:
                case TouchPhase.Canceled:
                    if (isDragging)
                    {
                        isDragging = false;
                        SetDestinationUnderCursor(touch.position);
                        CheckNearbyCharacters();
                    }
                    break;
            }
        }
    }

    void MoveWithCursor(Vector2 screenPos)
    {
        Ray ray = mainCam.ScreenPointToRay(screenPos);
        Plane groundPlane = new Plane(Vector3.up, Vector3.zero);
        float distance;

        if (groundPlane.Raycast(ray, out distance))
        {
            Vector3 point = ray.GetPoint(distance);
            transform.position = new Vector3(point.x, transform.position.y, point.z);
        }
    }

    void SetDestinationUnderCursor(Vector2 screenPos)
    {
        Ray ray = mainCam.ScreenPointToRay(screenPos);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            agent.isStopped = false;
            agent.SetDestination(hit.point);
            idleTimer = 0f;
        }
    }

    void WanderRandomly()
    {
        Vector3 randomDirection = Random.insideUnitSphere * wanderRadius;
        randomDirection += transform.position;

        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomDirection, out hit, wanderRadius, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }
        idleTimer = 0f;
    }

    void SetNextWanderTime()
    {
        nextWanderTime = Random.Range(minWanderDelay, maxWanderDelay);
    }

    void CheckNearbyCharacters()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, nearbyCheckRadius, characterLayer);

        foreach (Collider col in hits)
        {
            if (col.transform != transform)
            {
                Debug.Log($"Found nearby character: {col.name}");
                ColouredCharac ourColor = GetComponent<ColouredCharac>();

                if (!ourColor.isMixed)
                {
                    ColouredCharac color = col.GetComponent<ColouredCharac>();
                    Coloures.instance.MixColour(ourColor.ColorType, color.ColorType);
                }
            }
        }
    }

    void UpdateAnimationState()
    {
        bool isWalking = agent.velocity.magnitude > 0.1f && agent.remainingDistance > agent.stoppingDistance;
        animator.SetBool("IsWalking", isWalking);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, nearbyCheckRadius);
    }
}
