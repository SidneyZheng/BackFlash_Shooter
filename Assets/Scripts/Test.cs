using System.Collections;
using UnityEngine;

public class Test : MonoBehaviour
{
    public float moveDistance = 1f;   // 每次移动的距离
    public float moveDuration = 1f;   // 每次移动持续的时间
    public float waitTime = 0.5f;     // 停顿时间

    void Start()
    {
        StartCoroutine(MoveLoop());   // 启动协程
    }

    IEnumerator MoveLoop()
    {
        Vector3 startPos = transform.position;

        while (true)
        {
            // 向右移动
            yield return MoveToPosition(startPos + Vector3.right * moveDistance, moveDuration);
            yield return new WaitForSeconds(waitTime);

            // 向左返回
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
            yield return null;  // 等待下一帧
        }

        transform.position = target; // 最后精确到目标位置
    }
}

