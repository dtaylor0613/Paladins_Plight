using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class PowerUpCard : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text nameText;
    public TMP_Text descriptionText;
    public Image iconImage;
    public Button selectButton;

    private PowerUpData assignedPowerUp;
    private Action<PowerUpData> selectionCallback;

    public void Setup(
        PowerUpData powerUp,
        Action<PowerUpData> callback
    )
    {
        assignedPowerUp = powerUp;
        selectionCallback = callback;

        // Display power-up name
        nameText.text = powerUp.powerUpName;

        // Display power-up description
        descriptionText.text = powerUp.description;

        // Display the icon only if one exists
        if (iconImage != null)
        {
            iconImage.sprite = powerUp.icon;
            iconImage.enabled = powerUp.icon != null;
            iconImage.preserveAspect = true;
        }

        // Configure the selection button
        selectButton.onClick.RemoveListener(SelectPowerUp);
        selectButton.onClick.AddListener(SelectPowerUp);

        selectButton.interactable = true;
    }

    void SelectPowerUp()
    {
        if (assignedPowerUp == null)
            return;

        selectionCallback?.Invoke(assignedPowerUp);
    }

    void OnDestroy()
    {
        if (selectButton != null)
        {
            selectButton.onClick.RemoveListener(
                SelectPowerUp
            );
        }
    }
}