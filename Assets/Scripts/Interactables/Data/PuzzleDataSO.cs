using UnityEngine;
using System.Collections.Generic;
public abstract class PuzzleDataSO : InteractionDataSO
{
    public int CorrectAnswerIndex;
    [TextArea(3,10)] public string question;
    public List<string> answerTexts;
}