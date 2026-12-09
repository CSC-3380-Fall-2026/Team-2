using UnityEngine;

//The player has no health: any enemy hit uses up a shield, or kills the player if there are none.
[RequireComponent(typeof(Player))]
public class PlayerHealth : MonoBehaviour
{
    private Player player;
    private float ramGraceUntil;

    void Awake()
    {
        player = GetComponent<Player>();
    }

    //Called when the player damages an enemy, so that enemy can't hit back with its body right after the bounce.
    public void RegisterRam()
    {
        ramGraceUntil = Time.time + CombatSettings.Instance.ramGraceTime;
    }

    //contactAttack = body, melee or charge attacks. A fast-moving player wins those.
    //Projectiles and explosions pass false and always hit.
    public void TakeHit(bool contactAttack)
    {
        if (player == null || player.isDead || player.IsInvulnerable) return;

        if (contactAttack)
        {
            bool movingFast = player.ImpactSpeed >= CombatSettings.Instance.speedThreshold;
            if (movingFast || Time.time < ramGraceUntil) return;
        }

        if (player.TryUseShield())
        {
            Debug.Log("Shield absorbed an enemy hit. Shields left: " + player.numOfShield);
            return;
        }

        Debug.Log("Player defeated by an enemy");
        player.Death();
    }
}
