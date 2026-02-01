using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System.Collections;

public class PlatformAnswerChecker : AnswerChecker
{
    protected override void Awake()
    {
        base.Awake();
        initialBoxes = 1;
        boxesToSpawn = 2;
    }

    protected override void HandleCompleteAnswer()
    {
        RaiseAnswerCorrect();
        StartCoroutine(RemovePlatformsRoutine());
    }

    private IEnumerator RemovePlatformsRoutine()
    {
        yield return new WaitForSeconds(10);
        CancelAttack();
    }

    //protected override List<List<BulletInfo>> DefineAnswer()
    //{
    //    List<BulletInfo> boxAnswer1 = new List<BulletInfo> { (new BulletInfo(1, 1)), (new BulletInfo(5, 1)), (new BulletInfo(8, 1)) };
    //    List<BulletInfo> boxAnswer2 = new List<BulletInfo> { (new BulletInfo(4, 1)), (new BulletInfo(8, 1)), (new BulletInfo(1, 1)) };
    //    List<BulletInfo> boxAnswer3 = new List<BulletInfo> { (new BulletInfo(7, 1)), (new BulletInfo(11, 1)), (new BulletInfo(1, 1)) };
    //    return new List<List<BulletInfo>> { boxAnswer1, boxAnswer2, boxAnswer3 };
    //}

    protected override List<Vector3> DefineLocationsAnswerBoxes()
    {
        return new List<Vector3> { new Vector3(0, 1, 0), new Vector3(0, 2, 2), new Vector3(0, 3, 4) };
    }

    protected override List<AnswerComparison> DefineComparitorsAnswerBoxes()
    {
        ChordComparison chordComparison = new ChordComparison();
        return new List<AnswerComparison> { chordComparison, chordComparison, chordComparison };
    }
}
