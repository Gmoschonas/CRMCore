using CRM.API.Models;
using CRM.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CRM.API.Controllers
{
    // Controller for managing products
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductRepository productRepository;

        // Constructor injecting product repository
        public ProductController(IProductRepository productRepository)
        {
            this.productRepository = productRepository;
        }

        // Endpoint for retrieving all products
        [Authorize]
        [HttpGet]
        public async Task<ActionResult> GetAllProduct()
        {
            try
            {
                return Ok(await productRepository.GetAllProduct());
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error retrieving data from the database");
            }
        }

        // Endpoint for retrieving a product by ID
        [Authorize]
        [HttpGet("{id:int}")]
        public async Task<ActionResult<product>> GetProduct(int productId)
        {
            try
            {
                var result = await productRepository.GetProduct(productId);

                if (result == null)
                {
                    return NotFound();
                }

                return result;
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error retrieving data from the database");
            }
        }

        // Endpoint for creating a new product
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<product>> CreateProduct(product product)
        {
            try
            {
                if (product == null)
                    return BadRequest();

                var emp = await productRepository.GetProduct(product.ProductId);

                if (emp != null)
                {
                    ModelState.AddModelError("Email", "Product email already in use");
                    return BadRequest(ModelState);
                }

                var createdProduct = await productRepository.AddProduct(product);

                return CreatedAtAction(nameof(GetProduct),
                    new { productId = createdProduct.ProductId }, createdProduct);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error creating new product record");
            }
        }

        // Endpoint for updating a product
        [Authorize]
        [HttpPut("{id:int}")]
        public async Task<ActionResult<product>> UpdateProduct(int id, product product)
        {
            try
            {
                if (id != product.ProductId)
                    return BadRequest("Product ID mismatch");

                var productToUpdate = await productRepository.GetProduct(id);

                if (productToUpdate == null)
                {
                    return NotFound($"Product with Id = {id} not found");
                }

                return await productRepository.UpdateProduct(product);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error updating product record");
            }
        }

        // Endpoint for deleting a product
        [Authorize]
        [HttpDelete("{id:int}")]
        public async Task<ActionResult> DeleteProduct(int id)
        {
            try
            {
                var productToDelete = await productRepository.GetProduct(id);

                if (productToDelete == null)
                {
                    return NotFound($"Product with Id = {id} not found");
                }

                await productRepository.DeleteProduct(id);

                return Ok($"Product with Id = {id} deleted");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error deleting product record");
            }
        }
    }
}
