using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public Stack<GameObject> UIStack = new Stack<GameObject>();

    public void PushGameState(GameObject newUI)
    {
        if (GetCurrentUI() == newUI) return;
        newUI.SetActive(true);
        UIStack.Push(newUI);
    }

    public void PopGameState()
    {
        GameObject currentUI = GetCurrentUI();
        if (currentUI != null)
        {
            currentUI.SetActive(false);
            UIStack.Pop();
        }
    }

    public GameObject GetCurrentUI()
    {
        return UIStack.Count > 0 ? UIStack.Peek() : null;
    }
}
