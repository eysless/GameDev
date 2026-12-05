using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovements : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 7f;

    //variabili controllo terreno
    public Collider2D groundCheck;
    public LayerMask groundLayer;
    private bool isGrounded;
    //variabili
    private Rigidbody2D rb;
    private PlayerControls controls;
    private Vector2 moveInput;
    private Animator anim;
    private SpriteRenderer sr;

    private void Awake(){
        rb=GetComponent<Rigidbody2D>();
        controls= new PlayerControls();
        anim=GetComponent<Animator>();
        sr=GetComponent<SpriteRenderer>();
    }
    private void OnEnable()
    {
        controls.Enable();
    }

    private void OnDisable()
    {
        controls.Disable();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        moveInput = controls.PlayerAction.Move.ReadValue<Vector2>();

        // Salto solo se tocco terra
        isGrounded = groundCheck.IsTouchingLayers(groundLayer);

        if (controls.PlayerAction.Jump.WasPressedThisFrame() && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
       
        //gestione animazioni
         bool ismoving= moveInput.x != 0;
         anim.SetBool("IsRunning",ismoving);

         if(moveInput.x>0){
             sr.flipX=false;
         }else if(moveInput.x<0){
            sr.flipX=true;
         }
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveInput.x * moveSpeed, rb.linearVelocity.y);
    }
}
