using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BloodBarLookAtCamera : MonoBehaviour
{
    private CharaterMove charaterMove;
    private Camera cam;
    private bool isFind = false;
    private void Update()
    {
        if(!isFind)
        {
            charaterMove = FindObjectOfType<CharaterMove>();
            if(charaterMove != null )
            {
                isFind = true;
                cam = charaterMove.transform.GetChild(2).GetComponent<Camera>();
            }
        }
        if( cam != null )
            transform.LookAt(cam.transform.position, Vector3.up);
    }
}
