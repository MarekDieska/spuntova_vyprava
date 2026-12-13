using System;
using UnityEngine;
using UnityEngine.Events;

// Switch that is on only while the player's light shines on it.
[RequireComponent(typeof(Collider2D))]
public class LightTrigger : MonoBehaviour, ILightReactable
{
    // The Unity event is set up in the inspector, the C# event is used from code
    [SerializeField] private UnityEvent<bool> OnLightTriggerEvent;
    public event Action<bool> OnLightTriggerAction;
    private bool isActivated = false;
    public void OnLightEnter()
    {
        if (!isActivated)
        {
            OnLightTriggerEvent?.Invoke(true);
            OnLightTriggerAction?.Invoke(true);
            isActivated = true;
        }
    }

    public void OnLightExit()
    {
        if (isActivated)
        {
            isActivated = false;
            OnLightTriggerEvent?.Invoke(false);
            OnLightTriggerAction?.Invoke(false);
        }
    }

    public void OnLightStay(float deltaTime)
    {
    }
}
