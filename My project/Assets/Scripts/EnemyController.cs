using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public float maxSpeed=2;
    public int damage=1;
    public SpriteRenderer sr;
    public static int health=1;


    // Start is called before the first frame update
    void Start()
    {
        sr.GetComponent<SpriteRenderer>();
    }
    
    // Update is called once per frame
    void Update()
    {
        
    }
    
    void OnTriggerEnter2D(Collider2D other){

        if (other.tag=="Player"){
            
            FindObjectOfType<PlayerStatus>().TakeDamage(damage);
            Flip();
        }
        else if (other.tag=="Wall"){
            Flip();
        }
    }
    public void Flip(){
        sr.flipX=!sr.flipX;
    }
    public void EnemyTakeDamage(int damage)
{
    health -= damage;
    if (health <= 0)
    {
        health = 0;
    }

    if (health == 0)
    {
        Debug.Log("Enemy Finished");
        Destroy(gameObject);
    }
}
}
