using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YourProjectName.Services.StockService.Domain.StockWriteModel;
public class StockWriteModel
{
    public Guid StockId { get; set; }
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
    private StockWriteModel()
    {
        
    }
    public StockWriteModel(Guid productId)
    {
        StockId = Guid.NewGuid();
        ProductId = productId;
        Quantity = 0;
    }

    public void Increase(int amount)
    {
        Quantity += amount;
    }

    public void Decrease(int amount)
    {
        if(Quantity < amount)
        {
            throw new Exception("Yetersiz Stok (StockWriteModel.cs sınıfında)");
        }

        Quantity -= amount;
    }

    public bool IsLowStock()
    {
        return Quantity < 5;
    }

}
