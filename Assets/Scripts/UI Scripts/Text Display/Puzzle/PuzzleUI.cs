using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System;

/// <summary>
/// Display the puzzle
/// </summary>
public abstract class PuzzleUI : MonoBehaviour
{
    [Header("Question Container")]
    [SerializeField] protected GameObject questionContainer;

    [Header("Layout Containers")]
    [SerializeField] private GameObject container2Answers;
    [SerializeField] private GameObject container4Answers;

    [Header("2-Answer Setup")]
    [SerializeField] private Button[] buttons2;
    [SerializeField] protected TextMeshProUGUI[] texts2;

    [Header("4-Answer Setup")]
    [SerializeField] private Button[] buttons4;
    [SerializeField] protected TextMeshProUGUI[] texts4;

    [Header("Result Container")]
    [SerializeField] protected GameObject resultContainer;
    [SerializeField] private TextMeshProUGUI resultText;

    // Actions
    public Action<bool> PuzzleCompletedCorrectly;

    // Internal
    protected int correctAnswer;

    void Awake()
    {   
        for (int i = 0; i < buttons2.Length; i++)
        {
            int index = i;
            buttons2[i].onClick.AddListener(() => CheckAnswer(index));
        }

        for (int i = 0; i < buttons4.Length; i++)
        {
            int index = i;
            buttons4[i].onClick.AddListener(() => CheckAnswer(index));
        }

        questionContainer.SetActive(true);
        resultContainer.SetActive(false);
    }

    public virtual void SetPuzzleData(PuzzleDataSO data)
    {
        int answerCount = data.answerTexts.Count;

        // Insert the data in the text containers
        if (answerCount == 2)
        {
            SetupLayout(container2Answers, container4Answers, buttons2, texts2, data);
        }
        else if (answerCount == 4)
        {
            SetupLayout(container4Answers, container2Answers, buttons4, texts4, data);
        }
        else
        {
            Debug.LogError($"Unsupported answer count: {answerCount}");
        }
        
        correctAnswer = data.CorrectAnswerIndex;
    }

    private void SetupLayout(GameObject activeContainer, GameObject inactiveContainer, Button[] buttons, TextMeshProUGUI[] texts, PuzzleDataSO data)
    {
        // Toggle Containers
        activeContainer.SetActive(true);
        inactiveContainer.SetActive(false);

        // Fill Text
        for (int i = 0; i < buttons.Length; i++)
        {
            texts[i].text = data.answerTexts[i];
            buttons[i].interactable = true;
        }
    }

    void CheckAnswer(int chosenAnswer)
    {
        ToggleButtons(false);
        StartCoroutine(ShowResultRoutine(chosenAnswer));
    }

    private void ToggleButtons(bool state)
    {
        foreach(var btn in buttons2) btn.interactable = state;
        foreach(var btn in buttons4) btn.interactable = state;
    }

    IEnumerator ShowResultRoutine(int chosenAnswer)
    {   
        bool result = chosenAnswer == correctAnswer;
        resultText.text = result ? "CORRECT" : "INCORRECT";

        // switch tabs
        questionContainer.SetActive(false);
        resultContainer.SetActive(true);

        yield return new WaitForSeconds(PuzzleManager.Instance.AnswerDisplaytime);

        // switch tabs back
        questionContainer.SetActive(true);
        resultContainer.SetActive(false);

        PuzzleCompletedCorrectly?.Invoke(result);
    }

    void OnDestroy()
    {
        for (int i = 0; i < buttons2.Length; i++)
        {
            buttons2[i].onClick.RemoveAllListeners();
        }

        for (int i = 0; i < buttons4.Length; i++)
        {
            buttons4[i].onClick.RemoveAllListeners();
        }
    }
}
