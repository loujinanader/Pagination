using Microsoft.AspNetCore.Mvc;
using pagination.Models;
using pagination.Services;

namespace pagination
{
    [ApiController]
    [Route("API/Products")] //https://localhost:7004/API/Proucts
    public class ProudctsController: ControllerBase
    {
        private ProductsService _productsServices;
        public ProudctsController(ProductsService productsServices)
        {
            _productsServices=productsServices;
        }
        [HttpGet]
        public ActionResult GetProducts([FromQuery] ProductFilterParams pram)
        {
            var result = _productsServices.GetProducts(pram);
            return Ok(result);
        }

    }
}
