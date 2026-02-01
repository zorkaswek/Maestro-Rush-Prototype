using UnityEngine;
using System;

public abstract class Interactable : MonoBehaviour
{
    public abstract void Interact(Action Callback);

    public virtual string GetPrompt() => "Interact";
}