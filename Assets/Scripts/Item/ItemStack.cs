namespace Adbagture.Item
{
    public class ItemStack
    {
        public ItemData Item { get; }
        public int Count { get; set; }

        public ItemStack(ItemData item, int count)
        {
            Item = item;
            Count = count;
        }
    }
}
