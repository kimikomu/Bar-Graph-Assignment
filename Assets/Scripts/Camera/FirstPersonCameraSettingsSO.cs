using UnityEngine;

[CreateAssetMenu(fileName = "CameraSettings_SO", menuName = "Bar Graph Assignment/Camera Settings")]
public class FirstPersonCameraSettingsSO : ScriptableObject
{
    [SerializeField] private float minVerticalRotation = -85f;
    [SerializeField] private float maxVerticalRotation = 85f;
    [SerializeField] private float sensitivity = 0.3f;
    [SerializeField] private float lerpSpeed = 0.3f;
    
    public float MinVerticalRotation => minVerticalRotation;
    public float MaxVerticalRotation => maxVerticalRotation;
    public float Sensitivity => sensitivity;
    public float LerpSpeed => lerpSpeed;
}
