using UnityEngine;

public class DestroyAfterTime : MonoBehaviour
{
    [field: SerializeField]
    public float DestroyDelay { get; private set; } = 1f;

    private void Start()
    {
        Destroy(this, DestroyDelay);
    }
}
