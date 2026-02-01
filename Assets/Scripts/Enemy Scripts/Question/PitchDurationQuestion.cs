using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Questions/Pitch + Duration")]

public class PitchDurationQuestion : QuestionDefinition
{
    public override List<List<BulletInfo>> GenerateAnswer()
    {
        int pitch = Random.Range(1, 13);
        List<int> durations = new List<int> { 16, 8, 4, 2, 1 };
        int duration = durations[Random.Range(0, durations.Count)];
        return new List<List<BulletInfo>>
        {
            new List<BulletInfo> { new BulletInfo(pitch, duration) }
        };
    }

    public override void ConfigureHint(HintObject hint, List<BulletInfo> answer)
    {
        if (hint is PitchDurationHint durationHint)
        {
            durationHint.SetInterval(answer[0].pitch, answer[0].noteDuration);
        }
    }
}
