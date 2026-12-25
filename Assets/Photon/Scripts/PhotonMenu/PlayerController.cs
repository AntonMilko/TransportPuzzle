using UnityEngine;
using Photon.Pun;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerController : MonoBehaviour
{
    private Rigidbody2D _rigidbody;
    [SerializeField] private float _speed = 2f;
    [SerializeField] private float _jumpSpeed = 5f;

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
        if (!photonView.IsMine)
        {
            return;
        }

        if (Keyboard.current != null && Keyboard.current.pKey.wasPressedThisFrame)
        {
            photonView.RPC("Pause", RpcTarget.All);
        }

        if (!TimerDisplay.isRunning)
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

    [PunRPC]
    public void Pause()
    {
        if (photonView == null || !photonView.IsMine) return;

        TimerDisplay.isRunning = !TimerDisplay.isRunning;

        // Implement pause functionality here
        Debug.Log("Game Paused");
    }

    public void SetUp(string name, int colorNumber)
    {
        photonView.RPC("OnSetUp", RpcTarget.All, name, colorNumber);
    }

    [PunRPC]
    public void OnSetUp(string name, int colorNumber)
    {
        GetComponentInChildren<TMP_Text>().text = name;
        GetComponentInChildren<SpriteRenderer>().color = PlayerManager.PlayerColors[colorNumber];
        PlayerManager.colorNumbers.Remove(colorNumber);
    }
}