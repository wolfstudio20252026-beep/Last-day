using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField][Min(1f)] float moveSpeed = 5f;
    [SerializeField][Min(1f)] float rotateSpeed = 50f;
    [SerializeField][Min(1f)] float orthoSizeSpeed = 10f;

    private float shiftSpeed = 1f;

    void Update()
    {
        HandleModifiers();
        Move();
        Rotate();
        Scroll();
    }

    private void Scroll()
    {
        float mouseScroll = Input.GetAxis("Mouse ScrollWheel");
        float newOrthoSize = Mathf.Clamp(Camera.main.orthographicSize - mouseScroll * orthoSizeSpeed, 10f, 20f);

        Camera.main.orthographicSize = newOrthoSize;
    }

    private void HandleModifiers()
    {
        if (Input.GetKey(KeyCode.LeftShift))
            shiftSpeed = 2f;
        else
            shiftSpeed = 1f;
    }

    private void Move()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 forward = transform.forward;
        Vector3 right = transform.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        Vector3 moveDirection = forward * z + right * x;

        transform.Translate(moveDirection * moveSpeed * shiftSpeed * Time.deltaTime, Space.World);
    }

    private void Rotate()
    {
        if (Input.GetKey(KeyCode.Z))
            transform.Rotate(Vector3.down * rotateSpeed * shiftSpeed * Time.deltaTime, Space.World);

        if (Input.GetKey(KeyCode.C))
            transform.Rotate(Vector3.up * rotateSpeed * shiftSpeed * Time.deltaTime, Space.World);
    }
}
