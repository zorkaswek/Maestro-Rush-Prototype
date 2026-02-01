using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;

[CreateAssetMenu(fileName = "ChordComparison", menuName = "Comparitors/ChordComparison")]
public class ChordComparison : AnswerComparison
{
    public override bool IsAnswerCorrect(IReadOnlyList<BulletInfo> currentData, IReadOnlyList<BulletInfo> correctAnswer)
    {
        for (int i = 0; i < currentData.Count; i++)
        {
            if (currentData[0].pitch != correctAnswer[0].pitch)
            {
                return false;
            }
        }
 
        return true;
    }

    public override bool IsValidInput(IReadOnlyList<BulletInfo> currentData, BulletInfo newInput, IReadOnlyList<BulletInfo> correctAnswer)
    {
        return newInput.pitch == correctAnswer[currentData.Count].pitch 
            || (currentData.Count > 0 && newInput.pitch == currentData[^1].pitch); // repetition of previous note is not incorrect.
    }

    public override bool ShouldAddInputToData(IReadOnlyList<BulletInfo> currentData, BulletInfo newInput, IReadOnlyList<BulletInfo> correctAnswer)
    {
        return newInput.pitch == correctAnswer[currentData.Count].pitch;
    }
}

