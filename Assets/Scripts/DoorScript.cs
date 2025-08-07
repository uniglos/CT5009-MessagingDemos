using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class DoorScript : MonoBehaviour
{
    // And extra small number, for moving door beyond to prevent clipping of triangles
    const float EXTRA_BOUNDS = 0.001f; 

    public float tweenTime = 1.0f;

    private Vector3 endPos;
    private Vector3 startPos;

    private void Start()
    {
        startPos = transform.position;
        endPos = startPos - new Vector3(0, GetComponent<Renderer>().bounds.size.y + EXTRA_BOUNDS, 0);
    }

    public void Open()
    {
        transform.DOMove(endPos, tweenTime);
    }

    public void Close()
    {
        transform.DOMove(startPos, tweenTime);
    }
}