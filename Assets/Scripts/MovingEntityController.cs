using UnityEngine;

public class MovingEntityController : MonoBehaviour
{
    
    public enum EntityState
    {
        Chasing,
        Fleeing,
        Idle,
        Roaming
    }

    public EntityState currentState = EntityState.Roaming;

    [SerializeField]
    private Transform targetT;

    public float enemDistance;
    private SightCheck sightCheck;


    [SerializeField, Tooltip("how many units the entity moves per second"), Range(1, 100)]
    private float eMovementSpeed;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sightCheck = GetComponent<SightCheck>();
    }

    void ChasePlayer()
    {
        transform.LookAt(targetT);
        StayUpright.MakeUpright(transform);
        transform.Rotate(0, 180, 0);        
        transform.Translate(transform.forward * Time.deltaTime * eMovementSpeed);
    }
    void RunAway()
    {
    }
    void RoamMap()
    {
        
    }

    private void ChooseState()
    {
        Vector3 diff = targetT.position - transform.position;
        float distance = diff.magnitude;
        if(distance <= enemDistance)
        {
            currentState = EntityState.Chasing;
            RaycastHit hit;
            if(Physics.Raycast(transform.position, diff, out hit, enemDistance))
            {
                if(hit.collider.gameObject.tag != "Player")
                {
                    currentState = EntityState.Roaming;
                }
            }
            
            if(sightCheck.isLooking)
            {
                currentState = EntityState.Fleeing;
            }
        }
        // if the player is close the entity either chases or flees, flees if you look at them.
        // if the player isnt close the entity goes back and forth between roaming and idling on a timer.
    }

    // Update is called once per frame
    void Update()
    {
        if (sightCheck.isLooking)
        {
            currentState = EntityState.Fleeing;
        }
        ChooseState();

        switch (currentState)
        {
            case EntityState.Chasing:
                ChasePlayer();
                break;
            case EntityState.Fleeing:
                RunAway();
                break;
            case EntityState.Roaming:
                RoamMap();
                break;    
            default:
                currentState = EntityState.Chasing;
                break;
        }
    }
}
