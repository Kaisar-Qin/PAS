using UnityEngine;

public class Chest : MonoBehaviour
{
    public GameObject winUI;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            Time.timeScale = 1f ;
            winUI.SetActive(true);
        }
    }
}
