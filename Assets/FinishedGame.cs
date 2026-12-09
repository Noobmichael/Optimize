using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FinishedGame : MonoBehaviour
{
    public GameObject finishUI;

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Car" && PerformanfceManager.TotalScoreBetween > 30)
        {
            finishUI.SetActive(true);
        }
    }
}
