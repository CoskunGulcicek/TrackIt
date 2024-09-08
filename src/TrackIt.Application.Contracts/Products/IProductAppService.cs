using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace TrackIt.Products;

public interface IProductAppService :
ICrudAppService< 
    ProductDto, 
    Guid, 
    PagedAndSortedResultRequestDto, 
    CreateUpdateProductDto> 
{

}