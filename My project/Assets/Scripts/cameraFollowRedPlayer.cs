using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cameraFollowRedPlayer : MonoBehaviour
{
    public Transform TargetObject;
    public float CameraSpeed;

    public float maxx,maxy,minx,miny;
    private float ClampX,ClampY;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void FixedUpdate(){
        if (TargetObject!=null){
                    Vector2 newCamPosition= Vector2.Lerp(transform.position,TargetObject.position, Time.deltaTime*CameraSpeed);
                    ClampX=Mathf.Clamp(newCamPosition.x,minx,maxx);
                    ClampY=Mathf.Clamp(newCamPosition.y,miny,maxy);
                    this.transform.position=new Vector3(ClampX,ClampY,-10f);
        }
    }
}

