using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

public class ConstructionChecker : MonoBehaviourPun
{
    private SpriteRenderer spriteRenderer;
    private GameObject toolForInst;

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        Transparency(spriteRenderer, 0.5f);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Piece")) return;

        SpriteRenderer pieceRenderer = collision.GetComponent<SpriteRenderer>();
        if (pieceRenderer == null) return;

        if (spriteRenderer.sprite == null || pieceRenderer.sprite == null) return;
        if (spriteRenderer.sprite.name != pieceRenderer.sprite.name) return;

        Transform parent = collision.transform.parent;
        if (parent == null || parent.parent == null) return;

        ToolTaker toolTaker = parent.parent.GetComponentInChildren<ToolTaker>();
        if (toolTaker == null)
        {
            Debug.Log("⛔ ToolTaker not found — can't install puzzle");
            return;
        }

        GameObject toolInHand = toolTaker.tool;

        // 💥 Новое: запрет без инструмента
        if (toolInHand == null)
        {
            Debug.Log("⛔ You must hold a tool to install this piece!");
            return;
        }

        if (toolForInst != null && toolInHand != toolForInst)
        {
            Debug.Log("⛔ Wrong tool! You need: " + toolForInst.name);
            return;
        }

        // Всё совпадает — установка
        Transparency(spriteRenderer, 1f);

        PhotonView pieceView = collision.GetComponent<PhotonView>();
        if (pieceView != null && pieceView.IsMine)
        {
            PhotonNetwork.Destroy(collision.gameObject);
        }

        GameObject toolHolder = GameObject.Find("Tools Object");
        if (toolHolder != null)
        {
            toolInHand.transform.SetParent(toolHolder.transform);
            toolInHand.transform.position = toolHolder.transform.position;
        }

        if (PhotonNetwork.IsMasterClient)
        {
            ConstructionProgress.Instance("ReportPieceInstalled", RpcTarget.AllBuffered);
        }

        // 💡 Сброс ссылки на tool у игрока (разрешает взять следующий)
        toolTaker.DropTool();
    }


    void Transparency(SpriteRenderer sr, float alpha)
    {
        if (sr == null) return;

        Color color = sr.color;
        color.a = alpha;
        sr.color = color;
    }
}
