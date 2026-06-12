using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using ProductChatbot.Application.DTOs;
using ProductChatbot.Application.Services;
using ProductChatbot.Domain.Entities;
using ProductChatbot.Domain.Interfaces;
using ProductChatbot.Infrastructure.Repositories;

namespace ProductChatbot.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductRepository _products;
    private readonly IProductSearchService _search;
    private readonly IMapper _mapper;

    public ProductsController(IProductRepository products, IProductSearchService search, IMapper mapper)
    {
        _products = products;
        _search = search;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductDto>>> GetAll(CancellationToken ct)
    {
        var products = await _products.ListAllAsync(ct);
        return Ok(_mapper.Map<List<ProductDto>>(products.OrderBy(p => p.Name)));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ProductDto>> GetById(Guid id, CancellationToken ct)
    {
        var product = await _products.GetByIdAsync(id, ct);
        return product == null ? NotFound() : Ok(_mapper.Map<ProductDto>(product));
    }

    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<SearchResultDto>>> Search(
        [FromQuery] string q, [FromQuery] int? limit, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(q))
            return BadRequest(new { error = "Query parameter 'q' is required." });

        var results = await _search.SearchAsync(q, limit, ct);
        return Ok(results);
    }

    [HttpGet("categories")]
    public async Task<ActionResult<IEnumerable<string>>> GetCategories(CancellationToken ct)
        => Ok(await _products.GetCategoriesAsync(ct));

    [HttpGet("brands")]
    public async Task<ActionResult<IEnumerable<string>>> GetBrands(CancellationToken ct)
        => Ok(await _products.GetBrandsAsync(ct));
}
