using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class CameraController : MonoBehaviour
{
    //似乎不大对，摄像机应该只负责射线检测，至于这个立方体怎么根据射线检测做什么东西，应该是立方体自己去弄
    //所以我只用在camera里面提供射线检测方法就好了，然后立方体去拿这个射线检测方法来判断自己有没有被射线检测？
    //dragcube在自己的Update里去判断鼠标有没有按下，如果按下了就调摄像机方法看看自己有没有被点到？这不太好
    //我觉得应该还是摄像机定一个委托，说鼠标被点击了，然后调用自己的事件函数，然后dragcube就知道奥，被点击了，我看看检测对象里有没有我？
    //如果有我的话，我就显示被选中。
    //然后camera还要去判断长按，如果长按也调用长按的事件函数，然后dragcube去看自己有没有被长按检测到，如果检测到了，看看自己是否被选中，
    //如果被选中了，那就跟着鼠标走，此时长按的事件函数也应该去传一个鼠标位置

    public Transform target;
    public Vector3 toCameraVector;
    public Vector3 cameraPosition;
    public static CameraController Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        toCameraVector = transform.position - target.position;
        cam = Camera.main;
    }

    private Camera cam;
    private Ray cameraRay;
    private RaycastHit[] hitInfo = new RaycastHit[10];
    private bool isDrag = false;
    public event UnityAction<RaycastHit[], int, bool> onRaycastHit;


    private void Update()
    {
        cameraRay = cam.ScreenPointToRay(Input.mousePosition);
        Debug.DrawRay(cameraRay.origin, cameraRay.direction * 100, Color.red);
        if (Input.GetMouseButtonDown(0))
        {
            infoCount = IsScanOneOBJByLayer(1 << LayerMask.NameToLayer("Dragable"));
            if (infoCount != 0)
            {
                onRaycastHit?.Invoke(hitInfo, infoCount, isDrag);
            }
        }


        if (Input.GetMouseButton(0))
        {
            if (IsDrag())
            {
                isDrag = true;
                infoCount = IsScanOneOBJByLayer(1 << LayerMask.NameToLayer("Ground") | 1 << LayerMask.NameToLayer("Dragable"));
                if (infoCount != 0)
                {
                    onRaycastHit?.Invoke(hitInfo, infoCount, isDrag);
                }
            }
        }

        if (Input.GetMouseButtonUp(0))
        {
            timer = 0f;
            infoCount = 0;
            isDrag = false;
            onRaycastHit?.Invoke(null, 0, isDrag);
        }
    }

    private int infoCount = 0;

    private int IsScanOneOBJByLayer(int layer)
    {
        infoCount = Physics.RaycastNonAlloc(cameraRay, hitInfo, 1000, layer);
        return infoCount;
    }


    private float timer = 0f;
    private float threshold = 0.05f;

    private bool IsDrag()
    {
        timer += Time.deltaTime;

        if (timer >= threshold)
        {
            return true;
        }

        return false;
    }


    /*摄像机追随*/
    private void LateUpdate()
    {
        cameraPosition = target.position + target.TransformVector(toCameraVector);
        transform.position = cameraPosition;
        transform.LookAt(target.TransformPoint(Vector3.forward * 10));
    }
}