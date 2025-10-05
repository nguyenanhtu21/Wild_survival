public class ItemStack
{
    public ItemData itemData;
    public int quantity;

    public ItemStack(ItemData data, int qty)
    {
        itemData = data;
        quantity = qty;
    }
}
