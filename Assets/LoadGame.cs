using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoadGame : MonoBehaviour
{

    public PerformanfceManager performanfceManager;

    public void StartTheGame()
    {
        if (performanfceManager.TotalScore > 30)
        UnityEngine.SceneManagement.SceneManager.LoadScene("GameScene");
    }
}
