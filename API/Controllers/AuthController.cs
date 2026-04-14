using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using API.Dtos;
using API.Helper;
using AutoMapper;
using Core.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<Usuario> _userManager;
        private readonly SignInManager<Usuario> _signInManager;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;
        protected ApiResponse _apiResponse;

        public AuthController(
            UserManager<Usuario> userManager, 
            SignInManager<Usuario> signInManager, 
            IConfiguration configuration,
            IMapper mapper)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _configuration = configuration;
            _mapper = mapper;
            _apiResponse = new ApiResponse();
        }

        [HttpPost("register")]
        public async Task<ActionResult<ApiResponse>> Register([FromBody] RegisterModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _apiResponse.isExitoso = false;
                    _apiResponse.ErrorMessage = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                    _apiResponse.httpStatusCode = HttpStatusCode.BadRequest;
                    return BadRequest(_apiResponse);
                }

                var user = new Usuario
                {
                    UserName = model.Email,
                    Email = model.Email,
                    Nombre = model.Nombre
                };

                var result = await _userManager.CreateAsync(user, model.Password);
                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, "Miembro"); // Default role
                    _apiResponse.Data = "User registered successfully";
                    _apiResponse.httpStatusCode = HttpStatusCode.OK;
                    return Ok(_apiResponse);
                }

                _apiResponse.isExitoso = false;
                _apiResponse.ErrorMessage = result.Errors.Select(e => e.Description).ToList();
                _apiResponse.httpStatusCode = HttpStatusCode.BadRequest;
                return BadRequest(_apiResponse);
            }
            catch (Exception ex)
            {
                _apiResponse.isExitoso = false;
                _apiResponse.ErrorMessage = new List<string> { ex.Message };
                _apiResponse.httpStatusCode = HttpStatusCode.InternalServerError;
                return StatusCode(500, _apiResponse);
            }
        }

        [HttpPost("login")]
        public async Task<ActionResult<ApiResponse>> Login([FromBody] LoginModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _apiResponse.isExitoso = false;
                    _apiResponse.ErrorMessage = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                    _apiResponse.httpStatusCode = HttpStatusCode.BadRequest;
                    return BadRequest(_apiResponse);
                }

                var user = await _userManager.FindByEmailAsync(model.Email);
                if (user == null) 
                {
                    _apiResponse.isExitoso = false;
                    _apiResponse.ErrorMessage.Add("Invalid credentials");
                    _apiResponse.httpStatusCode = HttpStatusCode.Unauthorized;
                    return Unauthorized(_apiResponse);
                }

                var result = await _signInManager.CheckPasswordSignInAsync(user, model.Password, false);
                if (!result.Succeeded) 
                {
                    _apiResponse.isExitoso = false;
                    _apiResponse.ErrorMessage.Add("Invalid credentials");
                    _apiResponse.httpStatusCode = HttpStatusCode.Unauthorized;
                    return Unauthorized(_apiResponse);
                }

                var token = GenerateJwtToken(user);
                
                var authDto = new AuthResponseDto
                {
                    Token = token,
                    Usuario = _mapper.Map<UsuarioDto>(user)
                };

                _apiResponse.Data = authDto;
                _apiResponse.httpStatusCode = HttpStatusCode.OK;
                return Ok(_apiResponse);
            }
            catch (Exception ex)
            {
                _apiResponse.isExitoso = false;
                _apiResponse.ErrorMessage = new List<string> { ex.Message };
                _apiResponse.httpStatusCode = HttpStatusCode.InternalServerError;
                return StatusCode(500, _apiResponse);
            }
        }

        private string GenerateJwtToken(Usuario user)
        {
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id),
                new Claim(JwtRegisteredClaimNames.Email, user.Email!),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.NameIdentifier, user.Id), // Crucial for GetUserId() everywhere
                new Claim(ClaimTypes.Name, user.Id) // Often used interchangeably
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:Secret"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["JWT:ValidIssuer"],
                audience: _configuration["JWT:ValidAudience"],
                claims: claims,
                expires: DateTime.Now.AddDays(7),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }

    public class RegisterModel
    {
        public string Nombre { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class LoginModel
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}