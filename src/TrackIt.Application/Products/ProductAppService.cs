using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrackIt.Books;
using TrackIt.Permissions;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace TrackIt.Products;

public class ProductAppService :
    CrudAppService<
        Product, //The Book entity
        ProductDto, //Used to show books
        Guid, //Primary key of the book entity
        PagedAndSortedResultRequestDto, //Used for paging/sorting
        CreateUpdateProductDto>, //Used to create/update a book
    IProductAppService //implement the IBookAppService
{
    public ProductAppService(IRepository<Product, Guid> repository)
        : base(repository)
    {
        GetPolicyName = TrackItPermissions.Products.Default;
        GetListPolicyName = TrackItPermissions.Products.Default;
        CreatePolicyName = TrackItPermissions.Products.Create;
        UpdatePolicyName = TrackItPermissions.Products.Edit;
        DeletePolicyName = TrackItPermissions.Products.Delete;
    }
}