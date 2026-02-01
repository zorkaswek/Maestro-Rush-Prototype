using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Questions/MultiplePitch")]
public class MultiplePitchQuestion : QuestionDefinition
{
    public override List<List<BulletInfo>> GenerateAnswer()
    {
        int pitch = Random.Range(1, 13);
        int secondPitch = Mathf.Max(1, (pitch + 5) % 13);
        int thirdPitch = Mathf.Max(1, (secondPitch + 4) % 13);

        return new List<List<BulletInfo>>
        {
            new List<BulletInfo> { new BulletInfo(pitch, 1) },
            new List<BulletInfo> { new BulletInfo(secondPitch, 1) },
            new List<BulletInfo> { new BulletInfo(thirdPitch, 1) }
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

