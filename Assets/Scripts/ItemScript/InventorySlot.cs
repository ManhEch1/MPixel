using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class InventorySlot : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler
{
    [Header("UI Của Ô Đồ")]
    public Image rarityBorder; // <--- Kéo cái RarityBorder vào đây
    public Image itemIcon;
    public TextMeshProUGUI amountText;

    [Header("Thông tin hiện tại")]
    public ItemData currentItem;
    public int amount;

    public void AddItemToSlot(ItemData newItem, int count)
    {
        currentItem = newItem;
        amount += count; 
        
        // Cập nhật Hình ảnh và Viền màu
        itemIcon.sprite = currentItem.icon;
        itemIcon.enabled = true;
        rarityBorder.color = currentItem.rarityColor;
        rarityBorder.enabled = true;
        
        UpdateSlotUI();
    }

    public void SetItemInSlot(ItemData newItem, int count)
    {
        currentItem = newItem;
        amount = count; 
        
        // Cập nhật Hình ảnh và Viền màu
        itemIcon.sprite = currentItem.icon;
        itemIcon.enabled = true;
        rarityBorder.color = currentItem.rarityColor;
        rarityBorder.enabled = true;
        
        UpdateSlotUI();
    }

    public void UpdateSlotUI()
    {
        if (currentItem != null && amount > 1)
        {
            amountText.text = amount.ToString();
            amountText.enabled = true;
        }
        else
        {
            amountText.enabled = false;
        }
    }

    public void DecreaseAmount(int count)
    {
        amount -= count;
        if (amount <= 0) ClearSlot();
        else UpdateSlotUI();
    }

    public void ClearSlot()
    {
        currentItem = null;
        amount = 0;
        
        itemIcon.sprite = null;
        itemIcon.enabled = false;
        
        rarityBorder.enabled = false; // Tắt cái viền đi khi hết đồ
        amountText.enabled = false;
    }

    // --- KÉO THẢ GIỮ NGUYÊN NHƯ CŨ ---
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (currentItem != null)
        {
            DragItem.instance.StartDrag(currentItem.icon);
            itemIcon.color = new Color(1, 1, 1, 0.5f); 
            rarityBorder.color = new Color(rarityBorder.color.r, rarityBorder.color.g, rarityBorder.color.b, 0.5f); // Làm mờ viền
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (currentItem != null) DragItem.instance.UpdatePosition();
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        DragItem.instance.EndDrag();
        if (currentItem != null)
        {
            itemIcon.color = new Color(1, 1, 1, 1f);
            rarityBorder.color = new Color(rarityBorder.color.r, rarityBorder.color.g, rarityBorder.color.b, 1f); // Sáng viền lại
        }
    }

    public void OnDrop(PointerEventData eventData)
    {
        InventorySlot droppedSlot = eventData.pointerDrag.GetComponent<InventorySlot>();

        if (droppedSlot != null && droppedSlot != this) 
        {
            ItemData tempItem = this.currentItem;
            int tempAmount = this.amount;

            if (droppedSlot.currentItem != null) this.SetItemInSlot(droppedSlot.currentItem, droppedSlot.amount);
            else this.ClearSlot();

            if (tempItem != null) droppedSlot.SetItemInSlot(tempItem, tempAmount);
            else droppedSlot.ClearSlot();
        }
    }

    public void OnUseItemButton()
    {
        if (currentItem != null) ItemActionMenu.instance.OpenMenu(this);
    }
}