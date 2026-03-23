using UnityEngine;

public class SkyBoxM : MonoBehaviour
{
    public float SkyBoxRotationSpeed;    
    void Update()
    {
        RenderSettings.skybox.SetFloat("_Rotation", Time.time * SkyBoxRotationSpeed);
    }
}
