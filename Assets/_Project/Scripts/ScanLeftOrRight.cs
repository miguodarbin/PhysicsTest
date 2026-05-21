using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScanLeftOrRight : MonoBehaviour
{
    public Transform target;
    private Vector3 toTargetVector;
    private Vector3 normalVector;
    private string result = "";

    //a × b = |a| |b| sinθ · n
    //其中n代表的是ab向量所组成面的法向量的正负
    private void Update()
    {
        Debug.DrawRay(transform.position, transform.TransformDirection(Vector3.forward) * 10, Color.blue);
        toTargetVector = target.position - transform.position;
        normalVector = Vector3.Cross(transform.TransformDirection(Vector3.forward), toTargetVector);
        if (normalVector.y > 0)
        {
            result = "右边";
        }
        else if (normalVector.y < 0)
        {
            result = "左边";
        }
        else
        {
            result = "中间";
        }
    }

    private void OnGUI()
    {
        GUIStyle style = new GUIStyle();
        style.fontSize = 40;
        GUI.Label(new Rect(10, 10, 100, 100), result, style);
    }
}