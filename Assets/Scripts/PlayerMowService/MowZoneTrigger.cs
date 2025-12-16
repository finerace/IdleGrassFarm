using System;
using UnityEngine;

public class MowZoneTrigger : MonoBehaviour
{
    public event Action<GameObject> OnObjectEntered;

    private void OnTriggerEnter(Collider other)
    {
        OnObjectEntered?.Invoke(other.gameObject);
    }
}