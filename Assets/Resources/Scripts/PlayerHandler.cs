using System;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

public enum ControlMode { KeyBoard, Mouse, Touch }
public class PlayerHandler : MonoBehaviour
{
    public ControlMode controlMode;
    public float moveSpeed, rotSpeed;
    public Vector3 moveDir;

    [Header("MouseControl")]
    public Vector3 mouseDelta;
    public Vector3 startMousePos;

    [Header("TouchControl")]
    public Vector3 touchDelta;
    public Vector2 startTouchPos;
    void Start()
    {

    }

    void Update()
    {
        UpdateMovement();
    }

    private void UpdateMovement()
    {
        moveDir = GetMoveDirByControl(controlMode);
        if (moveDir.sqrMagnitude > Mathf.Epsilon)
        {
            Vector3 targetPos = transform.position + moveDir;
            transform.position = Vector3.MoveTowards(transform.position, targetPos, Time.deltaTime * moveSpeed);

            Quaternion targetRot = Quaternion.LookRotation(moveDir, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRot, Time.deltaTime * rotSpeed);
        }
    }

    private Vector3 GetMoveDirByControl(ControlMode controlMode)
    {
        Vector3 curDir = Vector3.zero;
        switch (controlMode)
        {
            case ControlMode.KeyBoard:
                {
                    curDir = new Vector3(Input.GetAxisRaw("Horizontal"), 0, Input.GetAxisRaw("Vertical"));
                    curDir.Normalize();
                }
                break;
            case ControlMode.Mouse:
                {
                    if (Input.GetMouseButtonDown(0))
                    {
                        startMousePos = Input.mousePosition;
                    }
                    else if (Input.GetMouseButton(0))
                    {
                        mouseDelta = Input.mousePosition - startMousePos;
                        curDir = new Vector3(mouseDelta.x, 0, mouseDelta.y);
                        curDir.Normalize();
                    }

                }
                break;
            case ControlMode.Touch:
                {
                    if (Input.touchCount == 1)
                    {
                        Touch touch = Input.GetTouch(0);
                        if (touch.phase == TouchPhase.Began)
                        {
                            startTouchPos = touch.position;
                        }
                        else if (touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Stationary)
                        {
                            touchDelta = touch.position - startTouchPos;
                            curDir = new Vector3(touchDelta.x, 0, touchDelta.y);
                        }
                        else if (touch.phase == TouchPhase.Ended)
                        {
                            curDir = Vector3.zero;
                        }
                        curDir.Normalize();
                    }
                }
                break;
        }

        return curDir;
    }
}
