using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IDragable 
{
    //TODO:这里应该用事件
    bool IsChoosing {get; set; }
    void StartDrag();
    void StopDrag();
}
