using Godot;

public class InventorySlot : Panel
{
    public InventorySlotData SlotData;
    public ItemData Item;
    public int Amount;
    public int SlotIndex;
    public Inventory PlayerInventory;

    public bool IsEmpty => Item == null || Amount <= 0;

    public void UpdateDisplay()
    {
        TextureRect icon = GetNode<TextureRect>("ItemIcon");

        if (SlotData == null || SlotData.IsEmpty)
        {
            icon.Texture = null;
            return;
        }

        icon.Texture = SlotData.Item.Icon;
    }
}
