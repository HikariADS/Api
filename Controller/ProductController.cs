using Microsoft.AspNetCore.Mvc;
using Application.Services;
using Api.DTOs;
using Api.Models;
using AutoMapper;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _service;
        private readonly IMapper _mapper;

        public ProductController(IProductService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        //GET: api/product
        [HttpGet]
        public IActionResult GetAll()
        {
            var products = _service.GetAll();

            var result = _mapper.Map<List<ProductDto>>(products);

            /*
            var result = products.Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Category = p.Category
            }).ToList();
            */

            return Ok(new
            {
                status = 200,
                message = "Lấy danh sách sản phẩm thành công",
                data = result
            });
        }

        //GET: api/product/{id}
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var product = _service.GetById(id);
            if (product == null)
            {
                return NotFound(new
                {
                    status = 404,
                    message = $"Không tìm thấy sản phẩm có ID = {id}"
                });
            }

            var dto = _mapper.Map<ProductDto>(product);

            /*
            var dto = new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                Category = product.Category
            };
            */
            return Ok(new
            {
                status = 200,
                message = "Lấy sản phẩm thành công",
                data = dto
            });
        }

        //POST: api/product
        [HttpPost]
        public IActionResult Create([FromBody] ProductDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var newProduct = _mapper.Map<Product>(dto);

            /*
            var newProduct = new Product
            {
                Id = dto.Id,
                Name = dto.Name,
                Price = dto.Price,
                Category = dto.Category
            };
            */

            _service.Add(newProduct);

            return Ok(new
            {
                status = 201,
                message = "Tạo sản phẩm thành công",
                data = dto
            });
        }

        //PUT: api/product/{id}
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] ProductDto dto)
        {
            var product = _service.GetById(id);
            if (product == null)
            {
                return NotFound(new
                {
                    status = 404,
                    message = $"Không tìm thấy sản phẩm có ID = {id}"
                });
            }

            _mapper.Map(dto, product);

            /*
            product.Name = dto.Name;
            product.Price = dto.Price;
            product.Category = dto.Category;
            */

            _service.Update(product);

            return Ok(new
            {
                status = 200,
                message = "Cập nhật sản phẩm thành công",
                data = dto
            });
        }

        //DELETE: api/product/{id}
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var product = _service.GetById(id);
            if (product == null)
            {
                return NotFound(new
                {
                    status = 404,
                    message = $"Không tìm thấy sản phẩm có ID = {id}"
                });
            }

            _service.Delete(id);

            return Ok(new
            {
                status = 200,
                message = "Xóa sản phẩm thành công"
            });
        }
    }
}
