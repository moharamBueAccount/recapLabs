using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RisingPlatform : MonoBehaviour
{

    public Transform pointA;
    public Transform pointB;
    public float Speed;
    private bool AtoB;
    private Vector3 TargetPosition;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (AtoB==true){
            TargetPosition =pointA.position;
        }else{
            TargetPosition =pointB.position;
        }

        Vector3 newPosition=transform.position;
        newPosition.y=Mathf.MoveTowards(transform.position.y,TargetPosition.y,Speed*Time.deltaTime);
        transform.position=newPosition;

        if (Mathf.Abs(transform.position.y-TargetPosition.y )<0.1f){
            AtoB= !AtoB;
        }
    }
    void OnCollisionEnter2D(Collision2D collision){
        if (collision.gameObject.tag=="Player"){
            collision.transform.SetParent(transform);
        }
    }
    void OnCollisionExit2D(Collision2D collision){
        if (collision.gameObject.tag=="Player"){
            collision.transform.SetParent(null);
        }
    }
}
