using UnityEngine;

public class PlayerAnimationEvents : MonoBehaviour
{
    [Header("References")]
    public PlayerCombat playerCombat;

    void Awake()
    {
        if (playerCombat == null)
        {
            playerCombat = GetComponentInParent<PlayerCombat>();
        }
    }

    // Called by the sword attack animation
    public void AttackHit()
    {
        if (playerCombat != null)
        {
            playerCombat.PerformAttackHit();
        }
    }
}