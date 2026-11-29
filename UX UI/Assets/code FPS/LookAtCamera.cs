using UnityEngine;

public class LookAtCamera : MonoBehaviour
{
    public Camera targetCamera;     
    public bool lockY = false;       

    void Start()
    {
        if (!targetCamera) targetCamera = Camera.main;
    }

    void LateUpdate()
    {
        if (!targetCamera) return;

        
        Quaternion rot = targetCamera.transform.rotation;

        if (lockY)
        {
            Vector3 e = rot.eulerAngles;
            rot = Quaternion.Euler(0f, e.y, 0f);
        }

        transform.rotation = rot;
    }
}