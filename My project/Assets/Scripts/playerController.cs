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


    private Animator anim;//to control the player animation in code 


    
    // Start is called before the first frame update
    void Start()
    {
        anim=GetComponent<Animator>();//attachement component that order the animator to works when player move    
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

        //using the capital words this means the parameters i am using in the conditions in the transitions between the animations inside the animator 
        anim.SetFloat("SPEED",Mathf.Abs(GetComponent<Rigidbody2D>().velocity.x));//here i give the SPEED parameter the same value of the x axis velocity and i user the mathf.abs() to make sure the sign always positive
        anim.SetFloat("HEIGHT",GetComponent<Rigidbody2D>().velocity.y);//notice there i dont use the math abs cause i need the negative sign when i fall
        anim.SetBool("GROUNDED",grounded);//this one read the grounded status to know when it have to stop falling 
    }

    void FixedUpdate(){
        grounded=Physics2D.OverlapCircle(groundCheck.position,groundCheckRadius,whatIsGround);
    }
}
