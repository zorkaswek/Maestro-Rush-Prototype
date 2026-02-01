using UnityEngine;
using System;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "DialogueDataSO", menuName = "Scriptable Objects/DialogueDataSO")]
public class DialogueDataSO : InteractionDataSO
{
    public List<DialogueLine> lines;
}

[Serializable]
public class DialogueLine
{
    public string speaker;
    [TextArea(10,20)] public string text;
}