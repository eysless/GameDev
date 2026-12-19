using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;


public class PlayerMovements : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 7f;

    //variabili controllo terreno
    public Collider2D groundCheck;
    public LayerMask groundLayer;
    private bool isGrounded;

    // variabili Attacco
    public Collider2D attackArea;
    public LayerMask enemyLayers;
    public float attackCooldown= 0.4f;


    //variabili
    private Rigidbody2D rb;
    private PlayerControls controls;
    private Vector2 moveInput;
    private Animator anim;
    private SpriteRenderer sr;
    private float nextAttackTime= 0f;
    private float attackAreaOffsetX;

    private void Awake(){
        rb=GetComponent<Rigidbody2D>();
        controls= new PlayerControls();
        anim=GetComponent<Animator>();
        sr=GetComponent<SpriteRenderer>();

        // Salva la distanza iniziale assoluta dell'area d'attacco dal centro del Player
        if (attackArea != null)
        {
            attackAreaOffsetX = Mathf.Abs(attackArea.transform.localPosition.x);
        }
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
        anim.SetBool("IsGrounded",isGrounded);
        //sposta lo sguardo del player e lattack area in base a dove guarda
         if(moveInput.x>0){
             sr.flipX=false;

             if(attackArea!=null){
                Vector3 pos = attackArea.transform.localPosition;
                attackArea.transform.localPosition = new Vector3(attackAreaOffsetX,pos.y,pos.z);
             }
         }
         else if(moveInput.x<0){
            sr.flipX=true;
             if(attackArea!=null){
                Vector3 pos = attackArea.transform.localPosition;
                attackArea.transform.localPosition = new Vector3(-attackAreaOffsetX,pos.y,pos.z);
             }
         }

         //chiama attacco con la spada se è passato abbastanza tempo dall ultimo attacco
         if(controls.PlayerAction.SwordAttack.WasPressedThisFrame() && Time.time>=nextAttackTime){
            SwordAttack();
            nextAttackTime = Time.time + attackCooldown;
         }
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveInput.x * moveSpeed, rb.linearVelocity.y);
    }
    
    //attacco con spada
    private void SwordAttack(){
        anim.SetTrigger("SwordAttack");
        // Controlla se ci sono nemici dentro attackArea
        if (attackArea != null)
        {
            ContactFilter2D filter = new ContactFilter2D();
            filter.SetLayerMask(enemyLayers);
            filter.useTriggers = true;

            List<Collider2D> hitEnemies = new List<Collider2D>();
            attackArea.Overlap(filter, hitEnemies);

            foreach (Collider2D enemy in hitEnemies)
            {
                Debug.Log("Colpito: " + enemy.name);
                // Qui ci va la funzione per togliere vita al nemico
            }
        }
    }
}
