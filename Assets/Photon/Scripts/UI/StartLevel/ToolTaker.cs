using UnityEngine;
using Photon.Pun;

public class ToolTaker : MonoBehaviour
{
    [HideInInspector] public bool isToolTaken => tool != null;
    [HideInInspector] public GameObject tool;
    [HideInInspector] private GameObject toolHolder;

    private void Start()
    {
        toolHolder = GameObject.Find("Tools Object");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log($"ToolTaker: OnTriggerEnter2D with {other.gameObject.name}");
        
        if (isToolTaken) return;

        Debug.Log($"ToolTaker: IsToolTaken is false, so setting tool to {other.gameObject.name}");

        if (other.CompareTag("Tool"))
        {
            tool = other.gameObject;

            Debug.Log($"ToolTaker: Tool is set to {other.gameObject.name}");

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
