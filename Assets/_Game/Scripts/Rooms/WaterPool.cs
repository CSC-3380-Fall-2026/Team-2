using UnityEngine;

//Water that puts out a burning player. Needs a trigger collider and a BurnStatus somewhere in the scene.
[RequireComponent(typeof(Collider2D))]
public class WaterPool : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other) => TryExtinguish(other);
    void OnTriggerStay2D(Collider2D other) => TryExtinguish(other);

    void TryExtinguish(Collider2D other)
    {
        BurnStatus burnStatus = BurnStatus.Instance;
        if (burnStatus != null && burnStatus.IsBurning && other.GetComponentInParent<Player>() != null)
        {
            burnStatus.Extinguish();
        }
    }
}
