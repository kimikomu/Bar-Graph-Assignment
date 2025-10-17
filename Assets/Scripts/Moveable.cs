using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class Moveable : MonoBehaviour
{
    public float moveDuration = 5;
    public Vector3 target = new Vector3(0, 0, 2);

    private void Start()
    {
        StartCoroutine(Move(target));
    }

    IEnumerator Move(Vector3 targetPosition)
    {
        Vector3 startPos = transform.position;
        float timeElapsed = 0;

        while (timeElapsed < moveDuration)
        {
            transform.position = Vector3.Lerp(startPos, targetPosition,timeElapsed/moveDuration);
            timeElapsed += Time.deltaTime;
            yield return null;
        }
        transform.position = targetPosition;
    }
}
