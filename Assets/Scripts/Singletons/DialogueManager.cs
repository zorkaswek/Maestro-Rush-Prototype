using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance { get; private set; }
    [SerializeField] private DialogueUI dialogueUI;
    [SerializeField] private NoteBarUI noteBarUI;
    [SerializeField] private InputManager inputManager;

    // Getters
    public DialogueBuilder dialogueArchitect { get; private set; } // Architect for the dialogue
    public DialogueBuilder nameArchitect { get; private set; } // Architect for the name
    public bool isRunning { get; private set; } // Determine if a coroutine is running already

    // Actions
    public Action dialogueFinished;

    // Internal
    private bool keyPressed;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }

        dialogueUI.gameObject.SetActive(false);

        dialogueArchitect = new DialogueBuilder(dialogueUI.dialogueText);
        dialogueArchitect.buildMethod = DialogueBuilder.BuildMethod.typeWriter;

        nameArchitect = new DialogueBuilder(dialogueUI.nameText);
        nameArchitect.buildMethod = DialogueBuilder.BuildMethod.instant;
    }
    public void OnContinueDialogue(InputAction.CallbackContext context)
    {
        if (context.started) keyPressed = true;
    }
    public void ShowDialogue(DialogueDataSO dialogueData)
    {
        if (isRunning) return;
        StartCoroutine(RunDialogueSequence(dialogueData.lines));
    }
    private IEnumerator RunDialogueSequence(List<DialogueLine> lines)
    {
        isRunning = true;
        
        noteBarUI.gameObject.SetActive(false);
        dialogueUI.gameObject.SetActive(true);
        inputManager.SwitchToUI();

        // Loop through every dialogue line
        foreach (var line in lines) 
        {
            // Wait until the previous coroutine is done
            yield return StartCoroutine(ShowDialogueLine(line.speaker, line.text));
        }
        
        dialogueFinished?.Invoke();

        inputManager.SwitchToGameplay();
        dialogueUI.gameObject.SetActive(false);
        noteBarUI.gameObject.SetActive(true);

        isRunning = false;
    }
    private IEnumerator ShowDialogueLine(string speaker, string dialogue)
    {
        keyPressed = false;

        nameArchitect.Build(speaker);
        dialogueArchitect.Build(dialogue);

        // 1 keyPress = hurryUp, 2 keyPresses = ForceComplete
        while (dialogueArchitect.isBuilding)
        {
            if (keyPressed)
            {
                keyPressed = false;
                
                if (!dialogueArchitect.hurryUp)
                {
                    dialogueArchitect.hurryUp = true;
                }
                else
                {
                    dialogueArchitect.ForceComplete();
                }
            }
            yield return null;
        }

        // Wait for closing output
        yield return new WaitUntil(() => keyPressed);

        keyPressed = false;
    }
}
