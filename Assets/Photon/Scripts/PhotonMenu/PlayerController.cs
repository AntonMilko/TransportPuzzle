using UnityEngine;
using Photon.Pun;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private Rigidbody2D _rigidbody;
    [SerializeField] private float _speed = 2f;
    [SerializeField] private float _jumpSpeed = 5f;
    private bool isPaused;

    private PhotonView photonView;
    private InputAction _horizontalAction;

    private void Awake()
    {
        photonView = GetComponent<PhotonView>();
        _rigidbody = GetComponent<Rigidbody2D>();

        _horizontalAction = new InputAction("Horizontal", InputActionType.Value);

        _horizontalAction.AddCompositeBinding("Axis")
            .With("Negative", "<Keyboard>/a")
            .With("Positive", "<Keyboard>/d")
            .With("Negative", "<Keyboard>/leftArrow")
            .With("Positive", "<Keyboard>/rightArrow");
    }

    private void Update()
    {

        if (Keyboard.current != null && Keyboard.current.pKey.wasPressedThisFrame)
        {
            Pause();
        }

        if (isPaused)
        {
            return;
        }

        float horizontal = 0;

        if (Keyboard.current.dKey.isPressed)
        {
            horizontal = 1;
        }

        if (Keyboard.current.aKey.isPressed)
        {
            horizontal = -1;
        }
        
        if (Keyboard.current != null && horizontal != 0)
        {
            Move(horizontal);
        }

        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame && Mathf.Abs(_rigidbody.linearVelocity.y) < 0.01f)
        {
            Jump();
        }
    }

    private void Move(float move)
    {
        Vector2 velocity = _rigidbody.linearVelocity;
        velocity.x = move * _speed;
        _rigidbody.linearVelocity = velocity;
    }

    private void Jump()
    {
        _rigidbody.linearVelocity += new Vector2(0, _jumpSpeed);
    }

    private void Pause()
    {
        if (photonView == null || !photonView.IsMine) return;

        isPaused = !isPaused;

        // Implement pause functionality here
        Debug.Log("Game Paused");
    }
}
