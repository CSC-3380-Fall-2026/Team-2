using UnityEngine;

//Water that puts out a burning player (Map 2 Room 2).
public class WaterPool : MonoBehaviour
{
    [SerializeField] private BurnStatus burnStatus;

    void OnTriggerEnter2D(Collider2D other) => TryExtinguish(other);
    void OnTriggerStay2D(Collider2D other) => TryExtinguish(other);

    void TryExtinguish(Collider2D other)
    {
        if (burnStatus != null && burnStatus.IsBurning && other.GetComponentInParent<Player>() != null)
        {
            burnStatus.Extinguish();
        }
    }
}
