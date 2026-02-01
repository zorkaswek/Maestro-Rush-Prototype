using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Questions/Single Pitch")]
public class SinglePitchQuestion : QuestionDefinition
{
    public override List<List<BulletInfo>> GenerateAnswer()
    {
        int pitch = Random.Range(1, 13);
        return new List<List<BulletInfo>>
        {
            new List<BulletInfo> { new BulletInfo(pitch, 1) }
        };
    }

    public override void ConfigureHint(HintObject hint, List<BulletInfo> answer)
    {
        if (hint is PitchHint pitchHint)
        {
            pitchHint.SetPitch(answer[0].pitch);
        }
    }
}
