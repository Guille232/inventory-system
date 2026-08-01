using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SalesController : ControllerBase
{
    private readonly ISaleService _saleService;

    public SalesController(ISaleService saleService)
    {
        _saleService = saleService;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        var sales = _saleService.GetAll();
        return Ok(sales);
    }

    [HttpPost]
    public IActionResult Create([FromBody] CreateSaleDto dto)
    {
        try
        {
            var created = _saleService.Create(dto);
            return Ok(created);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}