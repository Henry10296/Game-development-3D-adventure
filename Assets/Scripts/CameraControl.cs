using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public enum CameraMode
{ 
    Free,           //自由模式
    ThirdPerson,    //第三人称模式
}

public class CameraControl : MonoBehaviour
{
    [Header("相机模式")]
    public CameraMode cameraMode = CameraMode.Free;
    [Header("玩家对象")]
    public Transform player = null;
    [Header("移动速度")]
    public float moveSpeed = 1.2f;
    [Header("旋转速度")]
    public float rotateSpeed = 45f;
    [Header("最小高度")]
    public float minHeight = 0.1f;
    [Header("最大高度")]
    public float maxHeight = 100f;
    [Header("地图中心")]
    public Vector3 mapCenter = Vector3.zero;
    [Header("最大距离")]
    public float maxDistance = 3000f;
    [Header("最小角度")]
    public float minAngleX = -60f;
    [Header("最大角度")]
    public float maxAngleX = 88f;

	

    //控制变量
    private Vector3 viewPos_0;         //鼠标左键初始坐标
    private Vector3 viewPos_1;         //鼠标右键初始坐标

    private Vector3 startCameraPos;           //相机初始位置
    private Vector3 targetCameraPos;          //相机目标位置

    private Vector2 startCameraEuler;         //初始角度
    private Vector2 targetCameraEuler;        //目标角度

    private float targetArmLength;            //目标臂长

    //相机控制
    private Camera mainCamera;
    private float screenAdapter = 1f;           //屏幕长度比

    private bool canMove = true;
    private bool canRotate = true;
    private bool canZoom = true;

	//相机操作有效性判断
	private bool isClickUI = false;


    void Awake()
    {
        mainCamera = Camera.main;
        screenAdapter = Screen.width / (float)Screen.height;
        targetCameraPos = transform.position;
        targetCameraEuler = transform.eulerAngles;
        targetArmLength = mainCamera.transform.localPosition.z;
    }

    void Update()
    {
        //操作有效性判断
        if (EventSystem.current != null)
        {
            if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1) || Input.GetMouseButtonDown(2))
            {
                //isClickUI = EventSystem.current.IsPointerOverGameObject();
            }
            if (Input.GetMouseButtonUp(0) || Input.GetMouseButtonUp(1) || Input.GetMouseButtonUp(2))
            {
                isClickUI = false;
            }
        }
        //相机控制
        if (!isClickUI)
        {
            if (cameraMode == CameraMode.Free)
            {
                CameraFree();
            }
            else if (cameraMode == CameraMode.ThirdPerson)
            {
                CameraThirdPerson();
            }
        }
    }


    //自由模式相机运动
    void CameraFree()
    {
        //平移控制
        if (canMove)
        {
            if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(2))
            {
                viewPos_0 = mainCamera.ScreenToViewportPoint(Input.mousePosition);
                startCameraPos = transform.position;
                startCameraEuler = transform.eulerAngles;
            }
            if (Input.GetMouseButton(0) || Input.GetMouseButton(2))
            {
                Vector3 dis = mainCamera.ScreenToViewportPoint(Input.mousePosition) - viewPos_0;
                dis = dis * GetMoveSpeed();
                dis = new Vector3(-dis.x * screenAdapter, 0f, -dis.y);
                dis = Quaternion.AngleAxis(transform.eulerAngles.y, Vector3.up) * dis;
                targetCameraPos = startCameraPos + dis;
            }
        }

        //旋转控制
        if (canRotate)
        {
            if (Input.GetMouseButtonDown(1))
            {
                viewPos_1 = mainCamera.ScreenToViewportPoint(Input.mousePosition);
                startCameraPos = transform.position;
                startCameraEuler = transform.eulerAngles;
            }
            if (Input.GetMouseButton(1))
            {
                Vector2 angle = (mainCamera.ScreenToViewportPoint(Input.mousePosition) - viewPos_1) * rotateSpeed;
                angle = new Vector3(-angle.y, angle.x * screenAdapter);
                targetCameraEuler = startCameraEuler + angle;
            }
        }
        
        //缩进控制
        if (canZoom && Input.mouseScrollDelta != Vector2.zero)
        {
            float moveSpeed = GetMoveSpeed() * 0.2f;
            targetCameraPos += transform.forward * moveSpeed * Input.mouseScrollDelta.y;
        }


        //相机运动
        LimitFreeCamera();
        //控制相机运动
        if ((canMove || canZoom) && Vector3.Distance(transform.position, targetCameraPos) > 0.1f)
        {
            transform.position = Vector3.Lerp(transform.position, targetCameraPos, 5f * Time.deltaTime);
        }
        //控制相机旋转
        if (canZoom && Quaternion.Angle(transform.rotation, Quaternion.Euler(targetCameraEuler)) > 0.1f)
        {
            transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(targetCameraEuler), 5f * Time.deltaTime);
        }
    }

    //第三人称相机控制
    void CameraThirdPerson()
    {
        if (player == null)
        {
            return;
        }
        //平移控制
        if (canMove && Vector3.Distance(transform.position, player.position) > 0.1f)
        {
            transform.position = Vector3.Lerp(transform.position, player.position, 5f * Time.deltaTime);
        }
        //旋转控制
        if (canRotate)
        {
            if (Input.GetMouseButtonDown(0))
            {
                viewPos_1 = mainCamera.ScreenToViewportPoint(Input.mousePosition);
                startCameraEuler = transform.eulerAngles;
            }
            if (Input.GetMouseButton(0))
            {
                Vector2 angle = (mainCamera.ScreenToViewportPoint(Input.mousePosition) - viewPos_1) * rotateSpeed;
                angle = new Vector3(-angle.y, angle.x * screenAdapter);
                targetCameraEuler = startCameraEuler + angle;
                targetCameraEuler.x = Mathf.Clamp(targetCameraEuler.x, 5f, maxAngleX);
            }
            if (Quaternion.Angle(transform.rotation, Quaternion.Euler(targetCameraEuler)) > 0.1f)
            {
                transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(targetCameraEuler), 5f * Time.deltaTime);
            }
        }
        //缩进控制
        if (canZoom)
        {
            if (Input.mouseScrollDelta != Vector2.zero)
            {
                float moveSpeed = GetMoveSpeed() * 0.1f;
                targetArmLength += moveSpeed * Input.mouseScrollDelta.y;
                targetArmLength = Mathf.Clamp(targetArmLength, -300f, -10f);
            }
            if (Mathf.Abs(mainCamera.transform.localPosition.z - targetArmLength) > 0.1f)
            {
                mainCamera.transform.localPosition = Vector3.Lerp(mainCamera.transform.localPosition, new Vector3(0f, 0f, targetArmLength), 5f * Time.deltaTime);
            }
        }
    }
	

    //获取相机移动速度
    float GetMoveSpeed()
    {
        float highDis = (transform.position.y - minHeight);
        float speed = moveSpeed + moveSpeed * highDis;
        if (cameraMode == CameraMode.ThirdPerson)
        {
            speed = moveSpeed - moveSpeed * targetArmLength;
        }
        return speed;
    }

    //限制相机位置，角度
    void LimitFreeCamera()
    {
        //位置限制
        targetCameraPos.y = Mathf.Clamp(targetCameraPos.y, minHeight, maxHeight);
        float dis = Vector3.Distance(targetCameraPos, mapCenter);
        if (dis > maxDistance)
        {
            Vector3 dir = (targetCameraPos - mapCenter).normalized;
            targetCameraPos = mapCenter + dir * maxDistance;
        }
        //角度限制
        if (targetCameraEuler.x > 180) { targetCameraEuler.x -= 360f; }
        if (targetCameraEuler.x < -180) { targetCameraEuler.x += 360; }
        if (targetCameraEuler.y > 180) { targetCameraEuler.y -= 360f; }
        if (targetCameraEuler.y < -180) { targetCameraEuler.y += 360; }
        targetCameraEuler.x = Mathf.Clamp(targetCameraEuler.x, minAngleX, maxAngleX);
    }

   
}
