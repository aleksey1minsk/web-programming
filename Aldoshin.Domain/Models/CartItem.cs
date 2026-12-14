using Aldoshin.Domain.Entities;

namespace Aldoshin.Domain.Models;

public class CartItem
{
    public Dish Item { get; set; }
    public int Qty { get; set; }
}
