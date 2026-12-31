using Godot;

public class InventorySlot : Panel
{
    public InventorySlotData SlotData;
    public InventoryUI OwnerUI;
    public ItemData Item;
    public int Amount;
    public int SlotIndex;
    public Inventory PlayerInventory;

    public bool IsEmpty => Item == null || Amount <= 0;

    public void UpdateDisplay()
    {
        TextureRect icon = GetNode<TextureRect>("ItemIcon");
        Label amountLabel = GetNode<Label>("StackAmount");

        if (SlotData == null || SlotData.IsEmpty)
        {
            icon.Texture = null;
            amountLabel.Text = "";
            amountLabel.Visible = false;
            return;
        }

        icon.Texture = SlotData.Item.Icon;
        amountLabel.Visible = SlotData.Amount > 1;
        amountLabel.Text = SlotData.Amount > 1 ? $"x{SlotData.Amount}" : "";
    }

    public override void _GuiInput(InputEvent @event)
    {
        if (OwnerUI == null || SlotData == null)
            return;

        if (@event is InputEventMouseButton mouseEvent && mouseEvent.Pressed && mouseEvent.ButtonIndex == (int)ButtonList.Left)
        {
            OwnerUI.ShowSelectedItem(SlotData);
        }
    }

}
