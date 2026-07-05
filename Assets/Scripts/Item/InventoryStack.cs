namespace Adbagture.Item
{
    public class InventoryStack
    {
        public ItemData Item { get; }
        public int Count { get; set; }

        public InventoryStack(ItemData item, int count)
        {
            Item = item;
            Count = count;
        }
    }
}
