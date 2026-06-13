using Microsoft.AspNetCore.Mvc;
using UnitConversion.API.Models;
using UnitConversion.API.Services;

namespace UnitConversion.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ConversionController : ControllerBase
{
    private readonly IConversionService _service;

    public ConversionController(IConversionService service)
    {
        _service = service;
    }

    [HttpPost]
    public IActionResult Convert(ConversionRequestDto request)
    {
        var result = _service.Convert(
            request.Category,
            request.FromUnit,
            request.ToUnit,
            request.Value);

        return Ok(new ConversionResponseDto
        {
            Category = request.Category,
            FromUnit = request.FromUnit,
            ToUnit = request.ToUnit,
            InputValue = request.Value,
            ConvertedValue = result
        });
    }
}