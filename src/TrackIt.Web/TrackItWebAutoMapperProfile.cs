using AutoMapper;
using TrackIt.Books;
using TrackIt.Products;

namespace TrackIt.Web;

public class TrackItWebAutoMapperProfile : Profile
{
    public TrackItWebAutoMapperProfile()
    {
        CreateMap<BookDto, CreateUpdateBookDto>();
        CreateMap<ProductDto, CreateUpdateProductDto>();
        
        //Define your object mappings here, for the Web project
    }
}
