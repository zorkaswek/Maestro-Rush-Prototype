using UnityEngine;

public class GameOverScreen : MonoBehaviour
{
    public Boss1 boss;
    public void ActivateGameOverScreen()
    {
        print("ActivateGameOverScreen");
        gameObject.SetActive(true);
        //Time.timeScale = 0f;
    }

    public void BackToTuningTimeButton()
    {
        print("Loading Tuning Time Scene...");
        boss.StopBossMusic();
        SceneController.SwitchToTuningScene();
    }

    public void ExitGameButton()
    {
        print("Back to main menu...");
        boss.StopBossMusic();
        SceneController.BackToMainMenu();
    }
}
