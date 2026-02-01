using UnityEngine;
using System.Collections.Generic;

public class TuningSection : MonoBehaviour
{
    [SerializeField] private List<BossTeleportInteractable> allTeleporters;
    [SerializeField] private SequenceInteractable tuningForkInteraction;
    private TuningSectionSO data;
    private List<InteractionDataSO> interactions = new List<InteractionDataSO>();

    void Start()
    {
        // Get the data
        data = SceneController.Instance.GetCurrentTuningSectionSO();

        if (data == null) Debug.LogError("No TuningSectionSO object assigned");

        // Setup the teleporters
        for (int i = 0; i < allTeleporters.Count; i++)
        {
            bool isUnlocked = CheckIfBossIsUnlocked(i); 
            allTeleporters[i].Setup(i, isUnlocked);

            // Sub to teleporters here
            allTeleporters[i].teleportToBoss += HandleSceneChange;
        }

        // Adds tooltip interaction.
        interactions.Add(data.tooltipSO);

        // If no puzzleSO, set puzzle completed for the data and teleporters.
        if (data.puzzleSO == null)
        {
            foreach (var teleporter in allTeleporters) teleporter.PuzzleCompleted();
            data.puzzleCompletedCorrectly = true;
        }
        else // Add puzzle interaction.
        {
            // Subscribe to the PuzzleManager to determine when a puzzle is finished, and add interaction.
            PuzzleManager.Instance.PuzzleCompletedCorrectly += HandlePuzzleCompleted;
            interactions.Add(data.puzzleSO);
        }

        tuningForkInteraction.SetInteractions(interactions);
    }

    void HandlePuzzleCompleted(bool IsPuzzleCompletedCorrectly)
    {
        // The puzzle is correctly completed, open the teleporters
        if (IsPuzzleCompletedCorrectly)
        {
            foreach (var teleporter in allTeleporters) teleporter.PuzzleCompleted();
        } 

        // Update the property of the ScriptableObject
        data.puzzleCompletedCorrectly = IsPuzzleCompletedCorrectly;
    }

    bool CheckIfBossIsUnlocked(int bossIndex)
    {
        return bossIndex <= data.bossIndexUnlocked;
    }

    private void HandleSceneChange(int index)
    {
        UnsubscribeAll();
        
        //SceneController.Instance.LoadBoss(index);
        SceneController.LoadBoss(index);
    }

    private void UnsubscribeAll()
    {
        foreach (var teleporter in allTeleporters) 
        {
            if (teleporter != null) teleporter.teleportToBoss -= HandleSceneChange;
        }
    }
    
    private void OnDestroy()
    {
        UnsubscribeAll();
    }
}
