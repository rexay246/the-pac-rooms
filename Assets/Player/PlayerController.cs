using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.UIElements.UxmlAttributeDescription;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float movementSpeed = 2f;
    [SerializeField] private float movementRunSpeed = 3.5f;
    [SerializeField] private float timeForMovement = 0.1f;
    [SerializeField] private FieldOfView fieldOfView;

    [SerializeField] private AudioClip PickupSound;
    [SerializeField] private AudioClip FootstepsSound;

    private Rigidbody2D rb;
    private Vector2 movementDirection;
    private Vector2 smoothedMovementInput;
    private Vector2 movementInputSmoothVelocity;
    private Vector2 mousePosition;

    private PlayerInput playerInput;
    private InputAction runAction;
    private bool isRunning = false;

    void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
        runAction = playerInput.actions["Run"];
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        StartCoroutine(PlayFootsteps());
    }

    void Update()
    {
        LookAtMouse();
    }

    void OnEnable()
    {
        runAction.started += RunStarted;
        runAction.canceled += RunCanceled;
    }

    private void FixedUpdate()
    {
        float currentSpeed = isRunning ? movementRunSpeed : movementSpeed;

        smoothedMovementInput = Vector2.SmoothDamp(
            smoothedMovementInput,
            movementDirection.normalized,
            ref movementInputSmoothVelocity,
            timeForMovement);

        rb.linearVelocity = smoothedMovementInput * currentSpeed;
    }

    void RunStarted(InputAction.CallbackContext context)
    {
        isRunning = true;
    }

    void RunCanceled(InputAction.CallbackContext context)
    {
        isRunning = false;
    }

    public void Move(InputAction.CallbackContext context)
    {
        movementDirection = context.ReadValue<Vector2>();
    }

    private void LookAtMouse()
    {
        mousePosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Vector2 dir = new Vector2(mousePosition.x - transform.position.x, mousePosition.y - transform.position.y);
        dir = dir.normalized;
        transform.up = dir;
        fieldOfView.SetAimDirection(dir);
        fieldOfView.SetOrigin(transform.position);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Pickup") && collision.gameObject.activeSelf)
        {
            collision.gameObject.SetActive(false);
            GoalGenerator.instance.CollectGoal();
            SFXManager.instance.PlaySFXClip(PickupSound, transform, 0.5f);
        }
        else if (collision.gameObject.CompareTag("Enemy"))
        {
            GoalGenerator.instance.PlayerLost();
        }
    }

    public Rigidbody2D GetRigidbody2D()
    {
        return rb;
    }

    public bool isPlayerRunning()
    {
        return isRunning;
    }

    private IEnumerator PlayFootsteps()
    {
        while (true)
        {
            if (rb.linearVelocity.magnitude > 0.1f)
            {
                SFXManager.instance.PlaySFXClip(FootstepsSound, transform, 1, 0.3f, 1f);
            }
            float timeInBetween = isRunning ? 0.25f : 0.75f;
            yield return new WaitForSeconds(timeInBetween);
        }
    } 
}
