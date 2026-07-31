using UnityEngine;
using UnityEngine.UI; // Required for UI elements
using Photon.Pun;     // Required for PUN
using Photon.Realtime;
using System; // Required for PUN callbacks

/// <summary>
/// Handles movement input and sensitivity for a 2D networked object.
/// Designed to be generic without requiring specific Player/Camera references.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class SensitivityController : MonoBehaviourPunCallbacks
{
    [Header("UI References")]
    [SerializeField]
    private Slider brightnessSlider;

    [Header("Sensitivity Settings")]
    [SerializeField]
    private float maxSensitivity = 1.0f;
    [SerializeField]
    private float minSensitivity = 0.1f;
    [SerializeField]
    private float transitionSpeed = 0.5f;
    [SerializeField]
    private float transitionDelay = 0.1f;
    [SerializeField]
    private float transitionTime = 0.5f;

    [Header("Settings")]
    [SerializeField]
    private bool syncOverNetwork = false;

    public SensitivityController(bool syncOverNetwork)
    {
        this.SyncOverNetwork = syncOverNetwork;
    }

    // Internal variables
    private Rigidbody2D rb;
    private Vector2 moveInput;
    private Vector3 networkPosition;
    private Quaternion networkRotation;

    public bool SyncOverNetwork { get => syncOverNetwork; set => syncOverNetwork = value; }
    public float MaxSensitivity { get => maxSensitivity; set => maxSensitivity = value; }
    public float MinSensitivity { get => minSensitivity; set => minSensitivity = value; }
    public float TransitionSpeed { get => transitionSpeed; set => transitionSpeed = value; }
    public float TransitionDelay { get => transitionDelay; set => transitionDelay = value; }
    public float TransitionTime { get => transitionTime; set => transitionTime = value; }

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (photonView.IsMine)
        {
            ProcessInput();
        }
        else
        {
            // Interpolate position for remote players to smooth movement
            transform.position = Vector3.Lerp(transform.position, networkPosition, Time.deltaTime * 10);
            transform.rotation = Quaternion.Lerp(transform.rotation, networkRotation, Time.deltaTime * 10);
        }
    }

    void FixedUpdate()
    {
        if (photonView.IsMine)
        {
            // Rotate to face movement direction
            if (moveInput != Vector2.zero)
            {
                float angle = Mathf.Atan2(moveInput.y, moveInput.x) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
            }
        }
    }

    void ProcessInput()
    {
        moveInput = Vector2.zero;

        // --- MOUSE INPUT ---
        // We assume movement is controlled by holding a mouse button (e.g., Right Click)
        if (Input.GetMouseButton(1))
        {
            // Use Camera.main automatically (No reference needed)
            if (Camera.main != null)
            {
                Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                mouseWorldPosition.z = 0f; // Ensure Z is 0 for 2D

                Vector3 direction = (mouseWorldPosition - transform.position).normalized;
            }
        }
        // --- JOYSTICK / KEYBOARD INPUT ---
        else
        {
            // Get raw axis input (WASD, Arrows, or Controller Stick)
            float horizontal = Input.GetAxis("Horizontal");
            float vertical = Input.GetAxis("Vertical");
        }

        // Clamp magnitude to ensure consistent speed
        if (moveInput.magnitude > 1f)
        {
            moveInput = moveInput.normalized;
        }
    }

    // --- PUBLIC METHODS FOR UI ADJUSTMENT ---

    // --- PUN NETWORK SYNC ---
    public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
    {
        if (stream.IsWriting)
        {
            // Send data
            stream.SendNext(transform.position);
            stream.SendNext(transform.rotation);
        }
        else
        {
            // Receive data
            networkPosition = (Vector3)stream.ReceiveNext();
            networkRotation = (Quaternion)stream.ReceiveNext();
        }
    }
}