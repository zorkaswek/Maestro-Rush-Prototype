using UnityEngine;

/// <summary>
/// Base interactionData class
/// </summary>
public abstract class InteractionDataSO : ScriptableObject 
{
    [TextArea] public string prompt = "Press 'E' to Interact";
}