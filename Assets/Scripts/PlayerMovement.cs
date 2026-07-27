using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float forwardSpeed = 5f;
    public AudioClip whooshSound;
    private AudioSource audioSource;

    public float laneDistance = 1.2f;
    public float laneChangeSpeed = 10f;

    [Header("Actions")]
    public Animator leonardAnimator;
    public Animator jodyAnimator;
    public float jumpDuration = 0.8f;
    public float slideDuration = 0.8f;

    public float jumpHeight = 2f;

    private bool isJumping = false;
    private bool isSliding = false;
    private float originalY;

    private int currentLane = 1;
    private Vector3 centerPosition;

    [Header("Swipe")]
    public float minSwipeDistance = 50f;
    private Vector2 touchStartPos;
    private Vector2 touchEndPos;

    void Start()
    {
        centerPosition = transform.position;
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        MoveForward();
        HandleKeyboardInput();
        HandleSwipeInput();
        MoveToLane();
    }

    void MoveForward()
    {
        Vector3 move = transform.forward * forwardSpeed * Time.deltaTime;
        transform.position += move;
        centerPosition += move;
    }

    void HandleKeyboardInput()
    {
        if ((Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow)) && currentLane > 0)
            currentLane--;

        if ((Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow)) && currentLane < 2)
            currentLane++;

        if ((Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) && !isJumping && !isSliding)
            StartCoroutine(JumpAction());

        if ((Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow)) && !isJumping && !isSliding)
            StartCoroutine(SlideAction());
    }

    void HandleSwipeInput()
    {
        if (Input.touchCount <= 0) return;

        Touch touch = Input.GetTouch(0);

        if (touch.phase == TouchPhase.Began)
        {
            touchStartPos = touch.position;
        }

        if (touch.phase == TouchPhase.Ended)
        {
            touchEndPos = touch.position;

            Vector2 swipeDelta = touchEndPos - touchStartPos;

            if (swipeDelta.magnitude < minSwipeDistance)
                return;

            if (Mathf.Abs(swipeDelta.x) > Mathf.Abs(swipeDelta.y))
            {
                if (swipeDelta.x > 0 && currentLane < 2)
                    currentLane++;
                else if (swipeDelta.x < 0 && currentLane > 0)
                    currentLane--;
            }
            else
            {
                if (swipeDelta.y > 0 && !isJumping && !isSliding)
                    StartCoroutine(JumpAction());
                else if (swipeDelta.y < 0 && !isJumping && !isSliding)
                    StartCoroutine(SlideAction());
            }
        }
    }

    void MoveToLane()
    {
        float laneOffset = (currentLane - 1) * laneDistance;
        Vector3 targetPosition = centerPosition + transform.right * laneOffset;

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            laneChangeSpeed * Time.deltaTime
        );
    }

    public void ResetCenterPosition()
    {
        centerPosition = transform.position;
    }

    System.Collections.IEnumerator JumpAction()
    {
        isJumping = true;
        originalY = transform.position.y;

        leonardAnimator.SetBool("isJumping", true);
        jodyAnimator.SetBool("isJumping", true);

        if (whooshSound != null)
            audioSource.PlayOneShot(whooshSound);

        float time = 0f;

        while (time < jumpDuration)
        {
            time += Time.deltaTime;
            float height = Mathf.Sin((time / jumpDuration) * Mathf.PI) * jumpHeight;

            Vector3 pos = transform.position;
            pos.y = originalY + height;
            transform.position = pos;

            yield return null;
        }

        Vector3 finalPos = transform.position;
        finalPos.y = originalY;
        transform.position = finalPos;

        leonardAnimator.SetBool("isJumping", false);
        jodyAnimator.SetBool("isJumping", false);

        isJumping = false;
    }

    System.Collections.IEnumerator SlideAction()
    {
        isSliding = true;

        leonardAnimator.SetBool("isSliding", true);
        jodyAnimator.SetBool("isSliding", true);

        if (whooshSound != null)
            audioSource.PlayOneShot(whooshSound);

        yield return new WaitForSeconds(slideDuration);

        leonardAnimator.SetBool("isSliding", false);
        jodyAnimator.SetBool("isSliding", false);

        isSliding = false;
    }
}