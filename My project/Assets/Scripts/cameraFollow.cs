using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cameraFollow : MonoBehaviour
{



    //note if the Transform keyword writen by capital case this means create object variable but if written by small case this mean the object has the attached script


    public Transform target;//this the object which the camera will follow and note that each GameObject has a transform component ( It contains the rotation, position and scaling data of that game object)
    public float cameraSpeed;
    public float minx,miny,maxx,maxy;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    void FixedUpdate(){
        if(target!=null){
            Vector2 newCameraPosition =Vector2.Lerp(transform.position,target.position,Time.deltaTime*cameraSpeed);//past position , new position ,speed (smooth of movement) of transofrmation and the lerp is the how the camera will behave against the target movement and its a linear interpolation
            float ClampX=Mathf.Clamp(newCameraPosition.x,minx,maxx);
            float ClampY=Mathf.Clamp(newCameraPosition.y,miny,maxy);
            transform.position = new Vector3(ClampX,ClampY,-10f);//using Vector3 cause cameras position is three dimensional

        }
    }
}
