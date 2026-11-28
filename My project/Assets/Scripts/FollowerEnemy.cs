using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowerEnemy : EnemyController
{
    public Transform player;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void FixedUpdate(){
        transform.position=Vector3.MoveTowards(transform.position,player.transform.position,maxSpeed*Time.deltaTime);
    }    
     void OnTriggerEnter2D(Collider2D other){

        if (other.gameObject.tag=="Player"){
            
            FindObjectOfType<PlayerStatus>().TakeDamage(damage);
        }
        else if (other.tag=="Wall"){
            Flip();
        }
    }
}

