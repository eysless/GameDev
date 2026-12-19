using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    public int damage=20;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
//  prende danno quando tocca il collider nemico
    public void OnCollisionStay2D(Collision2D collision){
        if(collision.gameObject.CompareTag("Player")){
            PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
            }
        }
    }
}
