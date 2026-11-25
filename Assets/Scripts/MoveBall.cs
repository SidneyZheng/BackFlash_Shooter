using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveBall : MonoBehaviour
{
    float moveDistance = 1.0f; // Distance to move each frame
    float moveDuration = 1.0f; // Time to move to the target position
    float waitTime = 0.5f; // Pause time between movements

        // Start is called before the first frame update
        void Start()
        {
            StartCoroutine(MoveLoop());
        }

        // Update is called once per frame
        void Update()
        {
        
        }

        IEnumerator MoveLoop() 
        {
            Vector3 startPos = transform.position;
            
            while (true)
            {
            // Move to the direction
            Vector3 randomDirection = new Vector3(Random.Range(-1f,1f), Random.Range(-1f,1f),0 ).normalized;
            yield return MoveToPosition(startPos + randomDirection * moveDistance, moveDuration);
            yield return new WaitForSeconds(waitTime);

            // Move back
            yield return MoveToPosition(startPos, moveDuration);
            yield return new WaitForSeconds(waitTime);
            }
        }

        IEnumerator MoveToPosition(Vector3 target, float duration)
        { 
            Vector3 initialPos = transform.position;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                transform.position = Vector3.Lerp(initialPos, target, elapsed / duration);
                elapsed += Time.deltaTime;
                yield return null; // Wait for the next frame
            }
            transform.position =  target; // Ensure final position is set to target

    }
}
