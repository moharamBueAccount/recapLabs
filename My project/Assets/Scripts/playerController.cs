using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using UnityEngine;

public class playerController : MonoBehaviour
{

    public float moveSpeed;
    public float jumpHeight;
    public KeyCode spacebar;
    public KeyCode L;
    public KeyCode R;
    //not clear
    public Transform groundCheck;
    public float groundCheckRadius;
    public LayerMask whatIsGround ; //where the layer(group of objects) name stored 
    private bool grounded;
    //end of not clear
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {   //here the movement code 
        if (Input.GetKeyDown(spacebar)&&grounded){
            GetComponent<Rigidbody2D>().velocity =new Vector2(GetComponent<Rigidbody2D>().velocity .x,jumpHeight);
        }
        if (Input.GetKey(L)){
            GetComponent<Rigidbody2D>().velocity=new Vector2(-moveSpeed,GetComponent<Rigidbody2D>().velocity.y);
            if (GetComponent<SpriteRenderer>() != null)
            {
                GetComponent<SpriteRenderer>().flipX=true;
            }
        }
        if (Input.GetKey(R)){
           
           
            GetComponent<Rigidbody2D>().velocity=new Vector2(moveSpeed,GetComponent<Rigidbody2D>().velocity.y);
            if (GetComponent<SpriteRenderer>() != null)
            {
                GetComponent<SpriteRenderer>().flipX=false ;
            }
        }
    }

    void FixedUpdate(){
        grounded=Physics2D.OverlapCircle(groundCheck.position,groundCheckRadius,whatIsGround);
    }
}
