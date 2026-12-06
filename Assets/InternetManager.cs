using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InternetManager : MonoBehaviour
{
        public GameObject JunkCleanerWebSite;
        public GameObject freeramSite;
        public GameObject articleSite;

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
}
