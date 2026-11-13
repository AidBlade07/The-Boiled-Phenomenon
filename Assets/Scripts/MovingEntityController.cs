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


    [SerializeField, Tooltip("how many units the entity moves per second"), Range(1, 100)]
    private float eMovementSpeed;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    void ChasePlayer()
    {
        transform.LookAt(targetT);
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
        float distance = (targetT.position - transform.position).magnitude;

        // if the player is close the entity either chases or flees, flees if you look at them.
        // if the player isnt close the entity goes back and forth between roaming and idling on a timer.
    }

    // Update is called once per frame
    void Update()
    {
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
