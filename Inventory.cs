using Godot;
using System.Collections.Generic;

public class Inventory : Node
{
    [Export] public int Size = 20;

    public List<InventorySlotData> Slots = new List<InventorySlotData>();

    public override void _Ready()
    {
        for (int i = 0; i < Size; i++)
        {
            Slots.Add(new InventorySlotData());
        }
    }

    public bool AddItem(ItemData item, int amount)
    {
        if (item == null || amount <= 0)
        {
            return false;
        }

        int availableSpace = 0;

        foreach (InventorySlotData slot in Slots)
        {
            if (slot.IsEmpty)
            {
                if (item.Stackable)
                {
                    availableSpace += item.MaxStack;
                }
                else
                {
                    availableSpace += 1;
                }
            }
            else if (item.Stackable && slot.Item.Id == item.Id)
            {
                availableSpace += item.MaxStack - slot.Amount;
            }
        }

        if (availableSpace < amount)
        {
            return false;
        }

        if (item.Stackable)
        {
            foreach (InventorySlotData slot in Slots)
            {
                if (!slot.IsEmpty)
                {
                    if (slot.Item.Id == item.Id)
                    {
                        if (slot.Amount < item.MaxStack)
                        {
                            int spaceLeft = item.MaxStack - slot.Amount;
                            int amountToAdd = Mathf.Min(spaceLeft, amount);

                            slot.Amount += amountToAdd;
                            amount -= amountToAdd;

                            if (amount <= 0)
                            {
                                return true;
                            }
                        }
                    }
                }
            }
        }

        foreach (InventorySlotData slot in Slots)
        {
            if (slot.IsEmpty)
            {
                slot.Item = item;
                
                if (item.Stackable)
                {
                    int amountToAdd = Mathf.Min(item.MaxStack, amount);
                    slot.Amount = amountToAdd;
                    amount -= amountToAdd;

                    if (amount <= 0)
                    {
                        return true;
                    }
                }
                else
                {
                    slot.Amount = 1;
                    amount--;

                    if (amount <= 0)
                    {
                        return true;
                    }
                }
            }
        }

        return false;
    }

    public void PrintContents()
    {
        for (int i = 0; i < Slots.Count; i++)
        {
            InventorySlotData slot = Slots[i];

            if (slot.IsEmpty)
            {
                GD.Print($"Slot {i + 1}: empty");
            }
            else
            {
                GD.Print($"Slot {i + 1}: {slot.Item.DisplayName} x{slot.Amount}");
            }
        }
    }
}
