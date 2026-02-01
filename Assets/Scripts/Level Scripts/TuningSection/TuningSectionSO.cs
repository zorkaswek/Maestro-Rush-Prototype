using System;
using UnityEngine;

[CreateAssetMenu(fileName = "TuningSectionSO", menuName = "Scriptable Objects/TuningSectionSO")]
public class TuningSectionSO : ScriptableObject
{
    [Header("Content")]
    public TooltipDataSO tooltipSO;
    public PuzzleDataSO puzzleSO;

    [Header("Game State")]
    public int bossIndexUnlocked; // Index of the most recently unlocked boss
    public bool puzzleCompletedCorrectly;
}
