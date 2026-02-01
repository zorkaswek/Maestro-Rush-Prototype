using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TextPuzzleUI : PuzzleUI
{
    [Header("Content")]
    [SerializeField] private TextMeshProUGUI questionText;
    [SerializeField] private Image image;

    public override void SetPuzzleData(PuzzleDataSO data)
    {
        base.SetPuzzleData(data);

        if (data is TextPuzzleDataSO textData)
        {
            correctAnswer = textData.CorrectAnswerIndex;
            questionText.text = textData.question;
            image.sprite = textData.sprite;
        }
        else Debug.LogError("TextPuzzleUI did not get TextPuzzleSO");
    }
}
