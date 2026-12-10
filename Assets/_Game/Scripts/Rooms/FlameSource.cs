using UnityEngine;

//Flame the player touches to set themselves on fire. Needs a trigger collider and a BurnStatus somewhere in the scene.
[RequireComponent(typeof(Collider2D))]
public class FlameSource : MonoBehaviour
{
    void Start()
    {
        if (BurnStatus.Instance == null)
        {
            Debug.LogWarning($"{name} has no BurnStatus to light. Add the BurnStatus prefab to the scene.", this);
        }
    }

    void OnTriggerEnter2D(Collider2D other) => TryIgnite(other);
    void OnTriggerStay2D(Collider2D other) => TryIgnite(other);

    void TryIgnite(Collider2D other)
    {
        BurnStatus burnStatus = BurnStatus.Instance;
        if (burnStatus != null && !burnStatus.IsBurning && other.GetComponentInParent<Player>() != null)
        {
            burnStatus.Ignite();
        }
    }
}
