using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DragCube : MonoBehaviour, IDragable
{
    private bool isChoosing = false;

    public bool IsChoosing
    {
        get { return isChoosing; }
        set { isChoosing = value; }
    }

    public void StartDrag()
    {
        throw new System.NotImplementedException();
    }

    public void StopDrag()
    {
        throw new System.NotImplementedException();
    }
}