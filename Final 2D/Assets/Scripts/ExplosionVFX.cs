using UnityEngine;

public class ExplosionVFX : MonoBehaviour
{
    private void Start()
    {
        Destroy(gameObject, 0.85f);
    }
}