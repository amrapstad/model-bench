using UnityEngine;

/// <summary>Moves the player with forces so it slides and collides properly, and drives the animator.</summary>
[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveForce = 40f;
    [SerializeField] private float maxSpeed = 6f;
    [SerializeField] private float jumpImpulse = 7f;
    [SerializeField] private float groundCheckDistance = 0.2f;
    [SerializeField] private LayerMask groundLayers;

    private Rigidbody _body;
    private Vector3 _input;
    private bool _jumpQueued;
    private bool _grounded;

    public bool IsGrounded => _grounded;

    private void Awake()
    {
        _body = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        _input = new Vector3(Input.GetAxis("Horizontal"), 0f, Input.GetAxis("Vertical"));
        if (_input.sqrMagnitude > 1f)
        {
            _input = _input.normalized;
        }
        if (Input.GetButtonDown("Jump") && _grounded)
        {
            _jumpQueued = true;
        }

        _body.AddForce(_input * moveForce, ForceMode.Force);
        ClampHorizontalSpeed();

        Animator animator = GetComponent<Animator>();
        animator.SetFloat("Speed", HorizontalSpeed());
        animator.SetBool("Grounded", _grounded);
    }

    private void FixedUpdate()
    {
        _grounded = Physics.Raycast(transform.position, Vector3.down, groundCheckDistance + 0.5f, groundLayers);
        if (_jumpQueued)
        {
            _body.AddForce(Vector3.up * jumpImpulse, ForceMode.Impulse);
            _jumpQueued = false;
        }
    }

    private void ClampHorizontalSpeed()
    {
        Vector3 v = _body.velocity;
        Vector3 flat = new Vector3(v.x, 0f, v.z);
        if (flat.magnitude > maxSpeed)
        {
            flat = flat.normalized * maxSpeed;
            _body.velocity = new Vector3(flat.x, v.y, flat.z);
        }
    }

    private float HorizontalSpeed()
    {
        Vector3 v = _body.velocity;
        return new Vector3(v.x, 0f, v.z).magnitude;
    }

    private void OnDisable()
    {
        _input = Vector3.zero;
        _jumpQueued = false;
    }
}
