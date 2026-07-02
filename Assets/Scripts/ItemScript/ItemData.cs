using UnityEngine;

// Phân loại 3 cấp độ cơ bản
public enum ItemRarity { Thuong, Hiem, HuyenThoai } 
public enum ItemType { TieuHao, NguyenLieu, VuKhi, TrangBi }

[CreateAssetMenu(fileName = "New Item", menuName = "HeroStupic/Item")]
public class ItemData : ScriptableObject
{
    public string itemName;
    public Sprite icon;
    [TextArea] public string description; 
    
    [Header("Cấu hình Cộng Dồn")]
    public bool isStackable;     
    public int maxStackSize = 99; 

    [Header("Cấu hình Độ Hiếm")]
    public ItemRarity rarity;          // Chọn độ hiếm
    public Color rarityColor = Color.white; // Chọn màu viền tương ứng

    [Header("Phân loại")]
    public ItemType itemType;
}