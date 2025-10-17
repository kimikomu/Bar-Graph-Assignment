using UnityEngine;

[CreateAssetMenu(fileName = "ReticleSettings_SO", menuName = "Bar Graph Assignment/Reticle Settings")]
public class ReticleSettingsSO : ScriptableObject
{
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color readyColor = Color.green;
    [SerializeField] private float minReticleScale = 1f;
    [SerializeField] private float maxReticleScale = 2f;
    
    public Color NormalColor => normalColor;
    public Color ReadyColor => readyColor;
    public float MinReticleScale => minReticleScale;
    public float MaxReticleScale => maxReticleScale;
}
