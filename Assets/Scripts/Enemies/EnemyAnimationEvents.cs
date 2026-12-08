using UnityEngine;

public class EnemyAnimationEvents : MonoBehaviour
{
    [Header("References")]
    public EnemyCombat enemyCombat;

    void Awake()
    {
        if (enemyCombat == null)
        {
            enemyCombat = GetComponentInParent<EnemyCombat>();
        }
    }

    public void AttackHit()
    {
        if (enemyCombat != null)
        {
            enemyCombat.PerformAttackHit();
        }
    }
}