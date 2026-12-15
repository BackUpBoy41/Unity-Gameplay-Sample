using System.Collections;
using System.Collections.Generic;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlizzardController : MonoBehaviour
{
    [SerializeField] private Transform blizzardSnow;

    private Vector3 initialPosition;
    private Transform cameraTransform;
    private bool isFollowing;
    private float horizontalOffset;

    private void Awake()
    {
        initialPosition = blizzardSnow.position;
    }

    public void StartFollowing()
    {
        Debug.Log("Blizzard : StartFollowing appelé");
        if (isFollowing)
            return;

        isFollowing = true;
        BindCamera();
    }

    public void StopFollowing()
    {
        isFollowing = false;
        cameraTransform = null;
    }

    private void BindCamera()
    {
        Camera mainCamera = Camera.main;

        if (mainCamera == null)
            return;

        cameraTransform = mainCamera.transform;

        horizontalOffset =
            blizzardSnow.position.x -
            cameraTransform.position.x;
    }

    private void LateUpdate()
    {
        if (!isFollowing || blizzardSnow == null)
            return;

        if (cameraTransform == null)
            BindCamera();

        if (cameraTransform == null)
            return;

        Vector3 position = blizzardSnow.position;

        position.x =
            cameraTransform.position.x + horizontalOffset;

        blizzardSnow.position = position;
    }
}