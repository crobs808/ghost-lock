using UnityEngine;

public class CameraSwitcher : MonoBehaviour
{
    public Camera firstPersonCamera;
    public Camera thirdPersonCamera;

    void Start()
    {
        SetCamera(true);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            SetCamera(!firstPersonCamera.enabled);
        }
    }

    void SetCamera(bool firstPerson)
    {
        firstPersonCamera.enabled = firstPerson;
        thirdPersonCamera.enabled = !firstPerson;
    }
}
