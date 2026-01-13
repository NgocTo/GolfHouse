using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FirstPersonController : MonoBehaviour
{
    public float movementSpeed = 0.5f;
    public float lookSensitivity = 2.0f;
    private float characterHeight = 1.6f;

    private Vector2 mouseAbsolute;
    private CharacterController characterController;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = false;
        characterController = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        // character's initial position
        Vector3 lastFramePosition = transform.position;

        // Movements
        Vector3 forwardMovement = transform.forward;
        forwardMovement.y = 0f;
        forwardMovement.Normalize();
        forwardMovement *= Input.GetAxis("Vertical");

        Vector3 rightMovement = transform.right;
        rightMovement *= Input.GetAxis("Horizontal");
        Vector3 movementVector = forwardMovement + rightMovement;
        movementVector.Normalize();

        //transform.Translate(movementVector * movementSpeed * Time.deltaTime, Space.World);
        // Use CharacterController to move the player
        characterController.Move(movementVector * movementSpeed * Time.deltaTime);

        // Camera
        Vector2 mouseDelta = new Vector2(Input.GetAxisRaw("Mouse X"), Input.GetAxisRaw("Mouse Y"));

        mouseDelta *= lookSensitivity;
        mouseAbsolute += mouseDelta;
        mouseAbsolute.y = Mathf.Clamp(mouseAbsolute.y, -90, 90f);

        transform.localRotation = Quaternion.AngleAxis(mouseAbsolute.y, Vector3.left);
        Quaternion yRotation = Quaternion.AngleAxis(mouseAbsolute.x, transform.InverseTransformDirection(Vector3.up));
        transform.localRotation *= yRotation;

        RaycastHit raycastHitInfo;

        // Layer to ignore with the raycast
        int layerMask = 3;
        bool didRaycastHitObject = Physics.Raycast(transform.position, Vector3.down, out raycastHitInfo, 50f, layerMask);

        if (didRaycastHitObject)
        {
            transform.position = raycastHitInfo.point + Vector3.up * characterHeight;
        }
        else
        {
            transform.position = lastFramePosition;
        }

    }
}
