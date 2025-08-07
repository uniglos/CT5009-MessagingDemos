using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnableOnlyOneScript : MonoBehaviour
{
    [SerializeField]
    private int index = 0;

    [SerializeField]
    private MonoBehaviour[] monoBehaviours;

    private void Start()
    {
        EnableDisableScripts();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetButtonDown("Jump"))
        {
            NextEnable();
        }
    }

    [ContextMenu("Next")]
    private void NextEnable()
    {
        int length = monoBehaviours.Length;
        index++; // Next index
        index %= length; // Loop Index back to 0

        EnableDisableScripts();
    }

    private void EnableDisableScripts()
    {
        // Disable all scripts execpt that at index
        for (int i = 0; i < monoBehaviours.Length; i++)
        {
            monoBehaviours[i].enabled = index == i;
        }
    }
}
