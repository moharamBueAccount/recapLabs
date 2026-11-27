using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cameraZoomRedPlayer : MonoBehaviour
{

    private Camera cam;

    public float TargetZoom;//the valude of zoom

    private float scrollData;//value will be readen by the scroll mouse 

    public float zoomSpeed;//speed of zooming 

    // Start is called before the first frame update
    void Start()
    {
        cam=GetComponent<Camera>();
        TargetZoom=cam.orthographicSize;//default value 
        
    }

    // Update is called once per frame
    void Update()
    {
        scrollData=Input.GetAxis("Mouse ScrollWheel");
        TargetZoom=TargetZoom-scrollData;
        TargetZoom=Mathf.Clamp(TargetZoom,3,6);
        cam.orthographicSize=Mathf.Lerp(cam.orthographicSize,TargetZoom,Time.deltaTime*zoomSpeed);
    }
}
