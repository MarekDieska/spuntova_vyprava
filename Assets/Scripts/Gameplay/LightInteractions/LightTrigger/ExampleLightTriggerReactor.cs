using UnityEngine;

// Example of an object controlled by the Unity event of a LightTrigger.
public class ExampleLightTriggerReactor : MonoBehaviour
{
    public void ToggleSomething(bool isActivated)
    {
        Debug.Log($"YEAHOOOO! {isActivated}");
        gameObject.SetActive(!isActivated);
    }
}
