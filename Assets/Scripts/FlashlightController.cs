using UnityEngine;

public class FlashlightController : PickupComponent
{
    public override void OnActivate()
    {
        transform.GetChild(0).gameObject.SetActive(!transform.GetChild(0).gameObject.activeSelf);
    }
}