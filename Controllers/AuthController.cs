using Microsoft.AspNetCore.Mvc;
using Services;

namespace Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IBtgOAuthService _btgOAuthService;

        public AuthController(IBtgOAuthService btgOAuthService)
        {
            _btgOAuthService = btgOAuthService;
        }

        /// <summary>
        /// Retorna a URL de autorização do BTG para redirecionar o usuário
        /// </summary>
        [HttpGet("login")]
        public IActionResult GetLoginUrl()
        {
            var authorizationUrl = _btgOAuthService.GetAuthorizationUrl();
            return Ok(new { url = authorizationUrl });
        }

        /// <summary>
        /// Callback do OAuth - recebe o authorization code e troca por access token
        /// </summary>
        [HttpGet("callback")]
        public async Task<IActionResult> Callback([FromQuery] string code)
        {
            if (string.IsNullOrEmpty(code))
            {
                return BadRequest(new { error = "Authorization code not provided" });
            }

            var tokenResponse = await _btgOAuthService.ExchangeCodeForTokenAsync(code);

            if (tokenResponse == null)
            {
                return BadRequest(new { error = "Failed to exchange code for token" });
            }

            return Ok(tokenResponse);
        }

        /// <summary>
        /// Renova o access token usando o refresh token
        /// </summary>
        [HttpPost("refresh")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request)
        {
            if (string.IsNullOrEmpty(request.RefreshToken))
            {
                return BadRequest(new { error = "Refresh token not provided" });
            }

            var tokenResponse = await _btgOAuthService.RefreshTokenAsync(request.RefreshToken);

            if (tokenResponse == null)
            {
                return BadRequest(new { error = "Failed to refresh token" });
            }

            return Ok(tokenResponse);
        }
    }

    public record RefreshTokenRequest(string RefreshToken);
}
