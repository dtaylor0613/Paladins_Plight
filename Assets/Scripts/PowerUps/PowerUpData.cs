using UnityEngine;

public enum PowerUpType
{
    AttackDamage,
    MaxHealth,
    MovementSpeed,
    AttackSpeed,
    Heal,
    DashCooldown,
    Fireball
}

[CreateAssetMenu(
    fileName = "NewPowerUp",
    menuName = "Paladin's Plight/Power-Up")]
public class PowerUpData : ScriptableObject
{
    public string powerUpName;

    [TextArea]
    public string description;

    public Sprite icon;

    public PowerUpType powerUpType;

    public float effectAmount;
}