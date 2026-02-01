using Unity.VisualScripting;
using UnityEngine;

public abstract class LevelSection : MonoBehaviour
{
    [SerializeField] protected bool IsDone = false;
    protected abstract void HandleSceneChange();
    protected virtual void Update()
    {
        if (IsDone) HandleSceneChange();
    }
}
