using UnityEngine;

public class Dead : MonoBehaviour
{
  private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Damage")
        {
            Die();
        } 
    }

    private void Die()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene("Level");
    }
}
