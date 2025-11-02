namespace MyCms.Site.ViewModels;

public class CartVm
{
    public List<CartItemVm> Items { get; set; } = new();
}
public class CartItemVm
{
    public Guid ProductId { get; set; }
    public int Qty { get; set; }
}
