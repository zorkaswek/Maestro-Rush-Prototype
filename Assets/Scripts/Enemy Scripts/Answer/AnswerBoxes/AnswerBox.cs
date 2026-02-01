
using System;
using System.Collections.Generic;
using UnityEngine;

public struct BulletInfo
{
    public int pitch;
    public int noteDuration;
    public bool isADSing;
    public BulletInfo(int pitch, int noteDuration, bool isADSing = false)
    {
        this.pitch = pitch;
        this.noteDuration = noteDuration;
        this.isADSing = isADSing;
    }
}

public class AnswerBox : MonoBehaviour, IBulletHittable
{
    public int ID;
    public List<BulletInfo> data = new();
    public List<BulletInfo> CorrectAnswer;
    private AnswerComparison ComparisonStrategy;

    public event Action<AnswerBox> OnWrongInput;
    public event Action<AnswerBox> OnCorrectAnswer;

    public void Initialise(List<BulletInfo> CorrectAnswer, AnswerComparison ComparisonStrategy, int ID)
    {
        this.CorrectAnswer = CorrectAnswer;
        this.ComparisonStrategy = ComparisonStrategy;
        this.ID = ID;
    }

    public void HandleHit(float damage, Vector3 hitDirection, Vector3 impactLocation, BulletInfo bulletInfo)
    {
        Boss1 boss = FindAnyObjectByType<Boss1>();

        if (!ComparisonStrategy.IsValidInput(data, bulletInfo, CorrectAnswer))
        {
            print("invalid input");
            OnWrongInput?.Invoke(this);
            return;
        }

        if (ComparisonStrategy.ShouldAddInputToData(data, bulletInfo, CorrectAnswer))
        {
            data.Add(bulletInfo);
            print("Added input");
            if (data.Count == CorrectAnswer.Count && ComparisonStrategy.IsAnswerCorrect(data, CorrectAnswer))
            {
                print("correct!");
                OnCorrectAnswer?.Invoke(this);

                //print("Number of correct answers after increment: " + tmpNumCorrectAnswers);

                // if (boss != null && tmpNumCorrectAnswers == 2)
                // {
                //     print("Triggering defeat animation on boss");
                //     boss.TriggerDefeatAnimation();
                // }
                if(boss != null)
                {
                    print("Triggering interrupt animation on boss");
                    boss.TriggerInterruptAnimation();

                    boss.UpdateBossMusicState();

                    // if (tmpNumCorrectAnswers == 3)
                    // {
                    //     print("Triggering defeat animation on boss");
                    //     boss.TriggerDefeatAnimation();

                    //     boss.UpdateBossMusicState();
                    // }
                }

                return;
            }
        }
    }
}
