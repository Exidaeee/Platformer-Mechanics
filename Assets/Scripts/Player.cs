using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public float speed = 5.0f;
    public float jumpForce = 12.0f;

    private Rigidbody2D _rb2d;
    private Animator _anim;
    private BoxCollider2D _box;
    private bool _isGrounded;
    private MovingPlatform _currentPlatform;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rb2d = GetComponent<Rigidbody2D>();
        _anim = GetComponent<Animator>();
        _box = GetComponent<BoxCollider2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (CheckToJump() && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            _rb2d.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }

    }

    private void FixedUpdate()
    {
        Vector2 moveInput = Vector2.zero;
        if (Keyboard.current.dKey.isPressed) moveInput.x = 1.0f;
        if (Keyboard.current.aKey.isPressed) moveInput.x = -1.0f;

        _rb2d.linearVelocity = new Vector2(moveInput.x * speed, _rb2d.linearVelocity.y);
        _rb2d.gravityScale = _isGrounded && moveInput.x == 0 ? 0.0f : 1.0f;
        UpdateAnimation(moveInput);
    }

    public void UpdateAnimation(Vector2 moveInput)
    {
        _anim.SetFloat("speed", Mathf.Abs(moveInput.x));
        Vector3 pScale = Vector3.one;

        if (_currentPlatform != null)
        {
            pScale = _currentPlatform.transform.localScale;
        }

        if (!Mathf.Approximately(moveInput.x, 0))
        {
            transform.localScale = new Vector3( Mathf.Sign(moveInput.x) / pScale.x, 1 / pScale.y, 1);
        }
    }
    public bool CheckToJump()
    {
        
        Vector3 max = _box.bounds.max;
        Vector3 min = _box.bounds.min;

        Vector2 corner1 = new Vector2(max.x, min.y - .1f);
        Vector2 corner2 = new Vector2(min.x, min.y - .2f);
        
        Collider2D hit = Physics2D.OverlapArea(corner1, corner2);
        if (hit != null)
        {
            _isGrounded = true;
           _currentPlatform = hit.GetComponent<MovingPlatform>();
            if (_currentPlatform != null)
            {
                HandleMovingPlatform(_currentPlatform);
            }
            else transform.parent = null;
        }
        else _isGrounded = false;
        return _isGrounded;
    }

    public void HandleMovingPlatform(MovingPlatform movingPlatform)
    {
        transform.parent = movingPlatform.transform;
    }    
}
