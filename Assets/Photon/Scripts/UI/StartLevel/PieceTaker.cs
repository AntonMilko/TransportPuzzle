using Photon.Pun;
using UnityEngine;

public class PieceTaker : MonoBehaviour
{
    public bool isPieceTaken => piece != null;
    [HideInInspector] public GameObject piece;
    [HideInInspector] private GameObject pieceHolder;
    public ToolTaker toolTaker;

    private PhotonView photonView;

    private void Start()
    {
        photonView = GetComponent<PhotonView>();
        pieceHolder = GameObject.Find("Spare Parts");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!photonView.IsMine)
            return;

        if (isPieceTaken)
            return;

        if (other.gameObject.tag == "Piece")
        {
            Debug.Log($"PieceTaker: piece collided {other.gameObject.name}");
            for(int i = 0; i < pieceHolder.transform.childCount; i++)
                if (pieceHolder.transform.GetChild(i) == other.transform)
                {
                    Debug.Log($"PieceTaker: piece selected {other.gameObject.name}");
                    photonView.RPC("TakePiece", RpcTarget.All, i);
                    return;
                }
        }
    }

    [PunRPC]
    public void TakePiece(int pieceN)
    {
        piece = pieceHolder.transform.GetChild(pieceN).gameObject;

        Debug.Log($"PieceTaker: IsPieceTaken is false, so setting piece to {piece.name}");

        if (piece.CompareTag("Piece"))
        {
            Debug.Log($"PieceTaker: Piece is set to {piece.name}");
            piece.transform.SetParent(transform);
            piece.transform.localPosition = Vector3.up * 0.5f;
            piece.transform.localRotation = Quaternion.identity;
        }
    }

    [PunRPC]
    public void DropPiece()
    {
        if (piece == null) return;

        piece.transform.SetParent(pieceHolder.transform);
        piece.transform.position = pieceHolder.transform.position;
        piece = null;
    }
}