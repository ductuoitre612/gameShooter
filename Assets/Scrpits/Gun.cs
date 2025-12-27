using UnityEngine;

public class Gun : MonoBehaviour
{
   private float rotateOffset = 180f;//xoay sung sung huong
    [SerializeField]private Transform firePos;//vi tri ban dan
    [SerializeField]private GameObject bulletPrefab;//prefab dan
    [SerializeField] private float shotDelay = 0.15f;//thoi gian delay moi lan ban
    private float nextShot;
    [SerializeField] private int maxAmmo=24;//dan max
    public int currentAmmo;
    [SerializeField]private Audio audio;//script am thanh
    void Start()
    {
        currentAmmo = maxAmmo;//gan dan=max khi game bat dau
    }

    
    void Update()
    {
        RotateGun();
        Shoot();
        Reload();
    }
    void RotateGun()
    {
        //neu mouse nam ngoai man hinh thi khong xoay sung 
        if(Input.mousePosition.x<0||Input.mousePosition.x>Screen.width|| Input.mousePosition.y < 0 || Input.mousePosition.y > Screen.height)
        {
            return;
        }
       //tinh huong tu xung den chuot
        Vector3 displacemet=transform.position-Camera.main.ScreenToWorldPoint(Input.mousePosition);
        float angle=Mathf.Atan2(displacemet.y,displacemet.x)*Mathf.Rad2Deg;
        //lat sung theo goc tinh duoc
        transform.rotation=Quaternion.Euler(0,0,angle+rotateOffset);
        //lat 
        if(angle>90||angle<-90)
        {
            transform.localScale=new Vector3(1,1,1);
        }
        else
        {
            transform.localScale=new Vector3(1,-1,1);
        }
    }
    //ban dan
    void Shoot() { 
        if(Input.GetMouseButtonDown(0) && currentAmmo>0 && Time.time>nextShot)
        {
            nextShot=Time.time+ shotDelay;
            Instantiate(bulletPrefab,firePos.position, firePos.rotation);
            currentAmmo--;//giam so luong dan 
            audio.PlayShootSound();
        }
    }
    //nap dan
    void Reload()
    {
        if (Input.GetMouseButtonDown(1) && currentAmmo < maxAmmo)
        {
            currentAmmo = maxAmmo;
            audio.PlayReloadSound();
        }
    }
}
