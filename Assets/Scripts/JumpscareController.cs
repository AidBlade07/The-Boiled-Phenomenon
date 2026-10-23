// using System.Numerics;
// using System.Reflection;
// using System.Security.Cryptography.X509Certificates;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class JumpscareController : MonoBehaviour
{
    public static JumpscareController instance {get; private set;}

    public Image scaryFace;

    [Range(0, 1)]
    public float fadeOutSpeed;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    public void ShowFace()
    {
        scaryFace.enabled = true;
        StartCoroutine(FadeOut());
    }

    IEnumerator FadeOut()
    {
        for(float alpha = 1f; alpha >= 0f; alpha -= fadeOutSpeed)
        {
            yield return null;
            scaryFace.color = new Color(1, 1, 1, alpha);
        }
    }
    void Awake()
    {
        if(instance != null && instance != this)
        {
            Destroy(instance);
        }

        instance = this;
    }

    // Update is called once per frame
    void Update()
    {
        if (scaryFace.enabled)
        {
            int x = Random.Range(-20, 20);
            int y = Random.Range(-20, 20);
            scaryFace.GetComponent<RectTransform>().anchoredPosition = new Vector2(x, y);
        }
    }
}
