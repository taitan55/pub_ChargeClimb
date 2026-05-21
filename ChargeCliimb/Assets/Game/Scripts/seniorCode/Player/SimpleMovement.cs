using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class SimpleMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 7f;
    public LayerMask groundLayer;
    public float groundCheckRadius = 0.2f;

    private Rigidbody rb;
    private bool isGrounded;
    private EdgeGrabber edgeGrabber;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        edgeGrabber = GetComponent<EdgeGrabber>();
    }

    void Update()
    {
        // よじ登り中は入力禁止
        if (edgeGrabber != null && edgeGrabber.IsClimbing)
            return;

        // 接地判定
        isGrounded = Physics.Raycast(transform.position, Vector3.down, 1.15f);

        // ジャンプ処理
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.velocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            Debug.Log("ジャンプ！");
        }
    }

    void FixedUpdate()
    {
        if (edgeGrabber != null && edgeGrabber.IsClimbing)
            return;

        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 moveDir = (transform.forward * v + transform.right * h).normalized;

        Vector3 newVelocity = new Vector3(moveDir.x * moveSpeed, rb.velocity.y, moveDir.z * moveSpeed);
        rb.velocity = newVelocity;
    }
}
