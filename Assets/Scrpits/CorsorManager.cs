using UnityEngine;

public class CorsorManager : MonoBehaviour
{
    [SerializeField] private Texture2D cursorNormal;//chuot luc binh thuong
    [SerializeField] private Texture2D cursorShoot;//chuot khi click ban
    [SerializeField] private Texture2D cursorReLoad;//chuot phai khi nap dan
    private Vector2 hotspot = new Vector2(16, 48);//diem cham cua cursorv
    void Start()
    {
        
        Cursor.SetCursor(cursorNormal, hotspot, CursorMode.Auto);
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Cursor.SetCursor(cursorShoot, hotspot, CursorMode.Auto);//khi chuot trai chuyen qua cursor
        }
        else if (Input.GetMouseButtonUp(0))
        {
            Cursor.SetCursor(cursorNormal, hotspot, CursorMode.Auto);//khi tha chuot chuyen ve trang thai binh thuong
        }
        if (Input.GetMouseButtonDown(1))

        {
            Cursor.SetCursor(cursorReLoad, hotspot, CursorMode.Auto);//khi chuot phai chuyen qua cursor
        }
        else if (Input.GetMouseButtonUp(1))
        {
            Cursor.SetCursor(cursorNormal, hotspot, CursorMode.Auto);//chuyen ve trang thai binh thuong khi hrt click chuot
        }
    }
}