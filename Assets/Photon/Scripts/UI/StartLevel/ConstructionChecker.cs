using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

public class ConstructionChecker : MonoBehaviourPun
{
    private SpriteRenderer spriteRenderer;
    private ConstructionProgress constructionProgress;

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        constructionProgress = GetComponentInParent<ConstructionProgress>();
        Transparency(spriteRenderer, 0.5f);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Piece")) return;

        SpriteRenderer pieceRenderer = collision.GetComponent<SpriteRenderer>();
        if (spriteRenderer.sprite.name != pieceRenderer.sprite.name) return;

        PieceTaker pieceTaker = collision.GetComponentInParent<PieceTaker>();
        ToolTaker toolTaker = pieceTaker.toolTaker;
        pieceTaker.piece = null;

        // Всё совпадает — установка
        Transparency(spriteRenderer, 1f);

        PhotonView pieceView = collision.GetComponent<PhotonView>();
        if (pieceView != null)
        {
            PhotonNetwork.Destroy(collision.gameObject);
        }

        if (PhotonNetwork.IsMasterClient)
        {
            constructionProgress.AddPart();
        }

        // 💡 Сброс ссылки на tool у игрока (разрешает взять следующий)
        toolTaker.DropTool();

        // 💡 Сброс ссылки на spare part у игрока (разрешает взять следующий)
        pieceTaker.DropPiece();
    }

    void Transparency(SpriteRenderer sr, float alpha)
    {
        Color color = sr.color;
        color.a = alpha;
        sr.color = color;
    }
}