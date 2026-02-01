using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Questions/Single Duration")]
public class SingleDurationQuestion : QuestionDefinition
{
    public override List<List<BulletInfo>> GenerateAnswer()
    {
        List<int> durations = new List<int> { 16, 8, 4, 2, 1 };
        int duration = durations[Random.Range(0, durations.Count)];
        return new List<List<BulletInfo>>
        {
            new List<BulletInfo> { new BulletInfo(1, duration) }
        };
    }

    public override void ConfigureHint(HintObject hint, List<BulletInfo> answer)
    {
        if (hint is DurationHint durationHint)
        {
            durationHint.SetDuration(answer[0].noteDuration);
        }
    }
}

