using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CameraHandeler : MonoBehaviour
{
    public static CameraHandeler instance;
    [SerializeField] private GameObject[] detactableObject;
    private GameObject targetedObject;
    private bool isCameraOnFruit = false;

    private GameObject inspectionObject => targetedObject;
    private GameObject inspectionObjParent;
    private Vector3 inspectionObjPosMainParent;
    private Vector3 inspectionObjRotMainParent;

    [HideInInspector] public bool inspectorMode = false;
    private float rotationSpeed = 10f;

    //private Vector3 inspectionVector = new Vector3(0f, 0f, 2.5f);

    private Vector3 tutorialStageOffset = new Vector3(0f, 0f, 5f);
    private Vector3 MainLevelOffset = new Vector3(0f, 0f, 20f);

    // Start is called before the first frame update

    // Update is called once per frame

    private void Awake()
    {
        instance = this;
        inspectorMode = false;
    }

    private void Start()
    {
        GamePlayManager.instance.CameraPictureWasTaken += ResetPhotoBehavior;
    }

    void Update()
    {
        CheckWithRayCast();

        if (GamePlayManager.instance.gameMode == GameMode.Move || GamePlayManager.instance.gameMode == GameMode.Inspector)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                if (!Constants.canDoInspectionDuringTutorail) return;
                if (inspectionObject == null) return;

                inspectorMode = !inspectorMode;
                //put condition if only object is selected do this 
                if (inspectorMode)
                {
                    GamePlayManager.instance.gameMode = GameMode.Inspector;
                    GetTheObjectTObeInspected();
                }
                else
                {
                    GamePlayManager.instance.gameMode = GameMode.Move;
                    //put the apple back
                    PutInspectObjectBack();
                }
            }
        }
        if (inspectorMode)
        {
            MoveObject();
        }
    }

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
                
                if(!inspectorMode)
                    targetedObject = hit.collider.gameObject;
                //Debug.Log("Hit: " + hit.collider.name);
            }
            else
            {
                Debug.DrawRay(ray.origin, ray.direction * maxDistance, Color.red);
                isCameraOnFruit = false;
                if (!inspectorMode)
                    targetedObject = null;
            }
        }
        else
        {
            Debug.DrawRay(ray.origin, ray.direction * maxDistance, Color.red);
            isCameraOnFruit = false;

            if (!inspectorMode)
                targetedObject = null;
        }
    }

    private void ResetPhotoBehavior()
    {
        if (!isCameraOnFruit)
            Photo.instance.ResetPhotoBehavior();
        else
            SetPictureBehavior(targetedObject);
    }

    public void SetPictureBehavior(GameObject obj)
    {
        ObjectBehavior behavior = obj.GetComponent<ObjectBehavior>();

        behavior.GivePictureBehavior();
    }

    private void GetTheObjectTObeInspected()
    {
        inspectionObjParent = inspectionObject.transform.parent.gameObject;
        inspectionObjPosMainParent = inspectionObject.transform.localPosition;
        inspectionObjRotMainParent = inspectionObject.transform.localEulerAngles;

        Debug.Log("ApplePos: " + inspectionObjPosMainParent);
        Debug.Log("AppleRot: " + inspectionObjRotMainParent);

        inspectionObject.transform.SetParent(transform);


        if(GamePlayManager.instance.isTutorialOn)
            inspectionObject.transform.localPosition = tutorialStageOffset;
        else
            inspectionObject.transform.localPosition = MainLevelOffset;

    }

    private void MoveObject()
    {
        if (Input.GetMouseButton(0))
        {
            float mouseX = Input.GetAxis("Mouse X");
            float mouseY = Input.GetAxis("Mouse Y");

            inspectionObject.transform.Rotate(Vector3.up, -mouseX * rotationSpeed, Space.World);
            inspectionObject.transform.Rotate(Vector3.right, mouseY * rotationSpeed, Space.World);
        }

        //if (Input.GetKeyDown(KeyCode.X))
        //{
        //    PutInspectObjectBack();
        //}
    }

    private void PutInspectObjectBack()
    {
        inspectionObject.transform.parent = inspectionObjParent.transform;
        inspectionObject.transform.localPosition = inspectionObjPosMainParent;

        //inspectionObject.transform.localPosition = SmoothLerp(transform.localPosition, inspectionObjPosMainParent, 5f);

        inspectionObject.transform.eulerAngles = inspectionObjRotMainParent;
        //inspectorMode = false;
    }

    public static Vector3 SmoothLerp(Vector3 from, Vector3 to, float speed)
    {
        return Vector3.Lerp(from, to, Time.deltaTime * speed);
    }
}
