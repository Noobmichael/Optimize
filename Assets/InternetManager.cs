using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class InternetManager : MonoBehaviour
{
        public GameObject JunkCleanerWebSite;
        public GameObject freeramSite;
        public GameObject articleSite;
        public GameObject biosSite;
        public Button biosBtn;

        public void ToggleJunkCleanerWebsite()
        {
            JunkCleanerWebSite.SetActive(!JunkCleanerWebSite.activeSelf);
        }   

        public void ToggleFreeRamSite()
        {
            freeramSite.SetActive(!freeramSite.activeSelf);
        }   

        public void ToggleArticleSite()
        {
            articleSite.SetActive(!articleSite.activeSelf);
        } 

        public void ToggleBiosSite()
        {
            biosSite.SetActive(!biosSite.activeSelf);
        }  

    public void EnableBIOS()
    {
        biosBtn.gameObject.SetActive(true);
        biosBtn.interactable = true;
    }
}
