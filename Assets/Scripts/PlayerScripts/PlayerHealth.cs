using UnityEngine;

public class PlayerHealth : MonoBehaviour
{   
    public int health;
    public int maxHealth=100;

    //variabili per far si che non muoia istantaneamente sempre
    public float invincibilityDuration = 1f;
    private float invincibleTimer = 0f;

    private Animator anim;
    private Rigidbody2D rb;
    private PlayerMovements movements;
    private bool isDead = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        health=maxHealth;
        anim=GetComponent<Animator>();
        rb=GetComponent<Rigidbody2D>();
        movements=GetComponent<PlayerMovements>();
    }

    // Update is called once per frame
    void Update()
    {
        if(invincibleTimer>0){
            invincibleTimer-=Time.deltaTime;
        }
    }
    
    public void TakeDamage(int amount){
        //ignora danno
        if(isDead || invincibleTimer>0)
            return;

        health-=amount;
        invincibleTimer=invincibilityDuration;
        Debug.Log("Player colpito! Vita rimasta: "+health);

        if(health<=0){
            health=0;
            Die();
        }
        else{
            anim.SetTrigger("Hurt");
        }
    }

    public void Die(){
        isDead=true;
        Debug.Log("Il Player è morto!");

        //blocca i movimenti
        if(movements !=null)
            movements.enabled = false;
        if(rb !=null)
            rb.linearVelocity= Vector2.zero;

        anim.SetTrigger("Death");    
    }
}
