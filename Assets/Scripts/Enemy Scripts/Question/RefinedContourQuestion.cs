using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Questions/Contour")]
public class RefinedContourQuestion : QuestionDefinition
{
    private int displayPitch;
    private int selectedStepInterval;
    private readonly int[] possibleAnswers = { 3, 8, 9, 10 };
    private readonly int[] stepIntervals = { -2, -1, 1, 2 };
    public override List<List<BulletInfo>> GenerateAnswer()
    {
        displayPitch = possibleAnswers[Random.Range(0, possibleAnswers.Length)];
   
        selectedStepInterval = stepIntervals[Random.Range(0, stepIntervals.Length)];

        int targetPitch = displayPitch + selectedStepInterval;

        return new List<List<BulletInfo>>
        {
            new List<BulletInfo> { new BulletInfo(targetPitch, 1) }
        };
    }

    public override void ConfigureHint(HintObject hint, List<BulletInfo> answer)
    {
        if (hint is RefinedContourHint contourHint)
        {
            string intervalText = "";

            switch (selectedStepInterval)
            {
                case 1: 
                    intervalText = "u"; 
                    break;
                case 2: 
                    intervalText = "U"; 
                    break;
                case -1: 
                    intervalText = "d"; 
                    break;
                case -2: 
                    intervalText = "D"; 
                    break;
                default: 
                    Debug.Log("[ContourQuestion]: Invalid contour range generated");
                    break;
            }

            contourHint.SetRefinedContour(intervalText, displayPitch);
        }
    }
}