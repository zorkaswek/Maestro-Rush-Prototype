using UnityEngine;
using System;

public class DialogueInteractable : Interactable
{
    [SerializeField] private DialogueDataSO data;

    public void SetDialogueData(DialogueDataSO newData)
    {
        data = newData;
    }

    public override string GetPrompt() => data.prompt;

    public override void Interact(Action Callback)
    {
        if (DialogueManager.Instance == null)
        {
            Debug.LogError("DialogueManager missing!");
            return;
        }

        void OnDialogueFinished()
        {
            DialogueManager.Instance.dialogueFinished -= OnDialogueFinished;
            Callback?.Invoke();
        };

        DialogueManager.Instance.dialogueFinished += OnDialogueFinished;
        
        DialogueManager.Instance.ShowDialogue(data);
    }
}
