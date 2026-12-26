using Barotrauma;
using Barotrauma.Items.Components;

namespace MedkitsAssorted;

internal sealed class OpenKit
{
    public required Inventory.SlotReference Slot;
    public required ItemContainer Container;
    public float? Width;
}
