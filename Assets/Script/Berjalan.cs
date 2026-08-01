using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class Berjalan : MonoBehaviour
{
    InputAction gerakPlayer;
    InputAction lompatPlayer;
    private float kecepatan = 5f;
    private Rigidbody2D rb;
    private Animator animasiPlayer;
    private SpriteRenderer spritePlayer;
    public float jumpForce = 5f;
    private bool isGrounded;
    public int Coins;
    public TMP_Text coinText;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gerakPlayer = InputSystem.actions.FindAction("Move");
        lompatPlayer = InputSystem.actions.FindAction("Jump");
        rb = GetComponent<Rigidbody2D>();

        animasiPlayer = GetComponent<Animator>();
        spritePlayer = GetComponent<SpriteRenderer>();
    }
   

    // Update is called once per frame
    void Update()
    {
        Vector2 arahGerak = gerakPlayer.ReadValue<Vector2>();
        // rb.linearVelocity = arahGerak * kecepatan;

        rb.linearVelocity = new Vector2(arahGerak.x * kecepatan, rb.linearVelocity.y);

        if (arahGerak.x !=0){
            spritePlayer.flipX= arahGerak.x<0;
        }
        
        if (lompatPlayer.triggered && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            animasiPlayer.SetTrigger("isJumping");
        }

        bool IdleMc = arahGerak.magnitude >0.1f;
        animasiPlayer.SetBool("isWalking",IdleMc);

        coinText.text = Coins.ToString();
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
         {
            isGrounded = false;
        }
    }  

}