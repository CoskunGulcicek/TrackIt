using AutoMapper;
using TrackIt.Books;
using TrackIt.Products;

namespace TrackIt;

public class TrackItApplicationAutoMapperProfile : Profile
{
    public TrackItApplicationAutoMapperProfile()
    {
        CreateMap<Book, BookDto>();
        CreateMap<CreateUpdateBookDto, Book>();

        CreateMap<Product, ProductDto>();
        CreateMap<CreateUpdateProductDto, Product>();

        /* You can configure your AutoMapper mapping configuration here.
         * Alternatively, you can split your mapping configurations
         * into multiple profile classes for a better organization. */
    }
}
