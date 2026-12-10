using UnityEngine;

//Opens the victory screen when the player object collects the pi drop.
public class piVictory : MonoBehaviour {
    private void OnTriggerEnter2D(Collider2D other) {
        Player player = other.GetComponentInParent<Player>();
        pauseMenu menu = pauseMenu.instance;
    
        if (player == null || player.isDead || menu == null) {
            return;
        }

        if (menu.tryWin()) {
            gameObject.SetActive(false);
        }
    }
}