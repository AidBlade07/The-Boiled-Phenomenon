using UnityEngine;

public class SightCheck : MonoBehaviour
{
    public bool isLooking;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    void StopLooking()
    {
        isLooking = false;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 origin = Camera.main.transform.position;

        Vector3 direction = Camera.main.transform.forward;
        if(Physics.Raycast(origin, direction, out RaycastHit hitInfo, Mathf.Infinity, Physics.DefaultRaycastLayers))
        {
            if(hitInfo.collider.gameObject.name == gameObject.name)
            {                
                isLooking = true;
                CancelInvoke("StopLooking");
                Invoke("StopLooking", 0.1f);
            }
        }    
    }
}
