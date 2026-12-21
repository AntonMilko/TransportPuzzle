using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ToolTaker : MonoBehaviour
{
    public bool isToolTaken => tool != null;
    public GameObject tool;
    private GameObject toolHolder;

    private void Start()
    {
        toolHolder = GameObject.Find("Tools Object");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log($"ToolTaker: OnTriggerEnter2D with {other.gameObject.name}");
        
        if (isToolTaken) return;

        if (other.CompareTag("Tool"))
        {
            tool = other.gameObject;

            tool.transform.SetParent(transform);
            tool.transform.localPosition = Vector3.up * 0.5f;
            tool.transform.localRotation = Quaternion.identity;
        }
    }

    public void DropTool()
    {
        if (tool == null) return;

        tool.transform.SetParent(toolHolder.transform);
        tool.transform.position = toolHolder.transform.position;
        tool = null;
    }
}
