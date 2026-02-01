using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SingleDurationComparison", menuName = "Comparitors/SingleDurationComparison")]
public class SingleDurationComparison : AnswerComparison
{
    public override bool IsAnswerCorrect(IReadOnlyList<BulletInfo> currentData, IReadOnlyList<BulletInfo> correctAnswer)
    {
        return currentData[0].noteDuration == correctAnswer[0].noteDuration;
    }

    public override bool IsValidInput(IReadOnlyList<BulletInfo> currentData, BulletInfo newInput, IReadOnlyList<BulletInfo> correctAnswer)
    {
        return newInput.noteDuration == correctAnswer[0].noteDuration;
    }

    public override bool ShouldAddInputToData(IReadOnlyList<BulletInfo> currentData, BulletInfo newInput, IReadOnlyList<BulletInfo> correctAnswer)
    {
        return true;
    }
}
