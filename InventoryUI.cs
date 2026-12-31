using Godot;

public class InventoryUI : Control
{
    public Inventory PlayerInventory;
    public PackedScene SlotPreFab;
    public GridContainer GridContainer;

    public void RefreshSlots()
    {
        foreach (Node child in GridContainer.GetChildren())
        {
            if (child is InventorySlot slot)
            {
                slot.UpdateDisplay();
            }
        }
    }

    public override void _Ready()
    {
        PlayerInventory = GetNode<Inventory>("/root/World/Player/Inventory");

        SlotPreFab = GD.Load<PackedScene>("res://InventorySlot.tscn");

        GridContainer = GetNode<GridContainer>("PanelContainer/ScrollContainer/GridContainer");

        if (PlayerInventory == null)
        {
            GD.PrintErr("PlayerInventory is not assigned in InventoryUI.");
            return;
        }

        if (SlotPreFab == null)
        {
            GD.PrintErr("SlotPreFab is not assigned in InventoryUI.");
            return;
        }

        GridContainer.Columns = 5;
        GridContainer.RectMinSize = new Vector2(220, 180);

        GD.Print($"[DEBUG] Initializing inventory UI with {PlayerInventory.Size} slots.");
        for (int i = 0; i < PlayerInventory.Size; i++)
        {
            var slotInstance = SlotPreFab.Instance() as InventorySlot;

            if (slotInstance != null)
            {
                slotInstance.SlotIndex = i;
                slotInstance.SlotData = PlayerInventory.Slots[i];
                slotInstance.UpdateDisplay();
                slotInstance.Name = $"Slot{i + 1:00}";
                slotInstance.RectMinSize = new Vector2(40, 40);
                GridContainer.AddChild(slotInstance);
            }
            else
            {
                GD.PrintErr("Failed to instance InventorySlot from SlotPreFab.");
            }
        }

        GridContainer.QueueSort();
        GD.Print($"[DEBUG] Created {GridContainer.GetChildCount()} inventory slots.");
    }
}
