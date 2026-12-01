using UnityEngine;
using UnityEngine.InputSystem;

public class Ejemplo : MonoBehaviour
{
    [SerializeField] InputActionReference moveAction;
    [SerializeField] InputActionReference jumpAction;
    [SerializeField] float speed = 5f;
    [SerializeField] float jumpForce = 22f;
    Rigidbody rb;
    Vector3 movementDirection;
    private bool isJumping;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnEnable()
    {
        moveAction.action.Enable();
        jumpAction.action.Enable();
    }

    private void OnDisable()
    {
        moveAction.action.Disable();
        jumpAction.action.Disable();
    }
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 direction = moveAction.action.ReadValue<Vector2>();//cojo el input

        Vector3 movementDirection = new Vector3(direction.x, 0, direction.y);//lo transformo a coordenadas 3d

        if (jumpAction.action.WasPressedThisFrame())
        {
            isJumping = true;
        }

        transform.position += movementDirection * speed * Time.deltaTime;
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = movementDirection * speed;

        if (isJumping)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isJumping = false;
        }
    }
}


 
 
 
 
