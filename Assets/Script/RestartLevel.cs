using UnityEngine;

public class RestartLevel : MonoBehaviour
{
   public void Restart()
   {
    UnityEngine.SceneManagement.SceneManager.LoadScene("Level");
   }
}
