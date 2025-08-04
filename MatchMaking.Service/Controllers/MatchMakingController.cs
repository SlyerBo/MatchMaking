using Microsoft.AspNetCore.Mvc;
using MatchMaking.Service.Services;

[ApiController]
[Route("matchmaking")]
public class MatchMakingController : ControllerBase
{
    private readonly KafkaProducerService _kafkaProducer;
    private readonly MatchInfoStorage _storage;

    public MatchMakingController(KafkaProducerService kafkaProducer, MatchInfoStorage storage)
    {
        _kafkaProducer = kafkaProducer;
        _storage = storage;
    }

    [HttpPost("search")]
    public async Task<IActionResult> SearchMatch([FromQuery] string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            return BadRequest();

        await _kafkaProducer.SendMatchRequestAsync(userId);
        return NoContent();
    }

    [HttpGet("info")]
    public IActionResult GetMatchInfo([FromQuery] string userId)
    {
        var matchInfo = _storage.GetMatchByUserId(userId);
        if (matchInfo == null)
            return NotFound();

        return Ok(matchInfo);
    }
}