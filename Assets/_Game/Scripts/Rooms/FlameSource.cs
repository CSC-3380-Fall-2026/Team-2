using UnityEngine;

//Flame the player touches to set themselves on fire (Map 2 Room 2).
public class FlameSource : MonoBehaviour
{
    [SerializeField] private BurnStatus burnStatus;

    void OnTriggerEnter2D(Collider2D other) => TryIgnite(other);
    void OnTriggerStay2D(Collider2D other) => TryIgnite(other);

    void TryIgnite(Collider2D other)
    {
        if (burnStatus != null && other.GetComponentInParent<Player>() != null)
        {
            burnStatus.Ignite();
        }
    }
}
