using UnityEngine;
using System;
public class BossTeleportInteractable : Interactable
{
    private bool isUnlocked; // If the player can teleport to the boss or not
    private bool puzzleCompleted = false;
    private int bossIndex; // Which boss to teleport the player to

    public Action<int> teleportToBoss;

    public void Setup(int index, bool unlocked)
    {
        bossIndex = index;
        isUnlocked = unlocked;
    }

    public void PuzzleCompleted() => puzzleCompleted = true;

    public override string GetPrompt()
    {
        if (isUnlocked && puzzleCompleted) return $"Press 'E' to go to boss {bossIndex}";
        else if (!isUnlocked) return "Boss not unlocked yet";
        else return "Puzzle not completed";
    }

    public override void Interact(Action onInteractionComplete)
    {
        if (isUnlocked && puzzleCompleted) teleportToBoss?.Invoke(bossIndex);
    }
}
