
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private GameObject _kickLeft;
    [SerializeField] private GameObject _kickRight;
    [SerializeField] private GameController _gameController;

    private Collider2D _collider;
    private Rigidbody2D _rigidbody;
    private Animator _animator;
    private SpriteRenderer _spriteRenderer;

    [SerializeField] private float _speed;
    [SerializeField] private float _jump;
    [SerializeField] private float _kickCooldown;

    private bool _facingLeft;
    private bool _isGrounded = true;
    private float _kickTime;

    // ------------------------------------------------------------------------
    private void Start()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _collider = GetComponent<Collider2D>();
    }

    // ------------------------------------------------------------------------
    private void Update()
    {
        // Detect input to move player left/right
        _rigidbody.linearVelocity = new Vector2(
            Input.GetAxis("Horizontal") * _speed,
            _rigidbody.linearVelocity.y
        );

        // Detect input to jump
        if (_rigidbody.linearVelocity.y < -0.05f || _rigidbody.linearVelocity.y > 0.05f)
        {
            _isGrounded = false;
        }
        if ((Input.GetKeyDown(KeyCode.W) ||
             Input.GetKeyDown(KeyCode.UpArrow)) && _isGrounded)
        {
            _isGrounded = false;

            _rigidbody.linearVelocity = new Vector2(
                _rigidbody.linearVelocity.x,
                _jump
            );
        }

        // Change character facing
        if (Input.GetAxis("Horizontal") < 0 && !_facingLeft)
        {
            _spriteRenderer.flipX = true;
            _facingLeft = true;
        }
        else if (Input.GetAxis("Horizontal") > 0 && _facingLeft)
        {
            _spriteRenderer.flipX = false;
            _facingLeft = false;
        }

        // Detect input to kick
        _kickTime -= Time.deltaTime;

        if (Input.GetKey(KeyCode.Space) && _kickTime <= 0.0f)
        {
            Kick();
        }

        // Set animation state parameters
        _animator.SetBool("walking", _rigidbody.linearVelocity.x != 0.0f && _isGrounded);
        _animator.SetBool("jumping", !_isGrounded);

        // Allow the player to pass through platforms
        if (_rigidbody.linearVelocity.y > 0)
        {
            _collider.enabled = false;
        }
        else
        {
            _collider.enabled = true;
        }

        // Set animation state parameters
        _animator.SetBool("walking", _rigidbody.linearVelocity.x != 0.0f);
        _animator.SetBool("jumping", !_isGrounded);
    }

    // ------------------------------------------------------------------------
    private void Kick()
    {
        _kickTime = _kickCooldown;
        //Debug.Log("Kick!");
        // Set animation parameter
        _animator.SetTrigger("kicking");

        // Either activate left or right kick based on character facing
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
    private void OnCollisionEnter2D(Collision2D collision)
{
    if (collision.gameObject.tag.Equals("ground") &&
        _rigidbody.linearVelocity.y <= 0.05f)
    {
        _isGrounded = true;
    }
}
}
