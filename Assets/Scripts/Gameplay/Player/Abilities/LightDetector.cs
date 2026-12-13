using System.Collections.Generic;
using UnityEngine;

// Placed on the light's collider, tells the objects inside it that they are lit.
public class LightDetector : MonoBehaviour
{
    private HashSet<ILightReactable> activeRelatables = new HashSet<ILightReactable>();
    private readonly List<ILightReactable> iterationBuffer = new List<ILightReactable>();
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out ILightReactable reactable))
        {
            activeRelatables.Add(reactable);
            reactable.OnLightEnter();
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out ILightReactable reactable))
        {
            activeRelatables.Remove(reactable);
            reactable.OnLightExit();
        }
    }
    private void Update()
    {
        // A destroyed Unity object is not a real null behind an interface, so it has to be checked as Object
        activeRelatables.RemoveWhere(r => r == null || (r is Object unityObj && unityObj == null));

        // Iterate over a copy, because OnLightStay can remove objects from the set
        iterationBuffer.Clear();
        iterationBuffer.AddRange(activeRelatables);

        for (int i = 0; i < iterationBuffer.Count; i++)
        {
            ILightReactable reactable = iterationBuffer[i];
            if (activeRelatables.Contains(reactable))
            {
                reactable.OnLightStay(Time.deltaTime);
            }
        }
    }
}
