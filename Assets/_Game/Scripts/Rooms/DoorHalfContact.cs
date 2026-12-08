using UnityEngine;

//Forwards collisions on a door half to its TimedSlidingDoor
public class DoorHalfContact : MonoBehaviour
{
    public TimedSlidingDoor door;

    void OnCollisionEnter2D(Collision2D collision) => Report(collision);
    void OnCollisionStay2D(Collision2D collision) => Report(collision);

    void Report(Collision2D collision)
    {
        Player player = collision.collider.GetComponentInParent<Player>();
        if (player != null && door != null)
        {
            door.OnPlayerTouch(player);
        }
    }
}
