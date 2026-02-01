using UnityEngine;
using System.Collections.Generic;

public class WaveAnswerChecker : AnswerChecker
{
    [SerializeField] List<AnswerComparison> Comparitors;

    protected override List<AnswerComparison> DefineComparitorsAnswerBoxes()
    {
        if (Comparitors != null && Comparitors.Count > 0)
        {
            AnswerComparison answerComparison = Comparitors[0];
            List<AnswerComparison> answerComparitors = new List<AnswerComparison>();
            answerComparitors.Add(answerComparison);
            return answerComparitors;
        }
        return new List<AnswerComparison> { new SinglePitchComparison() };
    }

    protected override List<Vector3> DefineLocationsAnswerBoxes()
    {
        return new List<Vector3> { (spawnPoint != null) ? spawnPoint.position : this.transform.position };
    }
}
