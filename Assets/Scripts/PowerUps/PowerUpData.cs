using UnityEngine;

public enum PowerUpType
{
    AttackDamage,
    MaxHealth,
    MovementSpeed,
    AttackSpeed,
    Heal,
    DashCooldown
}

[CreateAssetMenu(
    fileName = "NewPowerUp",
    menuName = "Paladin's Plight/Power-Up"
)]
public class PowerUpData : ScriptableObject
{
    [Header("Power-Up Information")]

    public string powerUpName;

    [TextArea(2, 5)]
    public string description;

    public Sprite icon;

    [Header("Power-Up Effect")]

    public PowerUpType powerUpType;

    [Min(0f)]
    public float effectAmount;
}