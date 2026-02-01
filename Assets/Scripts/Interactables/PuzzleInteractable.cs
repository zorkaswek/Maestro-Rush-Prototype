using UnityEngine;
using System;


public class PuzzleInteractable : Interactable
{
    [SerializeField] private PuzzleDataSO data;

    public void SetPuzzleData(PuzzleDataSO newData)
    {
        data = newData;
    }

    public override string GetPrompt() => data.prompt;

    public override void Interact(Action Callback)
    {
        if (PuzzleManager.Instance == null)
        {
            Debug.LogError("PuzzleManager missing!");
            return;
        }

        void OnPuzzleFinished(bool _)
        {
            PuzzleManager.Instance.PuzzleCompletedCorrectly -= OnPuzzleFinished;
            Callback?.Invoke();
        };

        PuzzleManager.Instance.PuzzleCompletedCorrectly += OnPuzzleFinished;

        PuzzleManager.Instance.ShowPuzzle(data);
    }
}
