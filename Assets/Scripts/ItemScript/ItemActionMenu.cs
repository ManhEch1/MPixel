using UnityEngine;
using TMPro;

public class ItemActionMenu : MonoBehaviour
{
    public static ItemActionMenu instance; // Để gọi từ mọi nơi

    public GameObject menuPanel;          // Kéo cái ActionMenuPanel vào đây
    public TextMeshProUGUI itemInfoText;  // Kéo cái chữ ItemInfoText vào đây

    private InventorySlot selectedSlot;   // Ghi nhớ xem đang bấm vào ô đồ nào

    private void Awake()
    {
        instance = this;
        menuPanel.SetActive(false); // Vào game là phải giấu bảng này đi ngay
    }

    // Hàm gọi khi click vào 1 món đồ trong túi
    public void OpenMenu(InventorySlot slot)
    {
        selectedSlot = slot; // Nhớ lại ô vừa bấm
        
        // Hiện tên đồ lên bảng
        itemInfoText.text = "Vật phẩm: " + slot.currentItem.itemName; 
        
        menuPanel.SetActive(true); // Bật bảng lên

        // Đẩy cái bảng ra ngay cạnh con chuột cho xịn
        menuPanel.transform.position = Input.mousePosition + new Vector3(80, -50, 0); 
    }

    public void CloseMenu()
    {
        menuPanel.SetActive(false);
        selectedSlot = null;
    }

    // --- CÁC NÚT CHỨC NĂNG ---

public void OnClickUse()
    {
        if (selectedSlot != null)
        {
            Debug.Log("BOT: Đã dùng 1 cái " + selectedSlot.currentItem.itemName);
            
            // Xóa dòng selectedSlot.ClearSlot(); cũ đi và thay bằng:
            selectedSlot.DecreaseAmount(1); 
            
            CloseMenu(); // Dùng xong thì tắt Menu đi
        }
    }

    public void OnClickDrop()
    {
        if (selectedSlot != null)
        {
            Debug.Log("BOT: Đã vứt 1 cái " + selectedSlot.currentItem.itemName);
            selectedSlot.DecreaseAmount(1); // Chỉ vứt 1 cái
            CloseMenu();
        }
    }

    public void OnClickSell()
    {
        if (selectedSlot != null)
        {
            Debug.Log("BOT: Đã bán 1 cái " + selectedSlot.currentItem.itemName);
            selectedSlot.DecreaseAmount(1); // Chỉ bán 1 cái
            CloseMenu();
        }
    }
}