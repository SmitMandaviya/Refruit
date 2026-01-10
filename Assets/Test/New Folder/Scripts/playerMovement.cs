using System.Collections.Generic;
using UnityEngine;

public class playerMovement : MonoBehaviour
{
    public float movementSpeed = 5f;
    public float mouseSensitivity = 100f;

    float xRotation = 0f;

    [SerializeField] private GameObject[] detactableObject;

    private GameObject targetedObject;

    private bool isCameraOnFruit = false;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        GamePlayManager.instance.CameraPictureWasTaken += ResetPhotoBehavior;
        //Cursor.visible = false;
    }

    void Update()
    {
        // Movement
        if (Input.GetKey(KeyCode.W))
            transform.position += transform.forward * movementSpeed * Time.deltaTime;

        if (Input.GetKey(KeyCode.S))
            transform.position -= transform.forward * movementSpeed * Time.deltaTime;

        if (Input.GetKey(KeyCode.A))
            transform.position -= transform.right * movementSpeed * Time.deltaTime;

        if (Input.GetKey(KeyCode.D))
            transform.position += transform.right * movementSpeed * Time.deltaTime;

        // Mouse look
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.parent.Rotate(Vector3.up * mouseX);

        if (GamePlayManager.instance.isCameraOn)
        {
            //CheckWithFrustum();
            CheckWithRayCast();
        }
    }
    /*
     *frustum method to scan what player/camera is seeing this one takes whole player/camera view into consideration to 
     *check what object is in view rightnow... making this narrow down response by putting dectable objects on the list 
     *and only checking those
     */
    void CheckWithFrustum()
    {
        Camera cam = Camera.main;
        Plane[] planes = GeometryUtility.CalculateFrustumPlanes(cam);

        List<Collider> collider = new List<Collider>();

        foreach (GameObject obj in detactableObject)
        {
            Collider cld = obj.GetComponent<Collider>();

            collider.Add(cld);
        }

        foreach (Collider col in collider)
        {
            if (GeometryUtility.TestPlanesAABB(planes, col.bounds))
            {
                Debug.Log("Camera sees: " + col.name);
            }
        }
    }


    /*
     * simple raycast coming out from where player is seeing if raycast hit the detactable object thats on the list then its 
     * gives response what it is hitting if the detactable object isnt in the list then it wont trigger
    */
    void CheckWithRayCast()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;

        float maxDistance = 100f;

        List<Collider> collider = new List<Collider>();

        foreach (GameObject obj in detactableObject)
        {
            Collider cld = obj.GetComponent<Collider>();

            collider.Add(cld);
        }


        if (Physics.Raycast(ray, out hit, maxDistance))
        {
            if (collider.Contains(hit.collider))
            {
                Debug.DrawRay(ray.origin, ray.direction * hit.distance, Color.green);
                isCameraOnFruit = true;
                targetedObject = hit.collider.gameObject;
                //Debug.Log("Hit: " + hit.collider.name);
            }
            else
            {
                Debug.DrawRay(ray.origin, ray.direction * maxDistance, Color.red);
                isCameraOnFruit = false;
                targetedObject = null;
            }
        }
        else
        {
            Debug.DrawRay(ray.origin, ray.direction * maxDistance, Color.red);
            isCameraOnFruit = false;
            targetedObject = null;
        }
    }

    // puts photo's behavior back to none if other than fruit image was taken
    private void ResetPhotoBehavior()
    {
        if (!isCameraOnFruit)
            Photo.instance.ResetPhotoBehavior();
        else
            SetPictureBehavior(targetedObject);
    }

    //set targeted fruit's behavior onto the photo
    public void SetPictureBehavior(GameObject obj)
    {
        ObjectBehavior behavior = obj.GetComponent<ObjectBehavior>();

        behavior.GivePictureBehavior();
    }
}
