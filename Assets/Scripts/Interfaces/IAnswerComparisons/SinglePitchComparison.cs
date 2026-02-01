using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SinglePitchComparison", menuName = "Scriptable Objects/SinglePitchComparison")]
public class SinglePitchComparison : AnswerComparison
{
    public override bool IsAnswerCorrect(IReadOnlyList<BulletInfo> currentData, IReadOnlyList<BulletInfo> correctAnswer)
    {
        return currentData[0].pitch == correctAnswer[0].pitch;
    }

    public override bool IsValidInput(IReadOnlyList<BulletInfo> currentData, BulletInfo newInput, IReadOnlyList<BulletInfo> correctAnswer)
    {
        return newInput.pitch == correctAnswer[0].pitch;
    }

    public override bool ShouldAddInputToData(IReadOnlyList<BulletInfo> currentData, BulletInfo newInput, IReadOnlyList<BulletInfo> correctAnswer)
    {
        return true;
    }
}
