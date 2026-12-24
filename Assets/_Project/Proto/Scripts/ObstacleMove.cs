using UnityEngine;

public sealed class ObstacleMove : MonoBehaviour
{
    [SerializeField] private float speed = 2f;
    [SerializeField] private float arriveThreshold = 0.05f;
    [SerializeField] private LineRenderer line;
    private int currentIndex;
    private bool goingForward = true;

    private void Awake()
    {
        if (line.positionCount < 2)
        {
            Debug.LogError("LineRenderer must have at least 2 points");
            enabled = false;
            return;
        }

        transform.position = line.GetPosition(0);
        currentIndex = 1;
    }

    private void Update()
    {
        if (line.positionCount < 2)
            return;

        var target = line.GetPosition(currentIndex);
        var pos = transform.position;
        transform.position = Vector3.MoveTowards(pos, target, speed * Time.deltaTime);
        if ((transform.position - target).sqrMagnitude <= arriveThreshold * arriveThreshold)
            Advance();
    }

    private void Advance()
    {
        if (goingForward)
        {
            if (currentIndex < line.positionCount - 1)
                currentIndex++;
            else
            {
                goingForward = false;
                currentIndex--;
            }
        }
        else
        {
            if (currentIndex > 0)
                currentIndex--;
            else
            {
                goingForward = true;
                currentIndex++;
            }
        }
        return;
    }
}