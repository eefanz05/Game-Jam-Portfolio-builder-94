using UnityEngine;

public class playerController : MonoBehaviour
{
    public float playerSpeed = 13f;
    private float horizontal;
    private float vertical;
    [SerializeField] private Rigidbody2D rb;
    

    // Update is called once per frame
    void Update()
    {
        horizontal = Input.GetAxisRaw("Horizontal");
        vertical = Input.GetAxisRaw("Vertical");
    }
    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(vertical * playerSpeed, rb.linearVelocityY);
        rb.linearVelocity = new Vector2(horizontal * playerSpeed, rb.linearVelocityX);
    }
    public void fleetFoot()
    {
        playerSpeed = playerSpeed * 2;
    }
}
