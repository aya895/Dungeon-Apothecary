using UnityEngine;
using Unity.Cinemachine;

public class CinemachineShakeManager : MonoBehaviour
{
    public static CinemachineShakeManager Instance;

    private float shakeForce = 1f;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void CameraShake(CinemachineImpulseSource impulseSource)
    {
        impulseSource.GenerateImpulseWithForce(shakeForce);
    }
}
