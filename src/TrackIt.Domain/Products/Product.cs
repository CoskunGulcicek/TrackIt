using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrackIt.Books;
using Volo.Abp.Domain.Entities.Auditing;

namespace TrackIt.Products;

public class Product : AuditedAggregateRoot<Guid>
{
    public int ProductId { get; set; }           // Ürünün benzersiz kimliği
    public string Name { get; set; }             // Ürün adı
    public string SKU { get; set; }              // Stok kodu (Stock Keeping Unit)
    public string Description { get; set; }      // Ürünün açıklaması
    public decimal Price { get; set; }           // Ürünün fiyatı
    public int StockQuantity { get; set; }       // Mevcut stok miktarı    }
}