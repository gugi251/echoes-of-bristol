using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using System.Collections;
using System.Collections.Generic;

public class PlaceInFrontOfCamera : MonoBehaviour
{
    public float distance = 1.5f;
    public float horizontalOffset = 0f;

    private ARRaycastManager raycastManager;
    private bool placed = false;

    void Start()
    {
        raycastManager = FindObjectOfType<ARRaycastManager>();
        StartCoroutine(WaitAndPlace());
    }

    IEnumerator WaitAndPlace()
    {
        while (!placed)
        {
            Vector3 screenCenter = new Vector3(Screen.width / 2f, Screen.height / 2f, 0);
            List<ARRaycastHit> hits = new List<ARRaycastHit>();

            if (raycastManager.Raycast(screenCenter, hits, TrackableType.PlaneWithinPolygon))
            {
                Pose hitPose = hits[0].pose;
                Transform cam = Camera.main.transform;

                Vector3 forward = new Vector3(cam.forward.x, 0, cam.forward.z).normalized;
                Vector3 right = new Vector3(cam.right.x, 0, cam.right.z).normalized;

                transform.position = new Vector3(
                    cam.position.x + forward.x * distance + right.x * horizontalOffset,
                    hitPose.position.y + (transform.localScale.y / 2f),
                    cam.position.z + forward.z * distance + right.z * horizontalOffset
                );

                placed = true;
            }

            yield return new WaitForSeconds(0.5f);
        }
    }
}