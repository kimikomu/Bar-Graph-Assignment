using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "ReticleEvent_SO", menuName = "Bar Graph Assignment/Events/Reticle Event")]
public class ReticleEventSO : ScriptableObject
{
    public UnityEvent<float> OnReticleUpdate = new UnityEvent<float>();

    public void RaiseEvent(float selectNum)
    {
        OnReticleUpdate.Invoke(selectNum);
    }
}
