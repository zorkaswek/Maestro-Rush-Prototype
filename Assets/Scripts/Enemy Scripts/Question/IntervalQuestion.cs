using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Questions/Interval")]
public class IntervalQuestion : QuestionDefinition
{
    [SerializeField] private List<string> intervals;
    private string interval;
    private int root;

    public override List<List<BulletInfo>> GenerateAnswer()
    {
        root = Random.Range(1, 13);
        int intervalIndex = Random.Range(1, intervals.Count);
        int correctNote = Mathf.Max(1, (root + intervalIndex) % 13);
        interval = intervals[intervalIndex - 1];

        return new List<List<BulletInfo>>
        {
            new List<BulletInfo>
            {
                new BulletInfo(correctNote, 1)
            }
        };
    }

    public override void ConfigureHint(HintObject hint, List<BulletInfo> answer)
    {
        if (hint is IntervalHint intervalHint)
        {
            intervalHint.SetInterval(root, interval);
        }
    }
}
