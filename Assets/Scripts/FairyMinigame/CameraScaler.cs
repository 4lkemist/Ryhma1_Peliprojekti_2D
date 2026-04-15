using UnityEngine;

public class CameraScaler : MonoBehaviour
{
    // nevermind I didn't even need to make all this junk to have the game camera stay the same as the game window size gets adjusted
    // and Unity does it much more cleanly than this code right here, though this kinda works too.

    public float targetAspect = 16f / 9f;

    Camera cam;


    void Start()
    {
        cam = GetComponent<Camera>();
        if (cam == null)
        {
            Debug.LogError("CameraAspectRatioScaler requires a Camera component!");
            return;
        }
        RecalculateCameraRect();
    }


    void Update()
    {
        RecalculateCameraRect();
    }

    void RecalculateCameraRect()
    {
        GL.Clear(true, true, Color.black);

        // current window aspect ratio
        float windowAspect = (float)Screen.width / (float)Screen.height;

        // current viewport height should be scaled by this amount
        float scaleHeight = windowAspect / targetAspect;

        // if scaled height is less than current height, add letterbox
        if (scaleHeight < 1.0f)
        {
            Rect rect = cam.rect;

            rect.width = 1.0f;
            rect.height = scaleHeight;
            rect.x = 0;
            rect.y = (1.0f - scaleHeight) / 2.0f;

            cam.rect = rect;
        }
        else // add pillarbox
        {
            float scaleWidth = 1.0f / scaleHeight;
            Rect rect = cam.rect;

            rect.width = scaleWidth;
            rect.height = 1.0f;
            rect.x = (1.0f - scaleWidth) / 2.0f;
            rect.y = 0;

            cam.rect = rect;
        }
    }
}
