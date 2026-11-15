
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class FPSMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 3f;
    public float gravity = -20f;

    [Header("Jump")]
    public float jumpHeight = 1.5f;

    [Header("Camera Look")]
    public Transform cameraHolder;
    public float mouseSensitivity = 1.2f;
    public float touchSensitivity = 0.12f;
    public float lookLimit = 80f;

    [Header("Weapon Animation")]
    [SerializeField] private Animator weaponAnimator;

    private static readonly int IsWalkingHash =
        Animator.StringToHash("IsWalking");

    private CharacterController controller;
    private float verticalVelocity;
    private float pitch;
    private float lookReadyAt;
    private void OnApplicationFocus(bool focused) { if (focused) lookReadyAt = Time.unscaledTime + .25f; }

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        // The courtyard terrain contains short, steep ridges. The old 45-degree
        // limit treated these like walls and required jumping to get unstuck.
        controller.slopeLimit = 75f;
        controller.stepOffset = .4f;
        controller.minMoveDistance = 0f;

    }

    private void Start()
    {
        if (cameraHolder == null)
        {
            Debug.LogError("Assign CameraHolder in FPSMovement.");
            enabled = false;
            return;
        }

        lookReadyAt = Time.unscaledTime + .25f;
        pitch = cameraHolder.localEulerAngles.x;

        if (pitch > 180f)
            pitch -= 360f;

        Cursor.lockState = Application.isMobilePlatform ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        if (GameOverlay.BlockInput || GetComponent<PlayerLoadout>()?.ShopOpen == true) return;
        HandleMovement();
        HandleCameraLook();
        HandleCursor();
        UpdateWalkingAnimation();
    }

    private void HandleMovement()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        Vector2 mobileMove = MobileInput.MoveInput;

        if (mobileMove.sqrMagnitude > 0f)
        {
            x = mobileMove.x;
            z = mobileMove.y;
        }

        Vector3 direction =
            transform.right * x + transform.forward * z;

        direction = Vector3.ClampMagnitude(direction, 1f);

        bool supported = controller.isGrounded;
        if (verticalVelocity <= 0f && Physics.SphereCast(
            transform.position + Vector3.up * .35f, .2f, Vector3.down,
            out RaycastHit ground, .5f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) &&
            Vector3.Angle(ground.normal, Vector3.up) <= controller.slopeLimit)
        {
            supported = true;
            direction = Vector3.ProjectOnPlane(direction, ground.normal).normalized * direction.magnitude;
        }
        bool touchJump = MobileInput.ConsumeJump();
        if (supported && verticalVelocity <= 0f)
        {
            verticalVelocity = -2f;
            if (Input.GetKeyDown(KeyCode.Space) || touchJump)
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
        else verticalVelocity = Mathf.Max(-30f, verticalVelocity + gravity * Time.deltaTime);

        Vector3 velocity =
            direction * moveSpeed +
            Vector3.up * verticalVelocity;

        CollisionFlags flags = controller.Move(velocity * Time.deltaTime);
        if ((flags & CollisionFlags.Above) != 0 && verticalVelocity > 0f) verticalVelocity = 0f;
        if ((flags & CollisionFlags.Below) != 0 && verticalVelocity < 0f) verticalVelocity = -2f;
    }

    private void UpdateWalkingAnimation()
    {
        if (weaponAnimator == null ||
            !weaponAnimator.isActiveAndEnabled)
            return;

        bool keyboardWalking =
            Input.GetKey(KeyCode.W) ||
            Input.GetKey(KeyCode.A) ||
            Input.GetKey(KeyCode.S) ||
            Input.GetKey(KeyCode.D);

        bool isWalking =
            (keyboardWalking || MobileInput.MoveInput.sqrMagnitude > .01f) && controller.isGrounded;

        weaponAnimator.SetBool(IsWalkingHash, isWalking);
    }

    private void HandleCameraLook()
    {
        if (Time.unscaledTime < lookReadyAt) return;
        Vector2 touchDelta =
            MobileLookAreaTouch.ConsumeLookDelta();

        if (touchDelta.sqrMagnitude > 0f)
        {
            ApplyLook(
                touchDelta.x * touchSensitivity,
                touchDelta.y * touchSensitivity
            );
        }

        if (!Application.isMobilePlatform && Cursor.lockState == CursorLockMode.Locked)
        {
            float mouseX =
                Input.GetAxis("Mouse X") * mouseSensitivity * GameOverlay.MouseMultiplier;

            float mouseY =
                Input.GetAxis("Mouse Y") * mouseSensitivity * GameOverlay.MouseMultiplier;

            ApplyLook(mouseX, mouseY);
        }
    }

    private void ApplyLook(float lookX, float lookY)
    {
        if (GetComponent<PlayerLoadout>()?.Aiming == true) { lookX *= .4f; lookY *= .4f; }
        transform.Rotate(0f, lookX, 0f);

        pitch -= lookY;
        pitch = Mathf.Clamp(pitch, -lookLimit, lookLimit);

        cameraHolder.localRotation =
            Quaternion.Euler(pitch, 0f, 0f);
    }

    private void HandleCursor()
    {
        if (Application.isMobilePlatform) return;
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        if (Input.GetMouseButtonDown(0))
        {
            Cursor.lockState = Application.isMobilePlatform ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}
