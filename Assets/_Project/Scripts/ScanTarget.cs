using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScanTarget : MonoBehaviour
{
    //场景里有一个玩家物体和一个目标物体，玩家面朝 transform.forward，
    //你要判断目标是否在玩家前方的一个扇形视野内。比如视野角度是 60°，意思是玩家正前方左右各 30° 都算“看见”。

    public Transform target;
    private float cosineAngle = 0;
    private Vector3 toTargetVector;
    private float cosineScanLine = 30;

    private void Start()
    {
        cosineScanLine = Mathf.Cos(cosineScanLine * Mathf.Deg2Rad);
    }

    private void Update()
    {
        Debug.DrawRay(transform.position, transform.TransformDirection(Vector3.forward) * 10, Color.blue);
        toTargetVector = target.position - transform.position;
        cosineAngle = Vector3.Dot(transform.TransformDirection(Vector3.forward).normalized, toTargetVector.normalized);
        if (cosineAngle >= cosineScanLine)
        {
            Debug.Log("已被检测到");
        }
    }

    private void OnGUI()
    {
        GUIStyle style = new GUIStyle();
        style.fontSize = 40;
        GUI.Label(new Rect(10, 10, 100, 100), $"{cosineAngle}", style);
    }
}