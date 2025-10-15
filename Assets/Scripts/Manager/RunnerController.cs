using UnityEngine;
using UnityEngine.UI;

public class RunnerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    private float laneWidth = 1f; // 한 레인 폭
    private int currentLane = 0; // 현재 레인 -1=Left, 0=Center, 1=Right
    private Vector3 targetPosition;
    private bool isMoving = false;
    public Button leftButton;
    public Button rightButton;
    public Transform targetTransform;

    private void Start()
    {
        targetPosition = targetTransform.position;
        leftButton.onClick.AddListener(MoveLeft);
        rightButton.onClick.AddListener(MoveRight);
    }

    private void Update()
    {
        MoveToTarget();
    }


    public void MoveLeft()
    {
        currentLane = Mathf.Max(currentLane - 1, -1); //왼쪽 끝 제한
        SetTargetPosition();
    }

    public void MoveRight()
    {
        currentLane = Mathf.Min(currentLane + 1, 1); //오른쪽 끝 제한
        SetTargetPosition();
    }

    private void SetTargetPosition()
    {
        targetPosition = new Vector3(currentLane * laneWidth, targetTransform.position.y, targetTransform.position.z);
        isMoving = true;
    }

    private void MoveToTarget()
    {
        if (isMoving)
        {
            targetTransform.position = Vector3.MoveTowards(targetTransform.position, targetPosition, moveSpeed * Time.deltaTime);
            if (Vector3.Distance(targetTransform.position, targetPosition) < 0.01f)
                isMoving = false;
        }
    }
}
