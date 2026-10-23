using System.IO.Pipes;
using System.Xml.Schema;
using UnityEngine;

public class ZoneComponent : MonoBehaviour
{
    private ParticleSystem ps;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ps = GetComponent<ParticleSystem>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == gameObject.tag)
        {
            Destroy(other.gameObject);
            print("Collected " + gameObject.tag);
            if(TaskController.instance.TaskUpdate(gameObject.tag))
            ps.Play();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
