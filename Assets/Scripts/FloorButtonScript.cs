using UnityEngine;
using UnityEngine.Events;

public class FloorButtonScript : MonoBehaviour
{
    const string PLAYER_TAG = "Player";

    public UnityEvent ButtonPressed;
    public UnityEvent ButtonReleased;

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == PLAYER_TAG)
        {
            ButtonPressed.Invoke();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.tag == PLAYER_TAG)
        {
            ButtonReleased.Invoke();
        }
    }
}

