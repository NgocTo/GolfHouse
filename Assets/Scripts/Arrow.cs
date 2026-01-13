using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Arrow : MonoBehaviour
{
    public Transform playerTransform;
    public Transform golfBallTransform;
    public float arrowDistanceFromBall = 1.5f;

    private Vector3 directionToBall;
    void Update()
    {
        // Calculate a vector that describes the change in position between the camera and ball
        directionToBall = golfBallTransform.position - playerTransform.position;

        // Set the Y value to 0 so it will always be at the same height as the ball
        directionToBall.y = 0f;

        // Normalize the vector (set its length to 1)
        directionToBall.Normalize();

        // Scale the vector to the length needed so the arrow isn't too close or far from the golf ball
        directionToBall *= arrowDistanceFromBall;

        // set the arrow's position to the golf ball + the vector we just created
        transform.position = golfBallTransform.position + directionToBall;


        // Calculate the rotation of the arrow based on the vector from above
        float angle = Mathf.Atan2(directionToBall.z, directionToBall.x) * Mathf.Rad2Deg;

        // Set the rotation of the arrow based on the angle above(X 90 comes from the fact that the sprite 
        // needed to be rotated initially to the ground
        transform.rotation = Quaternion.Euler(90f, -angle, 0f);

    }

    public Vector3 GetDirectionToBallVector()
    {
        return directionToBall.normalized;
    }

    // TODO: make function to show/hide arrow
    public void DisplayArrow()
    {
        gameObject.SetActive(true);
    }
}
