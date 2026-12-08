using UnityEngine;

//Place where carried keys finally count (the Map 2 Hub). Every key the player is carrying is collected and saved.
//With no trigger collider, arriving in the scene is enough. With a trigger collider, the player has to walk into it.
public class KeyDropOff : MonoBehaviour
{
    void Start()
    {
        Collider2D col = GetComponent<Collider2D>();
        if (col == null || !col.isTrigger)
        {
            KeyItem.CollectCarriedKeys();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<Player>() != null)
        {
            KeyItem.CollectCarriedKeys();
        }
    }
}
