using System;
using System.Collections.Generic;
using UnityEngine;

public class PuzzleManager : MonoBehaviour
{
    public static PuzzleManager Instance { get; private set; }
    [SerializeField] private TextPuzzleUI TextPuzzleUI;
    [SerializeField] private InputManager inputManager;

    private float answerDisplayTime = 1.5f;
    public float AnswerDisplaytime => answerDisplayTime;
    
    public Action<bool> PuzzleCompletedCorrectly;
    void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }
    }

    void OnEnable()
    {
        TextPuzzleUI.PuzzleCompletedCorrectly += HideTextPuzzle;
    }

    void OnDisable()
    {
        TextPuzzleUI.PuzzleCompletedCorrectly -= HideTextPuzzle;
    }

    private void HideTextPuzzle(bool correct)
    {   
        HidePuzzle(TextPuzzleUI, correct);
    } 

    public void ShowPuzzle(PuzzleDataSO data)
    {

        inputManager.SwitchToUI();

        if (data is TextPuzzleDataSO)
        {
            TextPuzzleUI.gameObject.SetActive(true);
            TextPuzzleUI.SetPuzzleData(data);
        }
        else if (data is AudioPuzzleDataSO)
        {
            throw new NotImplementedException();
        }
        else
        {
            Debug.LogError("Invalid puzzleSO type");
        }
    }

    public void HidePuzzle(PuzzleUI puzzleUI, bool correct)
    {
        inputManager.SwitchToGameplay();
        puzzleUI.gameObject.SetActive(false);
        PuzzleCompletedCorrectly?.Invoke(correct);
    }
}
