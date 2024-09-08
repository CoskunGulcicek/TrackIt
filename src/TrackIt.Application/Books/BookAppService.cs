using System;
using TrackIt.Permissions;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace TrackIt.Books;

public class BookAppService :
    CrudAppService<
        Book, //The Book entity
        BookDto, //Used to show books
        Guid, //Primary key of the book entity
        PagedAndSortedResultRequestDto, //Used for paging/sorting
        CreateUpdateBookDto>, //Used to create/update a book
    IBookAppService //implement the IBookAppService
{
    public BookAppService(IRepository<Book, Guid> repository)
        : base(repository)
    {
        GetPolicyName = TrackItPermissions.Books.Default;
        GetListPolicyName = TrackItPermissions.Books.Default;
        CreatePolicyName = TrackItPermissions.Books.Create;
        UpdatePolicyName = TrackItPermissions.Books.Edit;
        DeletePolicyName = TrackItPermissions.Books.Delete;
    }
}