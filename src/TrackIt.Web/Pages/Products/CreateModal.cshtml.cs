using System.Threading.Tasks;
using TrackIt.Products;
using Microsoft.AspNetCore.Mvc;

namespace TrackIt.Web.Pages.Products
{
    public class CreateModalModel : TrackItPageModel
    {
        [BindProperty]
        public CreateUpdateProductDto Product { get; set; }

        private readonly IProductAppService _productAppService;

        public CreateModalModel(IProductAppService productAppService)
        {
            _productAppService = productAppService;
        }

        public void OnGet()
        {
            Product = new CreateUpdateProductDto();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            await _productAppService.CreateAsync(Product);
            return NoContent();
        }
    }
}