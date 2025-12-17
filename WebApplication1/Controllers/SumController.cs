using System.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SumController : ControllerBase
    {
        private readonly ISumService _sumService;
        private readonly ILogger<SumController> _logger;

        public SumController(ISumService sumService, ILogger<SumController> logger)
        {
            _sumService = sumService;
            _logger = logger;
        }

        [HttpGet("for/{n}")]
        public IActionResult SumWithFor(int n)
        {
            if (n <= 0)
                return BadRequest("n must be > 0");

            try
            {
                var sw = Stopwatch.StartNew();

                var result = _sumService.CalculateWithFor(n);

                sw.Stop();
                _logger.LogInformation($"FOR | n={n} | time={sw.ElapsedMilliseconds}ms");

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in FOR method");
                return StatusCode(500);
            }
        }

        [HttpGet("while/{n}")]
        public IActionResult SumWithWhile(int n) {
            if (n <= 0)
                return BadRequest("n must be > 0");
            try
            {
                var sw = Stopwatch.StartNew();

                var result = _sumService.CalculateWithWhile(n);

                sw.Stop();
                _logger.LogInformation($"WHILE | n={n} | time={sw.ElapsedMilliseconds}ms");

                return Ok(result);
            }
            catch (Exception ex) {
                _logger.LogError("Error in while method", ex);
                return StatusCode(500);
            }
        }

        [HttpGet("LINQ/{n}")]
        public IActionResult SumWithLINQ(int n)
        {
            if (n <= 0)
                return BadRequest("n must be > 0");
            try
            {
                var sw = Stopwatch.StartNew();

                var result = _sumService.CalculateWithLinq(n);

                sw.Stop();
                _logger.LogInformation($"LINQ | n={n} | time={sw.ElapsedMilliseconds}ms");

                return Ok(result);
            }
            catch (Exception ex) {
                _logger.LogError("Error in LINQ method", ex);
                return StatusCode(500);
            }
        }
    }
}
