using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    private Rigidbody2D rigid2D;
    private Animator animator;

    [Header("物理參數")]
    [SerializeField] private float jumpForce = 680.0f;  // 跳躍力道（使用 AddForce）
    [SerializeField] private float moveSpeed = 5.0f;    // 左右移動速度

    void Start()
    {
        rigid2D = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        // 1. Space 鍵跳躍（垂直速度接近 0 時才能跳，避免無限二段跳）
        if (Input.GetKeyDown(KeyCode.Space) && Mathf.Abs(rigid2D.linearVelocity.y) < 0.01f)
        {
            rigid2D.AddForce(transform.up * jumpForce);
        }

        // 2. 左右方向鍵移動
        float key = 0f;
        if (Input.GetKey(KeyCode.RightArrow)) key = 1f;
        if (Input.GetKey(KeyCode.LeftArrow)) key = -1f;

        // 直接控制 X 軸速度，保留原本的 Y 軸速度（不影響重力與跳躍）
        rigid2D.linearVelocity = new Vector2(key * moveSpeed, rigid2D.linearVelocity.y);

        // 3. 依左右方向翻轉角色（localScale.x = ±1）
        if (key != 0f)
        {
            transform.localScale = new Vector3(key, 1f, 1f);
        }

        // 4. 移動時播放走路動畫，靜止時暫停
        if (animator != null)
        {
            animator.speed = (key != 0f) ? 1.0f : 0.0f;
        }
    }

    // 碰到終點旗（Is Trigger）切換至過關畫面
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.name == "flag" || other.CompareTag("Finish"))
        {
            SceneManager.LoadScene("ClearScene");
        }
    }
}
