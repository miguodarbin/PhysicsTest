using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestLine : MonoBehaviour
{
    public Material material;
    public Camera mainCamera;

    private void Start()
    {
        //DrawCircleLogic(new Vector3(10, 0, 0), 10, NewRender());

        StartCoroutine(DrawMouseLocus());
    }

    public bool DrawMouse = true;

    IEnumerator DrawMouseLocus()
    {
        while (DrawMouse)
        {
            if (Input.GetMouseButton(0))
            {
                DrawMouseLocusLogic(drawMouseLineRenderer);
            }

            yield return new WaitForSeconds(0.05f);
        }
    }

    LineRenderer drawMouseLineRenderer;

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            drawMouseLineRenderer = NewRender();
        }

        // if (Input.GetMouseButton(0))
        // {
        //     DrawMouseLocusLogic(drawMouseLineRenderer);
        // }
    }


    private Vector3 inputMousePosition;
    private int mousePointCount = 0;

    private void DrawMouseLocusLogic(LineRenderer inLineRenderer)
    {
        inputMousePosition = Input.mousePosition;
        inputMousePosition.z = Mathf.Abs(mainCamera.transform.position.z);
        inputMousePosition = mainCamera.ScreenToWorldPoint(inputMousePosition);
        mousePointCount++;
        inLineRenderer.positionCount = mousePointCount;
        inLineRenderer.SetPosition(mousePointCount - 1, inputMousePosition);
    }


    private void DrawCircleLogic(Vector3 inCenter, float inRadius, LineRenderer inLineRenderer)
    {
        Vector3 circleVector = new Vector3(0, inRadius, 0);
        Quaternion rotation;
        int pointCount = 180;
        int pointIndex = 0;
        float degreeOffset;

        degreeOffset = 360f / pointCount;
        while (pointIndex <= pointCount)
        {
            rotation = Quaternion.AngleAxis(degreeOffset, Vector3.forward);
            circleVector = rotation * circleVector;

            inLineRenderer.positionCount = pointIndex + 1;
            inLineRenderer.SetPosition(pointIndex, circleVector);

            pointIndex++;
        }

        inLineRenderer.transform.position = inCenter;
    }

    private LineRenderer NewRender()
    {
        GameObject drawMouse;
        drawMouse = new GameObject("LineRenderer");
        LineRenderer drawMouseLineRenderer = drawMouse.AddComponent<LineRenderer>();
        drawMouseLineRenderer.material = material;
        drawMouseLineRenderer.loop = false;
        drawMouseLineRenderer.startColor = Color.blue;
        drawMouseLineRenderer.endColor = Color.red;
        drawMouseLineRenderer.startWidth = 0.1f;
        drawMouseLineRenderer.endWidth = 0.1f;
        drawMouseLineRenderer.useWorldSpace = false;
        mousePointCount = 0;
        return drawMouseLineRenderer;
    }
}