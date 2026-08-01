using UnityEngine;

public class Coins : MonoBehaviour
{
    void OnCollisionEnter2D(Collision2D collision)
    {
      if(collision.gameObject.CompareTag("Player"))
      {
        Berjalan Berjalan = collision.gameObject.GetComponent<Berjalan>();
        Berjalan.Coins += 1;
        Destroy (this.gameObject);
      }
    }
}
