using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Player Movement Settings")]
    public float walkSpeed = 5f;
    public float runSpeed = 8f;
    public float gravityValue = -9.81f;
    //private PlayerStats playerStats;
    private CharacterController controller;
    private Vector3 playerVelocity;
    private Vector2 moveInput;
    [SerializeField] private bool isGrounded;
    [SerializeField] private LayerMask groundLayer;
    public float rayDistance;
    public float normalFOV = 60f;
    public float runFOV = 80f;
    public float FOVTrasitionSpeed = 5f;
    [SerializeField] private bool isSprinting;


    [Header("Player Look Settings")]
    public Camera playerCamera;
    public float mouseSensitivity = 0.1f;
    public float lookSmoothTime = 0.05f; 
    private float xRotation;
    private Vector2 lookInput;
    private Vector2 currentLook; 
    private Vector2 smoothLookVelocity;

    [Header("HeadBobbing Settings (Vertical Only)")]
    public Transform cameraTransform;
    public float walkBobFrequency = 12f;
    public float walkBobAmount = 0.07f;
    public float runBobFrequency = 12f;
    public float runBobAmount = 0.07f;
    public float bobSmoothness = 10f;

    [Header("Other variables")]
    //public PlayerUI playerUI;
    public PlayerStats playerStats;

    [Header ("PlayerSFX")]
    public AudioSource footAudioSource;

    private Vector3 originalCameraPos;
    private float timer = 0;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        //playerStats = GetComponent<PlayerStats>();

        // Sécurité : si cameraTransform n'est pas assigné, on prend la caméra enfant
        if (cameraTransform == null && playerCamera != null) 
            cameraTransform = playerCamera.transform;

        // On stocke la position locale de départ (Vector3 complet)
        originalCameraPos = cameraTransform.localPosition;

        // Verrouillage du curseur
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        /////////////////////////////////////
        
    }

    // ---# Input System Callbacks #---
    public void OnMoveInput(InputAction.CallbackContext context) => moveInput = context.ReadValue<Vector2>();
    public void OnLookInput(InputAction.CallbackContext context) => lookInput = context.ReadValue<Vector2>();
    public void OnSprintInput(InputAction.CallbackContext context) => isSprinting = context.ReadValueAsButton();

    void Update()
    {
        if(playerStats.isDead)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        // ----# Gravity #----
        isGrounded = Physics.Raycast(transform.position, Vector3.down, rayDistance, groundLayer);
        if (isGrounded && playerVelocity.y < 0)
        {
            //playerVelocity.y = -2f;
            playerVelocity.y = 0f;
        }

        playerVelocity.y += gravityValue * Time.deltaTime;
        controller.Move(playerVelocity * Time.deltaTime);

        // ----# Look & Bobbing #----
        if (!CameraHandeler.instance.inspectorMode)
            Look();
        HeadBobbing();

        /////////////////////////////////////////////////////
        
        //CheckWithRayCast();

        //if (Input.GetKeyDown(KeyCode.Space))
        //{
        //    if (inspectionObject == null) return;

        //    inspectorMode = !inspectorMode;
        //    //put condition if only object is selected do this 
        //    if (inspectorMode)
        //    {
        //        GetTheObjectTObeInspected();
        //    }
        //    else
        //    {
        //        //put the apple back
        //    }
        //}
    }

    void FixedUpdate()
    {
        // ----# Movement #----

        if (!CameraHandeler.instance.inspectorMode)
        {
            Move();
        }
        //else
        //{
        //    //Object Move Script
        //    MoveObject();
        //}
    }

    void Move()
    {
        float speed = isSprinting ? runSpeed : walkSpeed;
        // Calcul de la direction relative au joueur
        Vector3 moveDir = transform.right * moveInput.x + transform.forward * moveInput.y;
        controller.Move(moveDir * speed * Time.fixedDeltaTime);
        if(!footAudioSource.isPlaying & moveDir.magnitude > 0.1f)
        {
            footAudioSource.Play();
        }
    }

    void Look()
    {
        if(isSprinting && moveInput.magnitude > 0.1f)
            playerCamera.fieldOfView = Mathf.Lerp(playerCamera.fieldOfView, runFOV, Time.deltaTime * FOVTrasitionSpeed);
        else
            playerCamera.fieldOfView = Mathf.Lerp(playerCamera.fieldOfView, normalFOV, Time.deltaTime * FOVTrasitionSpeed);

        // Ton système de lissage Vector2
        currentLook = Vector2.SmoothDamp(currentLook, lookInput, ref smoothLookVelocity, lookSmoothTime);

        float mouseX = currentLook.x * mouseSensitivity;
        float mouseY = currentLook.y * mouseSensitivity;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        // Rotation de la caméra (Vertical)
        playerCamera.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        
        // Rotation du corps (Horizontal)
        transform.Rotate(Vector3.up * mouseX);
    }

    void HeadBobbing()
    {
        // On vérifie si on appuie sur les touches et si on est au sol
        if (moveInput.magnitude > 0.1f && isGrounded)
        {
            float bobAmount = isSprinting ? runBobAmount : walkBobAmount;
            float bobFrequency = isSprinting ? runBobFrequency : walkBobFrequency;

            timer += Time.deltaTime * bobFrequency;

            // Calcul du décalage vertical via Sinus
            float newY = originalCameraPos.y + Mathf.Sin(timer) * bobAmount;

            Vector3 targetPos = new Vector3(originalCameraPos.x, newY, originalCameraPos.z);
            cameraTransform.localPosition = Vector3.Lerp(cameraTransform.localPosition, targetPos, Time.deltaTime * bobSmoothness);
        }
        else
        {
            // Retour fluide à la position initiale à l'arrêt
            timer = 0;
            cameraTransform.localPosition = Vector3.Lerp(cameraTransform.localPosition, originalCameraPos, Time.deltaTime * bobSmoothness);
        }
    }
}
