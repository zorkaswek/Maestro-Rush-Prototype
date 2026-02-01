using UnityEngine;
using System;
using System.Collections.Generic;

public class SequenceInteractable : Interactable
{
    [Header("Sequence Data")]
    [SerializeField] private List<InteractionDataSO> steps = new List<InteractionDataSO>();
    [SerializeField] private bool loopSequence = false;

    // Internal
    private int currentIndex = 0;
    public override string GetPrompt()
    {
        if (steps.Count == 0) return "Empty";
        // Return the prompt specific to the current step
        return steps[currentIndex].prompt;
    }

    // TuningSection can set the interaction during initialization
    public void SetInteractions(List<InteractionDataSO> newSteps)
    {
        steps.Clear();
        steps = newSteps;
        currentIndex = 0;
    }

    // Overload for single item
    public void SetInteractions(InteractionDataSO singleStep)
    {
        SetInteractions(new List<InteractionDataSO> { singleStep });
    }

    public override void Interact(Action Callback)
    {
        if (steps.Count == 0)
        {
            Callback?.Invoke();
            return;
        }
        
        InteractionDataSO currentData = steps[currentIndex];

        // Switch depending on the type of interaction
        switch (currentData)
        {
            case TooltipDataSO tooltipData:
                HandleTooptip(tooltipData, Callback);
                break;

            case DialogueDataSO dialogueData:
                HandleDialogue(dialogueData, Callback);
                break;

            case PuzzleDataSO puzzleDataSO:
                HandlePuzzle(puzzleDataSO, Callback);
                break;
            
            default:
                Debug.LogError($"No logic defined for data type: {currentData.GetType()}");
                Callback?.Invoke();
                break;
        }
    }

    private void HandleTooptip(TooltipDataSO tooltipData, Action Callback)
    {
        // 1: Call the manager to display the data
        TooltipManager.Instance.ShowTooltip(tooltipData);

        // 2: Setup a callback function (gets executed on completion) 
        void OnTooltipFinished()
        {
            TooltipManager.Instance.tooltipFinished -= OnTooltipFinished;
            AdvanceIndex();
            Callback?.Invoke();
        };

        // 3: Wait until we have to call back
        TooltipManager.Instance.tooltipFinished += OnTooltipFinished;
    }

    private void HandleDialogue(DialogueDataSO dialogueData, Action Callback)
    {
        DialogueManager.Instance.ShowDialogue(dialogueData);

        void OnDialogueFinished()
        {
            DialogueManager.Instance.dialogueFinished -= OnDialogueFinished;
            AdvanceIndex();
            Callback?.Invoke();
        };

        DialogueManager.Instance.dialogueFinished += OnDialogueFinished;
    }

    private void HandlePuzzle(PuzzleDataSO puzzleDataSO, Action Callback)
    {
        PuzzleManager.Instance.ShowPuzzle(puzzleDataSO);

        void OnPuzzleFinished(bool _)
        {
            PuzzleManager.Instance.PuzzleCompletedCorrectly -= OnPuzzleFinished;
            AdvanceIndex();
            Callback?.Invoke();
        };

        PuzzleManager.Instance.PuzzleCompletedCorrectly += OnPuzzleFinished;
    }


    private void AdvanceIndex()
    {
        currentIndex++;

        if (currentIndex >= steps.Count)
        {
            if (loopSequence) currentIndex = 0;  // Loop
            else currentIndex = steps.Count - 1; // Do not loop
        }
    }
}