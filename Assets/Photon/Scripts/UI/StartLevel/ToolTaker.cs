using UnityEngine;
using Photon.Pun;

public class ToolTaker : MonoBehaviour
{
    [HideInInspector] public bool isToolTaken => tool != null;
    [HideInInspector] public GameObject tool;
    [HideInInspector] private GameObject toolHolder;

    private PhotonView photonView;

    private void Start()
    {
        photonView = GetComponent<PhotonView>();
        toolHolder = GameObject.Find("Tools Object");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!photonView.IsMine)
            return;

        if (isToolTaken)
            return;

        if (other.transform.parent == toolHolder)
        {
            Debug.Log($"ToolTaker: tool collided {other.gameObject.name}");
            for(int i = 0; i < toolHolder.transform.childCount; i++)
                if (toolHolder.transform.GetChild(i) == other.transform)
                {
                    Debug.Log($"ToolTaker: tool selected {other.gameObject.name}");
                    photonView.RPC("TakeTool", RpcTarget.All, i);
                    return;
                }
        }
    }

    [PunRPC]
    public void TakeTool(int toolN)
    {
        GameObject tool = toolHolder.transform.GetChild(toolN).gameObject;

        Debug.Log($"ToolTaker: IsToolTaken is false, so setting tool to {tool.name}");

        if (tool.CompareTag("Tool"))
        {
            Debug.Log($"ToolTaker: Tool is set to {tool.name}");

            tool.transform.SetParent(transform);
            tool.transform.localPosition = Vector3.up * 0.5f;
            tool.transform.localRotation = Quaternion.identity;
        }
    }

    [PunRPC]
    public void DropTool()
    {
        if (tool == null) return;

        tool.transform.SetParent(toolHolder.transform);
        tool.transform.position = toolHolder.transform.position;
        tool = null;
    }
}