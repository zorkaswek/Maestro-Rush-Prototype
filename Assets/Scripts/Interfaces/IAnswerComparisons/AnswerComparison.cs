using System.Collections.Generic;
using UnityEngine;

public abstract class AnswerComparison : ScriptableObject
{
    /// <summary>
    /// Called when a new bullet is added.
    /// Return false if the input is invalid / wrong.
    /// </summary>
    public abstract bool IsValidInput(
        IReadOnlyList<BulletInfo> currentData,
        BulletInfo newInput,
        IReadOnlyList<BulletInfo> correctAnswer
    );

    public abstract bool ShouldAddInputToData(
        IReadOnlyList<BulletInfo> currentData,
        BulletInfo newInput,
        IReadOnlyList<BulletInfo> correctAnswer
    );

    /// <summary>
    /// Return true when the answer is fully correct.
    /// </summary>
    public abstract bool IsAnswerCorrect(
        IReadOnlyList<BulletInfo> currentData,
        IReadOnlyList<BulletInfo> correctAnswer
    );
}
