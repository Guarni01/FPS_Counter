using UnityEngine;
using System.Collections;
using UnityEngine.AI;
using System.Linq;

public class Enemy : MonoBehaviour
{
    public int healt = 100;

    public GameObject bulletPrefab;
    public Transform bulletSpawnPoint;
    public GameObject muzzleFlash;
    public float bloom;
    public float fireRate;
    private float lastShotTime = 0f;

    public Material hitMat;

    private Rigidbody rb;
    private Renderer rend;
    private Material originalMaterial;

    //AI Settings
    public int currentPointIndex = 0;
    public Vector3 currentTarget;
    public float positionThreshold;
    public float idleTime = 5f;
    public float attackDistance =5f;
    public float maxVisionDistance = 20f;
    public float minChasingHealth = 30f;

    public Transform[] patrolPoints;
    private float idleTimeCounter;
    private Transform playerTransform;
    private bool canSeePlayer;
    private Vector3 lasKnownPlayerPosition;
    private Vector3 lastPatrolTarget;
    private Vector3 lastChasingTarget;
    private bool hasPatrolTarget;
    private bool hasChasingTarget;

    private NavMeshAgent agent;

    public enum State {Idle, Patrolling, Chasing, Attacking}
    public State state = State.Idle;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rend = GetComponent<Renderer>();
        originalMaterial = rend.material;

        agent = GetComponent<NavMeshAgent>();
        playerTransform = GameObject.FindWithTag("Player").GetComponent<Transform>();
        GameObject patrolPointParent = GameObject.FindWithTag("PatrolPoint");
        patrolPoints = patrolPointParent.GetComponentsInChildren<Transform>().Where(t => t != patrolPointParent.transform).ToArray();

        if (patrolPoints.Length > 0)
        {
            currentTarget = patrolPoints[currentPointIndex % patrolPoints.Length].position;
        }

    }

    // Update is called once per frame
  
    public void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag == "Damage")
        {
            healt -= 10;
            if(healt <= 0)
            {
                Die();
            }
            else
            {
                StartCoroutine(Blink());
            }
        }
    }
    void Die()
    {
       Destroy(gameObject);
    }

    IEnumerator Blink()
    {
        rend.material = hitMat;
        yield return new WaitForSeconds(0.1f);
        rend.material = originalMaterial; 

    }

    void Update()
    {
        LookForPlayer();

        switch (state)
        {
            case State.Idle:
                Idle();
                break;
            case State.Patrolling:
                Patrolling();
                break;  
            case State.Chasing:
                Chasing();
                break;
            case State.Attacking:
                Attacking();
                break; 
        }
       

        LookAtPlayer();
        SetLastKnownPlayerPosition();

    }
    
    private void LookForPlayer()
    {
        Vector3 directionToPlayer = playerTransform.position - transform.position;

        if(Physics.Raycast(transform.position, directionToPlayer, out RaycastHit hit, maxVisionDistance))
        {
            canSeePlayer = hit.transform == playerTransform;

            if (canSeePlayer && state != State.Attacking)
            {
                state = State.Chasing;
            }
        }
    }
    private void Idle()
    {
       agent.ResetPath();
       idleTimeCounter -= Time.deltaTime;
       if (idleTimeCounter <= 0)
       {
           state = State.Patrolling;
           idleTimeCounter = idleTime;
       }

    }
    private void Patrolling()
    {
      if(Vector3.Distance(currentTarget, transform.position) < positionThreshold)
      {
          float chance = Random.Range(0, 100);
          if(chance < 10)
          {
              state = State.Idle;
              return;
          }
          currentPointIndex++;
          currentTarget = patrolPoints[currentPointIndex % patrolPoints.Length].position;

      }

      bool targetChanged = !hasPatrolTarget || currentTarget != lastPatrolTarget;
      bool pathNeedsDestination = !agent.hasPath && !agent.pathPending;
      if (targetChanged || pathNeedsDestination)
      {
          agent.SetDestination(currentTarget);
          lastPatrolTarget = currentTarget;
          hasPatrolTarget = true;
      }
     
    }
    private void Chasing()
    {
          idleTimeCounter = idleTime;
          Vector3 chasingTarget = canSeePlayer ? playerTransform.position : lasKnownPlayerPosition;
          bool targetChanged = !hasChasingTarget || (chasingTarget - lastChasingTarget).sqrMagnitude > 0.01f;
          bool pathNeedsDestination = !agent.hasPath && !agent.pathPending;
          if (targetChanged || pathNeedsDestination)
          {
              agent.SetDestination(chasingTarget);
              lastChasingTarget = chasingTarget;
              hasChasingTarget = true;
          }
          if(healt < minChasingHealth)
          {
              state = State.Patrolling;
          }
          else if(Vector3.Distance(transform.position, playerTransform.position) <= attackDistance && canSeePlayer)
          {
              state = State.Attacking;
          }
          else if (Vector3.Distance(transform.position, playerTransform.position) > maxVisionDistance)
          {
              state = State.Patrolling;
          }
          else if (Vector3.Distance(transform.position, playerTransform.position) < positionThreshold && !canSeePlayer)
          {
              state = State.Patrolling;
          }
    }
    private void Attacking()
    {
        idleTimeCounter= idleTime;
        agent.ResetPath();

        Shoot();

        if(Vector3.Distance(transform.position, playerTransform.position) > attackDistance || !canSeePlayer)
        {
            if(healt < minChasingHealth)
            {
                state = State.Patrolling;
            }
            else
            {
                state = State.Chasing;
            }
        }
    } 
    private void LookAtPlayer()
    {
        if (canSeePlayer)
        {
            transform.LookAt(new Vector3(playerTransform.position.x, transform.position.y, playerTransform.position.z));
        }

    }
    private void SetLastKnownPlayerPosition()
    {
        if (canSeePlayer)
        {
            lasKnownPlayerPosition = playerTransform.position;
        }
    }

    private void Shoot()
    {
        if (Time.time > lastShotTime + fireRate)
        {
            Vector3 directionToPlayer = playerTransform.position - transform.position;
            directionToPlayer.Normalize();

            Quaternion bulletRotation = Quaternion.LookRotation(directionToPlayer);
            float maxInaccuracy = 10f;
            float currentInaccuracy = bloom * maxInaccuracy;
            float randomJaw = Random.Range(-currentInaccuracy, currentInaccuracy);
            float randomPitch = Random.Range(-currentInaccuracy, currentInaccuracy);

            bulletRotation *= Quaternion.Euler(randomPitch, randomJaw + 90, 0f);

            Instantiate(bulletPrefab, bulletSpawnPoint.position, bulletRotation);
            Instantiate(muzzleFlash, bulletSpawnPoint.position, bulletSpawnPoint.rotation);
            lastShotTime = Time.time;  

        }
        
    }
}
