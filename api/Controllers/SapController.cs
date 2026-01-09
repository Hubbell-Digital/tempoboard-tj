using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using SAP.Middleware.Connector;
using Microsoft.Extensions.Logging;


namespace Tempoboard_tijuana_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SapController : ControllerBase
    {
        private readonly RfcDestination _dest;
        private readonly ILogger<SapController> _logger;

        public SapController(RfcDestination dest, ILogger<SapController> logger)
        {
            _dest = dest;
            _logger = logger;
        }

        [HttpGet("ping")]
        public IActionResult Ping()
        {
            try
            {
                var repo = _dest.Repository;
                var ping = repo.CreateFunction("RFC_PING");
                ping.Invoke(_dest);

                _logger.LogInformation("RFC_PING OK");
                return Ok(new { message = "Connection to SAP is successful" });
            }

            catch (RfcLogonException ex) // evaluates: user, password, profile, role, etc
            {
                _logger.LogError(ex, "Login Error");
                return StatusCode(401, new { error = "Login error", detail = ex.Message });
            }

            catch (RfcCommunicationException ex) // evaluates: network, host, system down, timeouts
            {
                _logger.LogError(ex, "Communication error");
                return StatusCode(503, new { error = "Communication error", detail = ex.Message });
            }

            catch (RfcAbapException ex) // remote module was executed but showed ABAP error
            {
                _logger.LogError(ex, "ABAP error");
                return StatusCode(500, new { error = "ABAP error", detail = ex.Message });
            }

            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error");
                return StatusCode(500, new { error = "Unexpected error", detail = ex.Message });
            }
        }
    }
}
