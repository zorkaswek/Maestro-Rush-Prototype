using UnityEngine;
using System.Collections.Generic;

public abstract class QuestionDefinition : ScriptableObject
{
    /// <summary>
    /// Define the real answer as a double list. Each list represents an answer for an answer box. Answers are lists of bullet information. For example
    /// a chord is pitch 1, 5, 8 for one answerbox.
    /// </summary>
    /// <returns></returns>
    public abstract List<List<BulletInfo>> GenerateAnswer();

    /// Configures a hint prefab for a specific answer box
    public abstract void ConfigureHint(HintObject hint, List<BulletInfo> answer);
}
