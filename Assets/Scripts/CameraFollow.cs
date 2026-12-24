using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] float smoothSpeed = 0.125f;
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Vector2 desitedPosition = (Vector2)target.position;
        Vector2 smoothedPosition = Vector3.Lerp((Vector2)transform.position,desitedPosition,smoothSpeed);
        transform.position = new Vector3(smoothedPosition.x, smoothedPosition.y,-10);
        
    }
}
