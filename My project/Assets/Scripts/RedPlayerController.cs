using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RedPlayerController : MonoBehaviour
{
    public float moveSpeed;
    public float jumpHeight ;
    public KeyCode SpaceBar;
    public KeyCode R;
    public KeyCode L;



    private Animator anim;




    private bool grounded;//true if he is touching and use the transform groundCHeck to decide 
    public float groundCheckRadius;//here is the radius of the how much and slitly he is touching it 
    public Transform groundCheck ;//here where you going to check if the player is touching the ground 
    public LayerMask whatIsGround;//this where i am going to tell what is the ground which is any layer (group) that has the name ground 


    // Start is called before the first frame update
    void Start()
    {
        anim=GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(SpaceBar)&& grounded){
            GetComponent<Rigidbody2D>().velocity=new Vector2(GetComponent<Rigidbody2D>().velocity.x,jumpHeight);
        } if (Input.GetKey(R)){
             GetComponent<Rigidbody2D>().velocity=new Vector2(moveSpeed,GetComponent<Rigidbody2D>().velocity.y);
            if (GetComponent<SpriteRenderer>()!=null){
                GetComponent<SpriteRenderer>().flipX=false;
            }

        }if (Input.GetKey(L)){

            
             GetComponent<Rigidbody2D>().velocity=new Vector2(-moveSpeed,GetComponent<Rigidbody2D>().velocity.y);
         if (GetComponent<SpriteRenderer>()!=null){
                GetComponent<SpriteRenderer>().flipX=true ;
            }
        }


        anim.SetFloat("SPEED",Mathf.Abs(GetComponent<Rigidbody2D>().velocity.x));
        anim.SetFloat("Height",(GetComponent<Rigidbody2D>().velocity.y));
        anim.SetBool("GROUNED",grounded);
    }

    void FixedUpdate(){//cause no need to check it each frame only each 0.2 sec will be enough 
                    
        grounded=  Physics2D.OverlapCircle(groundCheck.position,groundCheckRadius,whatIsGround);
    }
}
