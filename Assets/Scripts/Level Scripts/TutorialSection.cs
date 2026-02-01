using UnityEngine;

public class TutorialSection : LevelSection
{
    [SerializeField] private TutorialManager tutorialManager;
    protected override void HandleSceneChange()
    {
        SceneController.SwitchToTuningScene();
    }

    protected override void Update()
    {
        if (tutorialManager != null && tutorialManager.IsTutorialFinished)
        {
            print("Tutorial finished, changing scene");
            IsDone = true;
        }

        base.Update();
    }
}
