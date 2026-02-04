using System.Collections;
using System.Collections.Generic;
using Unity.Burst.CompilerServices;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public float mouseSensitivity = 800f;

    [SerializeField] private Transform playerBody;

    [SerializeField] private float yRotation = 90f;
    [SerializeField] private float xRotation = 0f;

    

    private void Start()
    {
        mouseSensitivity = PlayerPrefs.GetFloat("Sensitivity", 800f);
        Application.targetFrameRate = 360;
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void Update()
    {
        if (MenuControl.isMenuActive) return;
        float normalizedSensitivity = mouseSensitivity * (Screen.width / 1920f);

        float mouseX = Input.GetAxis("Mouse X") * normalizedSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * normalizedSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -yRotation, yRotation);

        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        playerBody.Rotate(Vector3.up * mouseX);
    }
}
