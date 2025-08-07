using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class NameColliderScript : MonoBehaviour
{
    [System.Serializable]
    public class NameEvent : UnityEvent<string> { }

    public NameEvent onTriggerName;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject != null)
        {
            onTriggerName.Invoke(other.gameObject.name);
        }
    }
}