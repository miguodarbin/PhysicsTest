using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DragCube : MonoBehaviour
{
    private bool isChoosing = false;
    public Material normalMaterial;
    public Material selectedMaterial;
    public MeshRenderer meshRenderer;

    public bool IsChoosing
    {
        get { return isChoosing; }
        set
        {
            isChoosing = value;
            if (isChoosing)
            {
                meshRenderer.material = selectedMaterial;
            }
            else
            {
                meshRenderer.material = normalMaterial;
            }
        }
    }

    /*订阅*/
    private void OnEnable()
    {
        StartCoroutine(DelaySubscribe());
    }

    private void OnDisable()
    {
        CameraController.Instance.onRaycastHit -= OnRaycastHit;
    }

    private void Subscribe()
    {
        CameraController.Instance.onRaycastHit += OnRaycastHit;
    }

    IEnumerator DelaySubscribe()
    {
        while (CameraController.Instance == null)
        {
            yield return null;
        }

        Subscribe();
    }


    /*检测选中*/

    RaycastHit hitInfo;
    public Collider ground;
    bool cubeDrag = false;
    private Vector3 toCubeOffset = Vector3.zero;

    private void OnRaycastHit(RaycastHit[] inHitInfo, int inInfoCount, bool inIsDrag)
    {
        //通过回调函数判断是否选中
        JudeChoose(inHitInfo, inInfoCount);


        //通过回调函数判断是否满足拖动
        JudgeDrag(inHitInfo, inInfoCount, inIsDrag);
    }

    //强制停止，我来思考一下应该怎么做，首先这里是OnRaycastHit接收到了选中，这个函数是要做到必须点到Cube才能出发的
    //所以说我这边要的条件是这样的：不仅是在cube内，还能检测到鼠标和地面的撞击信息，所以最好还是来两个事件吧
    //一个事件是点到cube了，另外一个事件是开始拖动了
    //然后我在哪里用呢？其实这也不对，我应该要定义一个状态就是鼠标一定要是在cube内，我才能做拖拽检测
    //现在问题就是我没有办法去任何时间确定鼠标有没有在cube内，
    //那么也就是说我要在拖动的回调函数这里判断，鼠标在不在我身上，怎么判断 啊？判断这个点在不在cube范围呢？感觉不太好
    //看来只能检测两层了。。。然后在回调函数里拿到两个碰撞信息，根据碰撞信息来看要不要用地面的碰撞信息


    private void JudeChoose(RaycastHit[] inHitInfo, int inInfoCount)
    {
        if (isChoosing)
        {
            return;
        }

        for (int i = 0; i < inInfoCount; i++)
        {
            if (inHitInfo[i].collider.gameObject == gameObject)
            {
                IsChoosing = true;
            }
        }
    }

    private void JudgeDrag(RaycastHit[] inHitInfo, int inInfoCount, bool inIsDrag)
    {
        int condition = 0;
        for (int i = 0; i < inInfoCount; i++)
        {
            if (inHitInfo[i].collider.gameObject == gameObject)
            {
                condition++;
            }

            if (inHitInfo[i].collider == ground)
            {
                hitInfo = inHitInfo[i];
                condition++;
            }
        }

        if (condition == 2)
        {
            if (toCubeOffset == Vector3.zero)
            {
                toCubeOffset = this.transform.parent.transform.position - hitInfo.point;
            }

            cubeDrag = true;
        }

        if (inIsDrag == false)
        {
            cubeDrag = false;
            toCubeOffset = Vector3.zero;
        }
    }

    private void JudgeCancelDrag()
    {
        if (IsChoosing == false)
        {
            return;
        }

        if (Input.GetMouseButtonDown(1))
        {
            IsChoosing = false;
        }
    }

    private void Update()
    {
        JudgeCancelDrag();
        
        /*判断拖动*/
        if (cubeDrag == true)
        {
            this.transform.parent.transform.position = hitInfo.point + toCubeOffset;
        }
    }

    
}