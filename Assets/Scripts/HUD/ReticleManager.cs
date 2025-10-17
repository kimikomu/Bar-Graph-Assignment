using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class ReticleManager : MonoBehaviour
{
    [SerializeField] private ReticleSettingsSO reticle;
    [SerializeField] private ReticleEventSO reticleEvent;
    [SerializeField] private Image reticleImage;
    
    private void OnEnable()
    {
        if (reticleEvent != null)
        {
            reticleEvent.OnReticleUpdate.AddListener(UpdateReticle);
        }
    }

    private void OnDisable()
    {
        reticleEvent?.RaiseEvent(0f);
        if (reticleEvent != null)
        {
            reticleEvent.OnReticleUpdate.RemoveListener(UpdateReticle);
        }
    }
    
    public void UpdateReticle(float selectNum)
    {
        if (reticleImage == null) return;
        
        // Color based on grabbing
        reticleImage.color = Color.Lerp(reticle.NormalColor, reticle.ReadyColor, selectNum);
        
        // Scale reticle based on grabbing
        float scale = Mathf.Lerp(reticle.MinReticleScale, reticle.MaxReticleScale, selectNum);
        reticleImage.transform.localScale = Vector3.one * scale;
    }
}
