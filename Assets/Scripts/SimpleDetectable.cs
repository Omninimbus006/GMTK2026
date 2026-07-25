using System.Collections.Generic;
using UnityEngine;

public class SimpleDetectable : MonoBehaviour, IDetectable
{
    /// <inheritdoc />
    [field: SerializeField]
    public bool IsInvisible { get; private set; }

    /// <inheritdoc />
    [field: SerializeField]
    public Transform DetectionCenter { get; private set; }

    /// <inheritdoc />
    [field: SerializeField]
    public List<Vector3> DetectionPoints { get; private set; }
}
