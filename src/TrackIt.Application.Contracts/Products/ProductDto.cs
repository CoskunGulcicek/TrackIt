using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace TrackIt.Products;

public class ProductDto : AuditedEntityDto<Guid>
{
    public string Name { get; set; }           
    public string SKU { get; set; }            
    public string Description { get; set; }    
    public decimal Price { get; set; }         
    public int StockQuantity { get; set; }     
}
