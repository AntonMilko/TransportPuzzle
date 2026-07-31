using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ToolTaker : MonoBehaviour
{
    public bool isToolTaken = false;
    public GameObject tool;

    private void Update()
    {
        // Авто-сброс, если потерян
        if (tool == null)
        {
            isToolTaken = false;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // Не берём, если уже есть
        if (isToolTaken) return;

        // Только объекты с тегом Tool
        if (other.CompareTag("Tool"))
        {
            tool = other.gameObject;
            if (tool == null) return;

            isToolTaken = true;

            // Перемещаем инструмент к игроку
            tool.transform.SetParent(this.transform);
            tool.transform.localPosition = Vector3.up * 0.5f; // над головой
            tool.transform.localRotation = Quaternion.identity;

            Rigidbody rb = tool.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.isKinematic = true;
            }
        }
    }
    public void DropTool()
    {
        if (tool == null) return;

        Rigidbody rb = tool.GetComponent<Rigidbody>();
        if (rb != null) rb.isKinematic = false;

        tool.transform.SetParent(null);
        tool = null;
        isToolTaken = false;
    }
    //public void DropTool()
    //{
    //    if (tool == null) return;

    //    // Освобождаем инструмент
    //    tool.transform.SetParent(null);
    //    tool.GetComponent<Rigidbody>().isKinematic = false;
    //    tool = null;
    //    isToolTaken = false;
    //}
}
