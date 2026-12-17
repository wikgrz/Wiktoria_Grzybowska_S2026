using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{

    private SpriteRenderer sprite;
    private Rigidbody2D rb;

    [SerializeField] private float speed;
    [SerializeField] private float jumpSpeed;
    private bool grounded;
    //public bool canMove = true;
    
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>(); //tworzy referencje rb z obiektu
        sprite = rb.GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {

        float horizontalInput = Input.GetAxis("Horizontal");
        rb.velocity = new Vector2(horizontalInput * speed, rb.velocity.y); //nadaje nowy kierunek rb velocity (lewo-prawo)

        if (Input.GetKeyDown(KeyCode.Space) && grounded)    //jesli gracz wcisnie spacje i bool grounded == prawda
        {
            Jump();    //wykona sie to co w funkcji Jump()
        }
    }

    private void Jump()  //funkcja Jump()
    {
        rb.velocity = new Vector2(rb.velocity.x, jumpSpeed);  //zmienia y w rb velocity na zmienna speed
        grounded = false;      //postac jest w skoku wiec nie dotyka ziemi
    }

    private void OnCollisionEnter2D(Collision2D collision)   //kiedy gracz dotknie czegos
    {
        if (collision.gameObject.tag == "Ground")    //jesli gameobject ktory gracz dotknie ma tag ground to
        {
            grounded = true; //postac dotyka podlogi
        }
    }

    
    
}
