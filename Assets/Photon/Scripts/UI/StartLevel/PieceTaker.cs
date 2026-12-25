using Photon.Pun;
using UnityEngine;

public class PieceTaker : MonoBehaviourPun
{
    public bool isPieceTaken => piece != null;
    [HideInInspector] public GameObject piece;
    [HideInInspector] private GameObject pieceHolder;
    public ToolTaker toolTaker;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Piece") && !isPieceTaken && toolTaker.isToolTaken)
        {
            piece = collision.gameObject;

            piece.transform.SetParent(transform);
            piece.transform.localPosition = Vector3.zero;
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