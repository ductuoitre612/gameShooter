using UnityEngine;
//ql dan
public class PlayerBullet : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 25f;//toc do bay
    [SerializeField] private float timeDestroy = 0.5f;//thoi gian huy
    [SerializeField] private float damage = 10f;//sat thuong
    [SerializeField] GameObject bloodPrefabs;//animation mau ban ra
    void Start()
    {
        Destroy(gameObject, timeDestroy);//xoa dan sau 1 thoi giam

    }


    void Update()
    {
        //di chuyen dan moi frame
        MoveBullet();
    }
    //di chuyen dan ve phia truoc
    void MoveBullet()
    {
        transform.Translate(Vector2.right * moveSpeed * Time.deltaTime);
    }
    //khi dan va cham 
    private void OnTriggerEnter2D(Collider2D collision)
    {
        //kiem tra quai
        if (collision.CompareTag("Enemy")) {
            Enemy enemy = collision.GetComponent<Enemy>();
            if (enemy != null) {
                enemy.TakeDamage(damage);
                GameObject blood=Instantiate(bloodPrefabs, transform.position,Quaternion.identity);
                Destroy(blood,1f);

            }
            Destroy(gameObject);//xoa hieu ung sauu 1s
        }
    }
}