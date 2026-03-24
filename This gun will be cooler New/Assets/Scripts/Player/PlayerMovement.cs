using System;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    CharacterController CC;

    [SerializeField] Camera fpsCam;

    GunFunctionality curGun;

    Gun curGunStats;

    [Header("Movement")]
    public Vector2 moveDir;
    public float acceleration = 5f;
    public float deceleration = 10f;
    public float airAcceleration = 2f;
    public float airDeceleration = 4f;
    public float sprintAcceleration = 7f;
    public bool sprintInp;

    public int walkSpeedCap = 50;
    public int sprintSpeedCap = 80;
    public int speedCap => sprintInp ? sprintSpeedCap : walkSpeedCap;
    public bool isSprinting
    { 
        get
        {
            return sprintInp && CurSpeed > 0.1f;
        }
    }

    public float jumpPWR = 5f;
    public float slideSpeedMulti = 1.3f;
    public float slideDeceleration = 8f;

    [Header("Physics")]
    [SerializeField] float gravScale = 3f;
    public Vector3 CurVelocity { get; private set; }
    public float CurSpeed { get; private set; }
    public bool isGrounded => CC.isGrounded;
    public float vertVel = 0f;


    [Header("Camera Controls")]
    public Vector2 lookInp;
    [SerializeField] Vector2 lookSense = new Vector2(0.1f, 0.1f);
    public float walkFOV = 80f;
    public float sprintFOV = 100f;
    public float curTarFov = 0f;

    public float pitchMax = 87.5f;
    public float currentPitch = 0f;

    public float CurrentPitch
    {
        get => currentPitch;

        set
        {
            currentPitch = Mathf.Clamp(value, -pitchMax, pitchMax);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        CC = GetComponent<CharacterController>();
        curGun = GetComponentInChildren<GunFunctionality>();
        curGunStats = curGun.gun;
    }

    private void FixedUpdate()
    {
        Move();
        Look();
        if (!curGun.isADS)
        {
            CameraChange();
        }
    }

    private void Move()
    {
        Vector3 movement = transform.forward * moveDir.y + transform.right * moveDir.x;
        movement.y = 0;
        movement.Normalize();

        if (movement.sqrMagnitude >= 0.01f)
        {
            if (isSprinting)
            {
                CurVelocity = Vector3.MoveTowards(CurVelocity, movement * sprintSpeedCap, sprintAcceleration * Time.deltaTime);
            }
            else
            {
                CurVelocity = Vector3.MoveTowards(CurVelocity, movement * speedCap, acceleration * Time.deltaTime);
            }
        }
        else
        {
            CurVelocity = Vector3.MoveTowards(CurVelocity, Vector3.zero, deceleration * Time.deltaTime);
        }

        if (isGrounded && vertVel <= 0.001f)
        {
            vertVel = -3f;
        }
        else
        {
            vertVel += Physics.gravity.y * gravScale * Time.deltaTime;
        }

        Vector3 overallVel = new Vector3(CurVelocity.x, vertVel, CurVelocity.z);

        CC.Move(overallVel * Time.deltaTime * curGunStats.spdForceMod);

        CurSpeed = CurVelocity.magnitude;
    }

    public void Jump()
    {
        if (isGrounded)
        {
            vertVel = Mathf.Sqrt(jumpPWR * -2f * Physics.gravity.y * gravScale * curGunStats.jmpForceMod);
        }
    }

    private void Look()
    {
        Vector2 lInput = new Vector2(lookInp.x * lookSense.x, lookInp.y * lookSense.y);

        CurrentPitch -= lInput.y;

        fpsCam.transform.localRotation = Quaternion.Euler(CurrentPitch, 0f, 0f);

        transform.Rotate(Vector3.up * lInput.x);
    }

    private void CameraChange()
    {
        float tarFOV = walkFOV; // Target FOV after sprinting

        if (isSprinting)
        {
            float speedRat = CurSpeed / sprintSpeedCap;

            tarFOV = Mathf.Lerp(walkFOV, sprintFOV, speedRat);
        }

        curTarFov = tarFOV;

        fpsCam.fieldOfView = Mathf.Lerp(fpsCam.fieldOfView, tarFOV, 5f * Time.deltaTime); // Changes current FOV towards tarFOV
    }
}
