using UnityEngine;
using UnityEngine.UI;

public class DragItem : MonoBehaviour
{
    public static DragItem instance;
    private Image myImage;

    private void Awake()
    {
        instance = this;
        myImage = GetComponent<Image>();
        myImage.enabled = false; // Mặc định ẩn đi, khi nào kéo mới hiện
    }

    // Hàm bật hình ảnh bay theo chuột
    public void StartDrag(Sprite itemSprite)
    {
        myImage.sprite = itemSprite;
        myImage.enabled = true;
        myImage.raycastTarget = false; // Rất quan trọng: Tắt cái này để chuột không bị lệch khi thả
    }

    // Hàm cập nhật vị trí theo chuột
    public void UpdatePosition()
    {
        transform.position = Input.mousePosition;
    }

    // Hàm ẩn hình ảnh khi thả chuột
    public void EndDrag()
    {
        myImage.enabled = false;
    }
}