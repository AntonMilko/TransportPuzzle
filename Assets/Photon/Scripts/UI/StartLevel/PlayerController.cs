using UnityEngine;
using Photon.Pun;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _rigidbody;
    [SerializeField] private float _speed = 2f;
    [SerializeField] private float _jumpSpeed = 5f;

    private PhotonView photonView;

    private void Awake()
    {
        photonView = GetComponent<PhotonView>();

        if (_rigidbody == null)
            _rigidbody = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (photonView == null || !photonView.IsMine) return;
        if (_rigidbody == null)
        {
            Debug.LogError("❌ Rigidbody2D is missing from player!");
            return;
        }

        float horizontal = Input.GetAxisRaw("Horizontal");
        if (horizontal != 0f)
        {
            Move(horizontal);
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Jump();
        }
    }

    private void Move(float horizontal)
    {
        Vector2 velocity = _rigidbody.linearVelocity;
        velocity.x = horizontal * _speed;
        _rigidbody.linearVelocity = velocity;
    }

    private void Jump()
    {
        _rigidbody.linearVelocity += new Vector2(0, _jumpSpeed);
    }
}
