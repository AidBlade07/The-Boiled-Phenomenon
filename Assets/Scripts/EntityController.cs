// using System.Security.Cryptography.X509Certificates;
using UnityEngine;

public class EntityController : MonoBehaviour
{


    private float lookTime = 0f;
    public float timeLimit = 0.5f;
    private SightCheck sightCheck;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sightCheck = GetComponent<SightCheck>();
    }

    // Update is called once per frame
    void Update()
    {
        if(sightCheck.isLooking)
        {           
            lookTime += Time.deltaTime;
            if(lookTime >= timeLimit)
            {
                print("Jump scare");
                lookTime = 0f;
                Destroy(gameObject);
                JumpscareController.instance.ShowFace();
            }
        }
        else
        {
            lookTime = 0f;
        }
    }
}
