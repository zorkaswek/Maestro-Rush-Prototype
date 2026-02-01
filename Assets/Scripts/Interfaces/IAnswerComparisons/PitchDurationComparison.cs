using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

[CreateAssetMenu(fileName = "PitchDurationComparison", menuName = "Comparitors/PitchDurationComparison")]
public class PitchDurationComparison : AnswerComparison
{
    public override bool IsAnswerCorrect(IReadOnlyList<BulletInfo> currentData, IReadOnlyList<BulletInfo> correctAnswer)
    {
        for (int i = 0; i < currentData.Count; i++)
        {
            if ((currentData[0].pitch != correctAnswer[0].pitch) || (currentData[0].noteDuration != correctAnswer[0].noteDuration))
            {
                return false;
            }
        }

        return true;
    }

    public override bool IsValidInput(IReadOnlyList<BulletInfo> currentData, BulletInfo newInput, IReadOnlyList<BulletInfo> correctAnswer)
    {
        return newInput.pitch == correctAnswer[0].pitch && newInput.noteDuration == correctAnswer[0].noteDuration;
    }

    public override bool ShouldAddInputToData(IReadOnlyList<BulletInfo> currentData, BulletInfo newInput, IReadOnlyList<BulletInfo> correctAnswer)
    {
        return newInput.pitch == correctAnswer[0].pitch && newInput.noteDuration == correctAnswer[0].noteDuration;
    }
}
