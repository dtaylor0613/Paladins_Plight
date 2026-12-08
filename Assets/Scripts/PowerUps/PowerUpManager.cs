using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

public class PowerUpManager : MonoBehaviour
{
    [Header("Power-Up Pool")]
    public PowerUpData[] availablePowerUps;

    [Header("UI References")]
    public GameObject powerUpPanel;
    public PowerUpCard[] powerUpCards;
    public Canvas gameplayHUD;

    [Header("Player References")]
    public PlayerHealth playerHealth;
    public PlayerMovement playerMovement;
    public PlayerCombat playerCombat;

    [Header("Testing")]
    public bool enableTestKey = true;
    public KeyCode testKey = KeyCode.P;

    public bool IsSelecting { get; private set; }

    public event Action<PowerUpData> OnPowerUpSelected;

    private bool previousHUDState;
    private bool previousMovementState;
    private bool previousCombatState;

    private float previousTimeScale;

    private bool selectionConfirmed;

    void Awake()
    {
        IsSelecting = false;
        selectionConfirmed = false;

        // Hide the selection panel at the start
        if (powerUpPanel != null)
        {
            powerUpPanel.SetActive(false);
        }

        // Automatically find the player
        if (playerHealth == null)
        {
            GameObject player =
                GameObject.FindGameObjectWithTag("Player");

            if (player != null)
            {
                playerHealth =
                    player.GetComponent<PlayerHealth>();
            }
        }

        // Automatically find player components
        if (playerHealth != null)
        {
            if (playerMovement == null)
            {
                playerMovement =
                    playerHealth.GetComponent<PlayerMovement>();
            }

            if (playerCombat == null)
            {
                playerCombat =
                    playerHealth.GetComponent<PlayerCombat>();
            }
        }
    }

    void Update()
    {
        // Temporary input for testing
        if (enableTestKey &&
            Input.GetKeyDown(testKey) &&
            !IsSelecting)
        {
            ShowPowerUpSelection();
        }
    }

    public void ShowPowerUpSelection()
    {
        // Prevent multiple selection menus
        if (IsSelecting || Time.timeScale == 0f)
            return;

        // Prevent selection after death
        if (playerHealth == null || playerHealth.IsDead)
            return;

        // Verify required references
        if (powerUpPanel == null ||
            powerUpCards == null ||
            powerUpCards.Length != 3 ||
            availablePowerUps == null ||
            playerMovement == null ||
            playerCombat == null)
        {
            Debug.LogError(
                "PowerUpManager is missing references."
            );

            return;
        }

        foreach (PowerUpCard card in powerUpCards)
        {
            if (card == null ||
                card.nameText == null ||
                card.descriptionText == null ||
                card.selectButton == null)
            {
                Debug.LogError(
                    "A power-up card is missing references."
                );

                return;
            }
        }

        // Create a temporary pool of unique power-ups
        List<PowerUpData> remainingPowerUps =
            new List<PowerUpData>();

        foreach (PowerUpData powerUp in availablePowerUps)
        {
            if (powerUp != null &&
                !remainingPowerUps.Contains(powerUp))
            {
                remainingPowerUps.Add(powerUp);
            }
        }

        // Verify that enough power-ups exist
        if (remainingPowerUps.Count < 3)
        {
            Debug.LogError(
                "At least three unique power-ups are required."
            );

            return;
        }

        // Randomly assign three different power-ups
        for (int i = 0; i < powerUpCards.Length; i++)
        {
            int randomIndex = UnityEngine.Random.Range(
                0,
                remainingPowerUps.Count
            );

            PowerUpData selectedPowerUp =
                remainingPowerUps[randomIndex];

            powerUpCards[i].Setup(
                selectedPowerUp,
                SelectPowerUp
            );

            remainingPowerUps.RemoveAt(randomIndex);
        }

        IsSelecting = true;
        selectionConfirmed = false;

        // Pause the game
        PauseGameplay();

        // Display the selection menu
        powerUpPanel.SetActive(true);
    }

    void PauseGameplay()
    {
        // Remember the previous time scale
        previousTimeScale = Time.timeScale;

        // Remember player component states
        previousMovementState = playerMovement.enabled;
        previousCombatState = playerCombat.enabled;

        // Disable gameplay input
        playerMovement.enabled = false;
        playerCombat.enabled = false;

        // Hide the gameplay HUD
        if (gameplayHUD != null)
        {
            previousHUDState = gameplayHUD.enabled;
            gameplayHUD.enabled = false;
        }

        // Freeze gameplay
        Time.timeScale = 0f;

        Debug.Log("Gameplay Paused.");
    }

    void SelectPowerUp(PowerUpData powerUp)
    {
        if (!IsSelecting ||
            selectionConfirmed ||
            powerUp == null)
        {
            return;
        }

        // Prevent multiple selections
        selectionConfirmed = true;

        // Disable all card buttons
        foreach (PowerUpCard card in powerUpCards)
        {
            card.selectButton.interactable = false;
        }

        Debug.Log(
            "Selected Power-Up: " +
            powerUp.powerUpName
        );

        // Apply the selected power-up
        OnPowerUpSelected?.Invoke(powerUp);

        // Resume on the following frame
        StartCoroutine(ResumeNextFrame());
    }

    IEnumerator ResumeNextFrame()
    {
        // Wait one frame without using scaled time
        yield return null;

        // Prevent the selection click from
        // triggering a player attack
        ResumeGameplay();
    }

    void ResumeGameplay()
    {
        // Close the power-up menu
        if (powerUpPanel != null)
        {
            powerUpPanel.SetActive(false);
        }

        // Restore the gameplay HUD
        if (gameplayHUD != null)
        {
            gameplayHUD.enabled = previousHUDState;
        }

        // Restore movement and combat input
        if (playerHealth != null && !playerHealth.IsDead)
        {
            if (playerMovement != null)
            {
                playerMovement.enabled =
                    previousMovementState;
            }

            if (playerCombat != null)
            {
                playerCombat.enabled =
                    previousCombatState;
            }
        }

        // Restore the original time scale
        Time.timeScale = previousTimeScale;

        IsSelecting = false;
        selectionConfirmed = false;

        Debug.Log("Gameplay Resumed.");
    }

    void OnDisable()
    {
        // Prevent the game from remaining paused
        // if this manager is disabled or destroyed
        if (IsSelecting)
        {
            StopAllCoroutines();
            ResumeGameplay();
        }
    }
}