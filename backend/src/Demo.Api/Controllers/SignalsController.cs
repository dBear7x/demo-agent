using Demo.Api.Contracts;
using Demo.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Demo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class SignalsController : ControllerBase
{
    private readonly SignalGeneratorService _generator;

    public SignalsController(SignalGeneratorService generator) => _generator = generator;

    /// <summary>Generates 10 superposed sines, stores the signal, returns samples + id.</summary>
    [HttpPost("generate")]
    [ProducesResponseType(typeof(GenerateSignalResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<GenerateSignalResponse>> Generate(CancellationToken cancellationToken)
    {
        var record = await _generator.GenerateAndSaveAsync(cancellationToken);
        return Ok(new GenerateSignalResponse
        {
            SignalId = record.Id,
            CreatedAtUtc = record.CreatedAtUtc,
            SampleCount = record.Samples.Count,
            Samples = record.Samples
        });
    }
}
