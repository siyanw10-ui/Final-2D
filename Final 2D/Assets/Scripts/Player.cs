using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private GameObject _kickLeft;
    [SerializeField] private GameObject _kickRight;
    [SerializeField] private GameController _gameController;
    private Rigidbody2D _rb;
    private Animator _animator;
    private SpriteRenderer _spriteRenderer;
    [SerializeField] private float _speed;
    [SerializeField] private float _jump;

    private bool _facingLeft;
    private bool _isGrounded;
    private void Awake()
{
    _rb = GetComponent<Rigidbody2D>();
    _animator = GetComponent<Animator>();
    _spriteRenderer = GetComponent<SpriteRenderer>();
}

    // ------------------------------------------------------------------------
    // Add a built-in UNITY METHOD that runs EVERY FRAME.
        // Detect input to move player left/right, jump, and kick
        
     private void Update()
{
    float horizontal = Input.GetAxisRaw("Horizontal");
    _animator.SetBool("Walking", horizontal !=0);
    _animator.SetBool("isJumping", !_isGrounded);
    if (Input.GetKeyDown(KeyCode.Space))
    {
        Kick();
    }
    // Move left and right
    _rb.linearVelocity = new Vector2(
        horizontal * _speed,
        _rb.linearVelocity.y
    );

    // Turn the cat left or right
    if (horizontal < 0)
    {
        _facingLeft = true;
        _spriteRenderer.flipX = true;
    }
    else if (horizontal > 0)
    {
        _facingLeft = false;
        _spriteRenderer.flipX = false;
    }

    // Jump with W or Up Arrow
    if ((Input.GetKeyDown(KeyCode.W) ||
         Input.GetKeyDown(KeyCode.UpArrow)) && _isGrounded)
    {
        _rb.linearVelocity = new Vector2(
            _rb.linearVelocity.x,
            _jump
        );

        _isGrounded = false;
    }
}

        // Change character facing with SpriteRenderer.flipX value
        // Set animation parameters 

    // ------------------------------------------------------------------------
    private void Kick()
    {
        _animator.SetTrigger("Kick");
        if (_facingLeft)
        {
            _kickLeft.SetActive(true);
        }
        else
        {
            _kickRight.SetActive(true);
        }
    }

    // ------------------------------------------------------------------------
    // Use a built-in Unity method to detect COLLISION.
    // Use this to avoid allowing the Player to double jump- they should
    //      collide with an object with the Ground tag before being able to
    //      jump again.

private void OnCollisionStay2D(Collision2D collision)
{
    if (collision.gameObject.CompareTag("Ground"))
    {
        _isGrounded = true;
    }
}

private void OnCollisionExit2D(Collision2D collision)
{
    if (collision.gameObject.CompareTag("Ground"))
    {
        _isGrounded = false;
    }
}



}
