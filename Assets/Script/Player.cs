using System.Runtime.CompilerServices;
using UnityEngine;

public class Player : MonoBehaviour
{
    public float speed = 4f;// скорость  персонажа
    public float jumpForce = 5f; //сила прыжка
    private Rigidbody2D rb; //fizika
    private float horizontal;//переменная для семейства клавиш
    public Transform groundCheck;
    private float groundCheckRadius = 0.1f;
    public LayerMask groundLayer;
    public bool isGround;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();//polychenie fiziki
    }
    void Update()
    {
        horizontal = Input.GetAxis("Horizontal");//добавили кнопки вправо влево
                                                 //
        rb.linearVelocity = new Vector2(horizontal*speed,rb.linearVelocity.y);
       Flip();
        isGround = Physics2D.OverlapCircle(groundCheck.position,groundCheckRadius,groundLayer);
        if(Input.GetKeyDown(KeyCode.Space) && isGround)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);

        }
    }
    private void Flip()
    {
        if (horizontal > 0)
        {
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
        else if (horizontal < 0)
        {
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
        
    }
    private void OnDrawGizmosSelected()
    {
      Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}

