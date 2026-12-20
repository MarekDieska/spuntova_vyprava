using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class StageExitTrigger : MonoBehaviour
{
    [SerializeField] private StageExit exit;

    private void OnTriggerEnter2D(Collider2D other) => exit.TryExit(other);
}
