using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float minMoveSpeedAtZeroEnergy = 2.5f;

    private Rigidbody2D rb;
    private Vector2 moveInput;
    private Animator animator;
    private AudioManager audioManager;
    private PlayerData playerData;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        audioManager = FindObjectOfType<AudioManager>();
        playerData = FindObjectOfType<PlayerData>();
    }

    void Update()
    {
        rb.linearVelocity = moveInput * GetCurrentMoveSpeed();

        bool isMoving = moveInput.sqrMagnitude > 0.01f;

        if (audioManager != null)
        {
            if (isMoving && Time.timeScale > 0f)
                audioManager.StartFootsteps();
            else
                audioManager.StopFootsteps();
        }
    }

    public void Move(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();

        bool isMoving = moveInput.sqrMagnitude > 0.01f;

        animator.SetBool("isWalking", isMoving);

        if (!isMoving)
        {
            animator.SetFloat("LastInputX", animator.GetFloat("InputX"));
            animator.SetFloat("LastInputY", animator.GetFloat("InputY"));
        }

        animator.SetFloat("InputX", moveInput.x);
        animator.SetFloat("InputY", moveInput.y);
    }

    float GetCurrentMoveSpeed()
    {
        if (playerData == null || playerData.maxEnergy <= 0)
            return moveSpeed;

        float energyPercent = (float)playerData.energy / playerData.maxEnergy;
        return Mathf.Lerp(minMoveSpeedAtZeroEnergy, moveSpeed, energyPercent);
    }

    void OnDisable()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.StopFootsteps();
    }
}