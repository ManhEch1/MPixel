using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager instance;
    public List<InventorySlot> allSlots;

    [Header("Kho đồ Random")]
    public ItemData[] possibleItems; 

    private void Awake() { instance = this; }

    // Đã thêm biến amountToAdd để biết mình nhặt 1 lúc bao nhiêu cái (mặc định là 1)
    public void AddItem(ItemData itemToAdd, int amountToAdd = 1)
    {
        // 1. NẾU CHO PHÉP CỘNG DỒN -> Đi tìm ô đang chứa đồ giống vậy để nhét thêm
        if (itemToAdd.isStackable)
        {
            foreach (InventorySlot slot in allSlots)
            {
                // Nếu tìm thấy cái bình máu, VÀ số lượng chưa vượt quá 99
                if (slot.currentItem == itemToAdd && slot.amount < itemToAdd.maxStackSize)
                {
                    slot.AddItemToSlot(itemToAdd, amountToAdd); // Cộng dồn vô
                    Debug.Log("Cộng dồn thành công: " + slot.amount + " cái " + itemToAdd.itemName);
                    return; // Nhét xong rồi thì kết thúc hàm
                }
            }
        }

        // 2. NẾU KHÔNG CỘNG DỒN ĐƯỢC (hoặc ô cộng dồn đã đầy 99/99) -> Đi tìm 1 ô trống mới
        foreach (InventorySlot slot in allSlots)
        {
            if (slot.currentItem == null) // Tìm thấy ô trống
            {
                slot.AddItemToSlot(itemToAdd, amountToAdd);
                Debug.Log("Mở ô mới cho: " + itemToAdd.itemName);
                return; // Kết thúc hàm
            }
        }
        
        Debug.Log("Túi đồ đã đầy! Không thể chứa thêm.");
    }
    
    // (Giữ nguyên hàm SortInventory cũ ở dưới này nhé)

    // Hàm này sinh ra CHỈ ĐỂ DÙNG CHO CÁI NÚT TEST TRÊN UI
    public void ButtonTestNhatDo(ItemData item)
    {
        AddItem(item, 1); // Ép cứng mỗi lần bấm là nhặt 1 cái
    }

    // 2. ĐỔI LẠI HÀM NÀY: Bốc thăm ngẫu nhiên thay vì nhặt đồ cố định
    public void ButtonTestNhatRandom()
    {
        // Kiểm tra xem bro đã bỏ đồ vào kho chưa
        if (possibleItems.Length > 0)
        {
            // Bốc đại 1 con số từ 0 đến số lượng đồ đang có
            int randomIndex = Random.Range(0, possibleItems.Length); 
            
            // Lấy món đồ tương ứng với con số vừa bốc
            ItemData randomItem = possibleItems[randomIndex];
            
            // Nhét vào túi
            AddItem(randomItem, 1);
        }
        else
        {
            Debug.Log("Chưa có đồ nào trong kho Random cả!");
        }
    }

    // Hàm này gọi khi bấm nút "Tất Cả"
    public void ShowAllItems()
    {
        foreach (InventorySlot slot in allSlots)
        {
            slot.gameObject.SetActive(true); // Bật tất cả các ô lên
        }
    }

    // Hàm này gọi khi bấm các Tab phân loại (Truyền vào số: 0=TieuHao, 1=NguyenLieu...)
    public void FilterItems(int typeIndex)
    {
        // Chuyển con số thành kiểu ItemType
        ItemType filterType = (ItemType)typeIndex;

        foreach (InventorySlot slot in allSlots)
        {
            // Nếu ô này CÓ ĐỒ và ĐÚNG LOẠI -> Hiện ô đó lên
            if (slot.currentItem != null && slot.currentItem.itemType == filterType)
            {
                slot.gameObject.SetActive(true);
            }
            // Nếu không đúng loại, hoặc là ô trống -> Tắt giấu nó đi
            else
            {
                slot.gameObject.SetActive(false);
            }
        }
    }
}