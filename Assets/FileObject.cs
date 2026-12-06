
using UnityEngine;
using UnityEngine.SceneManagement;

public class FileObject : MonoBehaviour
{
    public GameObject objectToOpen;
    public float doubleClickTime = 0.3f;

    private float lastClickTime = -1f;

    public void Click()
    {
        if (Time.time - lastClickTime <= doubleClickTime)
        {
            if (objectToOpen != null)
            {
                objectToOpen.SetActive(true);
            }

            lastClickTime = -1f;
        }
        else
        {
            lastClickTime = Time.time;
        }
    }
}
