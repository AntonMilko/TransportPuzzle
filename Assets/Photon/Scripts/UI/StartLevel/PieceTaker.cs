using Photon.Pun;
using UnityEngine;

public class PieceTaker : MonoBehaviourPun
{
    public bool isPieceTaken => piece != null;
    public GameObject piece;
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
}