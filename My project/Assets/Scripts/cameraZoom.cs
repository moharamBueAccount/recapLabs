using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cameraZoom : MonoBehaviour
{
    //GG
    private Camera cam;
    public float targetZoom=3;//the value zoom that i want to mainpulating camera size
    private float scrollData;//float collected upon mouse scrolling 
    public float zoomSpeed=3;//speed of zooming process in or out

    // Start is called before the first frame update
    void Start()
    {
        cam = GetComponent<Camera>();
        targetZoom =cam.orthographicSize;


    }

    // Update is called once per frame
    void Update()
    {
        scrollData=Input.GetAxis("Mouse ScrollWheel");
        targetZoom= targetZoom  - scrollData;
        targetZoom=Mathf.Clamp(targetZoom,3,6);
        cam.orthographicSize=Mathf.Lerp(cam.orthographicSize,targetZoom,Time.deltaTime*zoomSpeed);
    }
}
