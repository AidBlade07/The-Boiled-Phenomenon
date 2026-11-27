// using System.ComponentModel;
// using System.Numerics;
// using System.Runtime.InteropServices;
// using System.Threading.Tasks.Dataflow;
using System.Collections;
using UnityEngine;

public class PickupComponent : MonoBehaviour
{
    new private Renderer renderer;
    private Material material;
    Rigidbody rb;
    Collider collider;
    public float speedMulti = 1f;    
    public bool faceForward = false;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        renderer = GetComponent<Renderer>();
        material = renderer.material;
        rb = GetComponent<Rigidbody>();
        collider = GetComponent<Collider>();
    }



    // Update is called once per frame
    void Update()
    {
        
    }

    public void EnableHighlight()
    {
        CancelInvoke("DisableHighlight");
        material.EnableKeyword("_EMISSION");
        Invoke("DisableHighlight", 0.1f);    
    }

    public void DisableHighlight()
    {
        material.DisableKeyword("_EMISSION");
    }

    public void Pickup(Transform newParent)
    {
        transform.parent = newParent;
        rb.isKinematic = true;
        collider.isTrigger = true;

        if (faceForward)
        {
            StartCoroutine(FaceForwardRoutine());
        }
    }

    IEnumerator FaceForwardRoutine()
    {
        Vector3 startPos = transform.localPosition;
        Vector3 endPos = new Vector3(0.7f, -0.4f, 1.4f);

        Quaternion startRot = transform.localRotation;
        Quaternion endRot = Quaternion.Euler(0, 0, 0);

        for(float t = 0; t <= 1; t += 0.01f)
        {
            transform.localPosition = Vector3.Lerp(startPos, endPos, t);

            transform.localRotation = Quaternion.Slerp(startRot, endRot, t);

            yield return null;
        }
    }

    public void Drop()
    {
        transform.parent = null;
        rb.isKinematic = false;
        collider.isTrigger = false;
    }

    public virtual void OnActivate()
    {
        
    }
}