using Photon.Pun;
using UnityEngine;

public class PieceTaker : MonoBehaviourPun
{
    private bool isPieceTaken = false;
    private GameObject piece;

    private void Update()
    {
        if (!photonView.IsMine) return;

        if (piece == null)
        {
            isPieceTaken = false;
        }
    }

    [System.Obsolete]
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!photonView.IsMine) return;

        if (collision.CompareTag("Piece") && !isPieceTaken)
        {
            piece = collision.gameObject;
            isPieceTaken = true;

            piece.transform.SetParent(transform);
            piece.transform.localPosition = Vector3.zero;

            Rigidbody2D rb = piece.GetComponent<Rigidbody2D>();
            rb.isKinematic = true;
        }
    }
    

}
