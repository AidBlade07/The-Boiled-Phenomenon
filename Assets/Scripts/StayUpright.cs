using UnityEngine;

public class StayUpright
{
    public static void MakeUpright(Transform transform)
    {
        transform.localEulerAngles = Vector3.Scale(transform.localEulerAngles, Vector3.up);
    }
}
