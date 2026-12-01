using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private GameObject _kickLeft;
    [SerializeField] private GameObject _kickRight;
    [SerializeField] private GameController _gameController;
    // Add member variables to store references to this GameObject's 
    //      Rigidbody, Animator, and SpriteRenderer.
    [SerializeField] private Rigidbody2D _rigidbody;
    [SerializeField] private Animator _animator;
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private float _speed = 6f;
    [SerializeField] private float _jump = 10f;

    private bool _facingLeft;
    private bool _isGrounded;

    // ------------------------------------------------------------------------
    // Add a built-in UNITY METHOD that runs EVERY FRAME.
        // Detect input to move player left/right, jump, and kick
        // Change character facing with SpriteRenderer.flipX value
        // Set animation parameters 
    private void Update()
    {
        float moveX = 0f;

        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            moveX = -1f;
        }
        else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            moveX = 1f;
        }

        if (moveX < 0f)
        {
            _facingLeft = true;
            if (_spriteRenderer != null)
            {
                _spriteRenderer.flipX = true;
            }
        }
        else if (moveX > 0f)
        {
            _facingLeft = false; 
            if (_spriteRenderer != null)
            {
                _spriteRenderer.flipX = false;
            }
        }
        if (_rigidbody != null)
        {
            _rigidbody.linearVelocity = new Vector2(moveX * _speed, _rigidbody.linearVelocity.y);
        }

        bool wantsJump = Input.GetKeyDown(KeyCode.W) || Input.GetKey(KeyCode.UpArrow);
        if (wantsJump && _isGrounded && _rigidbody != null && _rigidbody.linearVelocity.y >= 0f)
        {
            _rigidbody.linearVelocity = new Vector2(_rigidbody.linearVelocity.x, _jump);
            _isGrounded = false;
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Kick();
        }

        if (_animator != null)
        {
            bool isWalking = moveX != 0f && _isGrounded;
            bool isJumping = !_isGrounded;
            _animator.SetBool("walking", isWalking);
            _animator.SetBool("jumping", isJumping);
        }
    }
    // ------------------------------------------------------------------------
    private void Kick()
    {
        // Set animation parameter.
        if (_animator != null)
        {
            _animator.SetTrigger("kick");
        }
        if (_facingLeft)
        {
            if (_kickLeft != null) _kickLeft.SetActive(true);
            if (_kickRight != null) _kickRight.SetActive(false);    
        }
        else
        {
            if (_kickRight != null) _kickRight.SetActive(true);
            if (_kickLeft != null) _kickLeft.SetActive(false);
        }
        // Either activate left or right kick based on character facing
    }

    // ------------------------------------------------------------------------
    // Use a built-in Unity method to detect COLLISION.
    // Use this to avoid allowing the Player to double jump- they should
    //      collide with an object with the Ground tag before being able to
    //      jump again.
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            _isGrounded = true;
        }
    }
}
