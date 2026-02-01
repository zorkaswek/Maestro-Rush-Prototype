using UnityEngine;
using System.Collections.Generic;
using System;

public class ChordCrowdAnswerChecker : AnswerChecker
{
    protected override void Awake()
    {
        base.Awake();
        initialBoxes = 1;
        boxesToSpawn = 2;
    }

    //protected override List<List<BulletInfo>> DefineAnswer()
    //{
    //    return new List<List<BulletInfo>> {
    //        new List<BulletInfo> { new BulletInfo(1, 1) },
    //        new List<BulletInfo> { new BulletInfo(5, 1) },
    //        new List<BulletInfo> { new BulletInfo(8, 1) } };
    //}

    protected override List<Vector3> DefineLocationsAnswerBoxes()
    {
        return new List<Vector3> { new Vector3(10, 2, 10), new Vector3(0, 2, 10), new Vector3(10, 2, 0) };
    }
    protected override List<AnswerComparison> DefineComparitorsAnswerBoxes()
    {
        SinglePitchComparison comparitor = new SinglePitchComparison();
        return new List<AnswerComparison> { comparitor, comparitor, comparitor };
    }
}
