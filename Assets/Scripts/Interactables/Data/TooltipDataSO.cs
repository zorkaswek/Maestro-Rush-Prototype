using UnityEngine;
using System;
using System.Collections.Generic;


[CreateAssetMenu(fileName = "TooltipDataSO", menuName = "Scriptable Objects/TooltipDataSO")]
public class TooltipDataSO : InteractionDataSO
{
    public List<TooltipPage> pages;
}

[Serializable]
public class TooltipPage
{
    public string title;
    [TextArea(3,20)] public string text;
    public Sprite sprite;
}