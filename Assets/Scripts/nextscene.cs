using UnityEngine;
using UnityEngine.SceneManagement;

public class nextscene : MonoBehaviour
{
   public void next()
    {
        SceneManager.LoadScene("The Camera Scene");
    }
}
