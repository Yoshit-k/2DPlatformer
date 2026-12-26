using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class MoonParallax : MonoBehaviour
{
    public Transform cameraTransform;
    public float parallaxFactor = 0.1f;

    private float startX;
    private float startCameraX;

    void Start()
    {
        startX = transform.position.x;
        startCameraX = cameraTransform.position.x;
    }

    void LateUpdate()
    {
        float distanceMoved = cameraTransform.position.x - startCameraX;

        transform.position = new Vector3(
            startX + distanceMoved * parallaxFactor,
            transform.position.y,
            transform.position.z
        );
    }
}
