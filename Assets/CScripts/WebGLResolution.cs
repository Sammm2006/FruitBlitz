using UnityEngine;

public class WebGLResolution : MonoBehaviour
{
    void Start()
    {
#if UNITY_WEBGL
        // Force a 1080x1920 resolution
        Screen.SetResolution(1080, 1920, false);
#endif
    }
}
