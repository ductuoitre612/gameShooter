using UnityEngine;
using UnityEngine.UI;
public class Player : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 10f;//toc do di chuyen
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    [SerializeField] private float maxHp = 100f;//mau toi da
    private float currentHp;//mau hien tai
    [SerializeField] private Image hpBar;//thanh mau
    //lay cac thanhphan
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }
    void Update()
    { 
        MovePlayer();
       

    }
    //set mau=max
    void Start()
    {
        currentHp=maxHp;
        UpdateHpBar();
        
    }
    void FixedUpdate()
    {
        MovePlayer();
    }
    void MovePlayer()
    {
        Vector2 playerInput = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
        rb.linearVelocity = playerInput.normalized * moveSpeed;//normalized dung de khong tang khi di cheo
        //lat mat player theo huong dichuyen
        if (playerInput.x < 0)
        {
            spriteRenderer.flipX = true;
        }
        else if (playerInput.x > 0)
        {
            spriteRenderer.flipX = false;
        }
        //chuyen hieu ung
        if (playerInput != Vector2.zero)
        {
            animator.SetBool("IsRun", true);
        }
        else
        {
            animator.SetBool("IsRun", false);
        }
    }
    //nhan sat thuong
    public void TakeDamage(float damage)
    { 
        currentHp -= damage;
        currentHp=Mathf.Max(currentHp, 0);//luong mau khong duoi 0
        UpdateHpBar();
        if (currentHp <= 0)
        {
            Die();
        }
    }
    //hoi mau
    public void Heal(float healValue)
    {
        if (currentHp < maxHp)
        {
            currentHp += healValue;
            currentHp = Mathf.Min(currentHp, maxHp);
            UpdateHpBar();
        }
    }
    private void Die()
    {

        GameManager.Instance.GameOverMenu();
    }
    private void UpdateHpBar()
    {
        if(hpBar != null)
        {
            hpBar.fillAmount = currentHp/maxHp;
        }
        
    }
    
}
