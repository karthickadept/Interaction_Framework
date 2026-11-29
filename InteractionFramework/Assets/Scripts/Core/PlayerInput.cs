using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    public InputSystem_Actions playerInputAction;
    public Vector2 moveInput, lookDelta;
    public float movementSpeed = 5f;
    public float turnSpeed = 120f;
    public float headSpeed = 120f;
    public float yawDelta;
    public float pitchDelta;
    public Rigidbody rb;
    public Camera mainCamera;
    public float currentPitchData;

    public event Action OnInteractRequested;
    private void Awake()
    {
        playerInputAction = new InputSystem_Actions();
    }
    private void OnEnable()
    {
        playerInputAction.Player.Interact.performed += OnInteracted;
        playerInputAction.Player.Enable();
    }

    private void OnDisable()
    {
        playerInputAction.Player.Interact.performed -= OnInteracted;
        playerInputAction.Player.Disable();
    }
    void Update()
    {
        moveInput = playerInputAction.Player.Move.ReadValue<Vector2>();
        lookDelta = playerInputAction.Player.Look.ReadValue<Vector2>();
        yawDelta += lookDelta.x * turnSpeed * Time.deltaTime;
        pitchDelta += lookDelta.y * headSpeed * Time.deltaTime;
    }
    private void FixedUpdate()
    {
        Vector3 velocity = rb.rotation * Vector3.right * moveInput.x + rb.rotation * Vector3.forward * moveInput.y;
        if(velocity.sqrMagnitude > 1)
        {
            velocity.Normalize();
        }

        Vector3 targetVelocity = velocity * movementSpeed;
        rb.linearVelocity = new Vector3(targetVelocity.x, rb.linearVelocity.y, targetVelocity.z);

        if(Mathf.Abs(yawDelta) > 0.0001f)
        {
            Quaternion turnValue = Quaternion.Euler(0, yawDelta, 0);
            rb.MoveRotation(turnValue * rb.rotation);
            yawDelta = 0f;
        }
        if(Mathf.Abs(pitchDelta) > 0.0001f)
        {
            currentPitchData += pitchDelta;
            currentPitchData = Mathf.Clamp(currentPitchData, -80f, 80f);
            Quaternion headTurnValue = Quaternion.Euler(currentPitchData, 0, 0);
            mainCamera.transform.localRotation = headTurnValue;
            pitchDelta = 0f;
        }
    }

    public void OnInteracted(InputAction.CallbackContext context)
    {
        if(OnInteractRequested != null)
        {
            OnInteractRequested();
        }
    }

    private void OnDestroy()
    {
        playerInputAction.Dispose();
    }
}
