
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float sprintMultiplier = 1.8f;
    public float rotationSpeed = 10f;
    public float gravity = -9.81f;
    public float jumpHeight = 1.6f;
    public float runAnimationMultiplier = 1.35f;

    [Header("References")]
    public Transform cameraTransform;
    public Animator animator;

    private CharacterController controller;
    private Vector3 velocity;
    private AudioSource movementAudioSource;
    private float footstepTimer;
    private bool alternateFootstep;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        movementAudioSource = GetComponent<AudioSource>();
        if (movementAudioSource == null)
            movementAudioSource = gameObject.AddComponent<AudioSource>();
        movementAudioSource.playOnAwake = false;
        movementAudioSource.spatialBlend = 0f;
        movementAudioSource.volume = 0.8f;

        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }

        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }
    }

    void Update()
    {
        if (Time.timeScale <= 0f)
            return;

        // WASD Input
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 inputDirection =
            new Vector3(horizontal, 0f, vertical);

        inputDirection = Vector3.ClampMagnitude(
            inputDirection, 1f
        );

        // Camera-relative movement
        Vector3 moveDirection = inputDirection;

        if (cameraTransform != null)
        {
            Vector3 forward = cameraTransform.forward;
            Vector3 right = cameraTransform.right;

            forward.y = 0f;
            right.y = 0f;

            forward.Normalize();
            right.Normalize();

            moveDirection =
                forward * inputDirection.z +
                right * inputDirection.x;

            moveDirection = Vector3.ClampMagnitude(
                moveDirection, 1f
            );
        }

        bool hasMovementInput = inputDirection.sqrMagnitude > 0.01f;
        bool isSprinting = hasMovementInput &&
                           (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift));
        float currentMoveSpeed = moveSpeed * (isSprinting ? sprintMultiplier : 1f);

        // Smooth character rotation
        if (moveDirection.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(moveDirection);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        // Jump only while grounded, then apply gravity every frame.
        if (controller.isGrounded && velocity.y < 0f)
        {
            velocity.y = -2f;
        }

        if (controller.isGrounded && Input.GetKeyDown(KeyCode.Space))
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            movementAudioSource.PlayOneShot(MovementSoundEffects.Jump, 0.85f);
        }

        velocity.y += gravity * Time.deltaTime;

        Vector3 motion = moveDirection * currentMoveSpeed;
        motion.y = velocity.y;
        controller.Move(motion * Time.deltaTime);

        if (controller.isGrounded && hasMovementInput)
        {
            footstepTimer -= Time.deltaTime;
            if (footstepTimer <= 0f)
            {
                movementAudioSource.pitch = alternateFootstep ? 1.06f : 0.96f;
                movementAudioSource.PlayOneShot(MovementSoundEffects.Footstep, 0.8f);
                alternateFootstep = !alternateFootstep;
                footstepTimer = isSprinting ? 0.34f : 0.48f;
            }
        }
        else
        {
            footstepTimer = 0f;
        }

        // Idle / Walking animation
        if (animator != null)
        {
            animator.SetFloat(
                "Speed",
                inputDirection.magnitude
            );
            animator.speed = isSprinting ? runAnimationMultiplier : 1f;
        }
    }
}
