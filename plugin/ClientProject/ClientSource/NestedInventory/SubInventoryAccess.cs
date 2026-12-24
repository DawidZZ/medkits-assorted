using System.Reflection;
using Barotrauma;

namespace MedkitsAssorted;

internal static class SubInventoryAccess
{
    private delegate void ShowSubInventoryFn(CharacterInventory inventory, Inventory.SlotReference slotRef, float deltaTime,
        Camera cam, List<Inventory.SlotReference> hideSubInventories, bool isEquippedSubInventory);

    private static readonly ShowSubInventoryFn? ShowSubInventory =
        Reflect.Method<ShowSubInventoryFn>(typeof(CharacterInventory), "ShowSubInventory");

    private static readonly FieldInfo? HideSubInventoriesField = Reflect.Field(typeof(CharacterInventory), "hideSubInventories");
    private static readonly FieldInfo? HighlightedSubInventorySlotsField = Reflect.Field(typeof(Inventory), "highlightedSubInventorySlots");

    public static bool Available => ShowSubInventory != null && HideSubInventoriesField != null && HighlightedSubInventorySlotsField != null;

    public static void Show(CharacterInventory inventory, Inventory.SlotReference slot, float deltaTime, Camera cam) =>
        ShowSubInventory!(inventory, slot, deltaTime, cam, HideSubInventories(), false);

    public static void RemoveHighlight(Inventory.SlotReference slot) => HighlightedSubInventorySlots().Remove(slot);

    private static List<Inventory.SlotReference> HideSubInventories() =>
        (List<Inventory.SlotReference>)HideSubInventoriesField!.GetValue(null)!;

    private static HashSet<Inventory.SlotReference> HighlightedSubInventorySlots() =>
        (HashSet<Inventory.SlotReference>)HighlightedSubInventorySlotsField!.GetValue(null)!;
}
