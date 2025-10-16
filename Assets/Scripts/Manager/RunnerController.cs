using System.Collections;
using UnityEngine;

public class RunnerController : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;

    [Header("이동 설정")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float laneWidth = 1f; // 한 레인 폭
    [SerializeField] private int currentLane = 0; // 현재 레인 -1=Left, 0=Center, 1=Right
    [SerializeField] private Vector3 targetPosition;
    [SerializeField] private bool isMoving = false;

    [Header("점프 & 숙이기")]
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private float crouchDuration = 1f;
    [SerializeField] private float swipeThreshold = 50f; //스와이프 감도 (픽셀 단위)
    [SerializeField] private Vector2 startTouchPos;
    [SerializeField] private Vector2 endTouchPos;
    [SerializeField] private bool isGrounded = true;
    [SerializeField] private bool isCrouching = false;


    private void Start()
    {
        targetPosition = transform.position;
    }

    private void Update()
    {
        HandleInput();
        MoveToTarget();
    }
    
    private void OnCollisionEnter(Collision collision)
    {
        // 땅에 닿으면 점프 가능 상태로
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    private void HandleInput()
    {
        // WebGL, Editor, PC용 (마우스 입력)
        if (Input.GetMouseButtonDown(0))
        {
            startTouchPos = Input.mousePosition;
        }
        else if (Input.GetMouseButtonUp(0))
        {
            endTouchPos = Input.mousePosition;
            DetectSwipe();
        }
    }

    private void DetectSwipe() // 스와이프 감지
    {
        float deltaX = endTouchPos.x - startTouchPos.x;
        float deltaY = endTouchPos.y - startTouchPos.y;

        if (Mathf.Abs(deltaY) > Mathf.Abs(deltaX)) // 세로 스와이프 → 점프 or 숙이기
        {
            if (Mathf.Abs(deltaY) > swipeThreshold) // y축 이동 절대값이 50픽셀 이상
            {
                if (deltaY > 0)
                    Jump();
                else
                    StartCoroutine(Crouch());
            }
        }
        else                                        // 가로 스와이프 or 탭 → 좌우 이동
        {
            CheckTouchPosition(endTouchPos.x);
        }
    }

    private void CheckTouchPosition(float touchX)
    {
        float screenMid = Screen.width / 2f;

        if (touchX < screenMid) // 화면 왼쪽 터치
            currentLane = Mathf.Max(currentLane - 1, -1); //왼쪽 끝 제한

        else if (touchX > screenMid) // 화면 오른쪽 터치
            currentLane = Mathf.Min(currentLane + 1, 1); //오른쪽 끝 제한

        SetTargetPosition();
    }

    private void SetTargetPosition()
    {
        targetPosition = new Vector3(currentLane * laneWidth, transform.position.y, transform.position.z);
        isMoving = true;
    }

    private void MoveToTarget()
    {
        if (isMoving)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
            if (Vector3.Distance(transform.position, targetPosition) < 0.01f)
                isMoving = false;
        }
    }

    private void Jump()
    {
        if (isGrounded && !isCrouching)
        {
            //TODO : Animation 추가
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }
    }

    private IEnumerator Crouch() 
    {
        if (!isCrouching)
        {
            isCrouching = true;
            //TODO : Animation 추가
            Vector3 originalScale = transform.localScale;
            transform.localScale = new Vector3(originalScale.x, originalScale.y * 0.5f, originalScale.z);
            yield return new WaitForSeconds(crouchDuration);
            transform.localScale = originalScale;
            transform.position = new Vector3(transform.position.x, 0, transform.position.z);
            isCrouching = false;
        }
    }
}
