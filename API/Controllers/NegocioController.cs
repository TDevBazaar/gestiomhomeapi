using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Threading.Tasks;
using API.Dtos;
using API.Helper;
using AutoMapper;
using Core.Interfaces;
using Core.Model;
using Core.Specification;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class NegocioController : ControllerBase
    {
        private readonly IRepositorio<Negocio> _negocioRepositorio;
        private readonly IRepositorio<UsuarioNegocio> _usuarioNegocioRepositorio;
        private readonly IRepositorio<Usuario> _usuarioRepositorio;
        private readonly IRepositorio<PermisoCasa> _permisoCasaRepositorio;
        private readonly IMapper _mapper;
        protected ApiResponse _apiResponse;

        public NegocioController(
            IRepositorio<Negocio> negocioRepositorio,
            IRepositorio<UsuarioNegocio> usuarioNegocioRepositorio,
            IRepositorio<Usuario> usuarioRepositorio,
            IRepositorio<PermisoCasa> permisoCasaRepositorio,
            IMapper mapper)
        {
            _negocioRepositorio = negocioRepositorio;
            _usuarioNegocioRepositorio = usuarioNegocioRepositorio;
            _usuarioRepositorio = usuarioRepositorio;
            _permisoCasaRepositorio = permisoCasaRepositorio;
            _mapper = mapper;
            _apiResponse = new ApiResponse();
        }

        private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        private async Task<bool> IsCreator(int negocioId)
        {
            var userId = GetUserId();
            var negocio = await _negocioRepositorio.Get(n => n.Id == negocioId && n.CreadorId == userId);
            return negocio != null;
        }

        private async Task<bool> HasAccessToNegocio(int negocioId)
        {
            var userId = GetUserId();
            var negocio = await _negocioRepositorio.Get(n => n.Id == negocioId && n.CreadorId == userId);
            if (negocio != null) return true;

            var usuarioNegocio = await _usuarioNegocioRepositorio.Get(un => un.NegocioId == negocioId && un.UsuarioId == userId);
            return usuarioNegocio != null;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse>> GetNegocios([FromQuery] string? sort = null)
        {
            try
            {
                var userId = GetUserId();
                var spec = new NegocioSpec(userId, sort);
                var negocios = await _negocioRepositorio.GetAllSpecification(spec);

                _apiResponse.Data = _mapper.Map<List<NegocioDto>>(negocios);
                _apiResponse.httpStatusCode = HttpStatusCode.OK;
            }
            catch (Exception ex)
            {
                _apiResponse.isExitoso = false;
                _apiResponse.ErrorMessage = new List<string> { ex.Message };
                _apiResponse.httpStatusCode = HttpStatusCode.InternalServerError;
                return StatusCode(500, _apiResponse);
            }
            return Ok(_apiResponse);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse>> GetNegocio(int id)
        {
            try
            {
                if (!await HasAccessToNegocio(id)) 
                {
                    _apiResponse.httpStatusCode = HttpStatusCode.Forbidden;
                    _apiResponse.isExitoso = false;
                    return StatusCode(403, _apiResponse);
                }
                
                var spec = new NegocioSpec(id);
                var negocio = await _negocioRepositorio.GetSpecification(spec);
                
                if (negocio == null) 
                {
                    _apiResponse.httpStatusCode = HttpStatusCode.NotFound;
                    _apiResponse.isExitoso = false;
                    return NotFound(_apiResponse);
                }

                _apiResponse.Data = _mapper.Map<NegocioDto>(negocio);
                _apiResponse.httpStatusCode = HttpStatusCode.OK;
            }
            catch (Exception ex)
            {
                _apiResponse.isExitoso = false;
                _apiResponse.ErrorMessage = new List<string> { ex.Message };
                _apiResponse.httpStatusCode = HttpStatusCode.InternalServerError;
                return StatusCode(500, _apiResponse);
            }
            return Ok(_apiResponse);
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse>> CreateNegocio([FromBody] NegocioCreateDto negocioDto)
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

                var negocio = _mapper.Map<Negocio>(negocioDto);
                negocio.CreadorId = GetUserId();
                
                await _negocioRepositorio.Crear(negocio);

                _apiResponse.Data = _mapper.Map<NegocioDto>(negocio);
                _apiResponse.httpStatusCode = HttpStatusCode.Created;
                return CreatedAtAction(nameof(GetNegocio), new { id = negocio.Id }, _apiResponse);
            }
            catch (Exception ex)
            {
                _apiResponse.isExitoso = false;
                _apiResponse.ErrorMessage = new List<string> { ex.Message };
                _apiResponse.httpStatusCode = HttpStatusCode.InternalServerError;
                return StatusCode(500, _apiResponse);
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse>> UpdateNegocio(int id, [FromBody] NegocioCreateDto updatedNegocioDto)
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

                if (!await IsCreator(id)) 
                {
                    _apiResponse.httpStatusCode = HttpStatusCode.Forbidden;
                    _apiResponse.isExitoso = false;
                    return StatusCode(403, _apiResponse);
                }

                var negocio = await _negocioRepositorio.Get(n => n.Id == id);
                if (negocio == null) 
                {
                    _apiResponse.httpStatusCode = HttpStatusCode.NotFound;
                    _apiResponse.isExitoso = false;
                    return NotFound(_apiResponse);
                }

                _mapper.Map(updatedNegocioDto, negocio);
                await _negocioRepositorio.Update(negocio);

                _apiResponse.Data = _mapper.Map<NegocioDto>(negocio);
                _apiResponse.httpStatusCode = HttpStatusCode.OK;
            }
            catch (Exception ex)
            {
                _apiResponse.isExitoso = false;
                _apiResponse.ErrorMessage = new List<string> { ex.Message };
                _apiResponse.httpStatusCode = HttpStatusCode.InternalServerError;
                return StatusCode(500, _apiResponse);
            }
            return Ok(_apiResponse);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse>> DeleteNegocio(int id)
        {
            try
            {
                if (!await IsCreator(id)) 
                {
                    _apiResponse.httpStatusCode = HttpStatusCode.Forbidden;
                    _apiResponse.isExitoso = false;
                    return StatusCode(403, _apiResponse);
                }

                var negocio = await _negocioRepositorio.Get(n => n.Id == id);
                if (negocio == null) 
                {
                    _apiResponse.httpStatusCode = HttpStatusCode.NotFound;
                    _apiResponse.isExitoso = false;
                    return NotFound(_apiResponse);
                }

                await _negocioRepositorio.Remove(negocio);

                _apiResponse.httpStatusCode = HttpStatusCode.NoContent;
            }
            catch (Exception ex)
            {
                _apiResponse.isExitoso = false;
                _apiResponse.ErrorMessage = new List<string> { ex.Message };
                _apiResponse.httpStatusCode = HttpStatusCode.InternalServerError;
                return StatusCode(500, _apiResponse);
            }
            return Ok(_apiResponse);
        }

        [HttpPost("{id}/trabajadores")]
        public async Task<ActionResult<ApiResponse>> AddTrabajador(int id, [FromBody] AddTrabajadorRequest request)
        {
            try
            {
                if (!await IsCreator(id)) 
                {
                    _apiResponse.httpStatusCode = HttpStatusCode.Forbidden;
                    _apiResponse.isExitoso = false;
                    return StatusCode(403, _apiResponse);
                }

                var negocio = await _negocioRepositorio.Get(n => n.Id == id);
                if (negocio == null) 
                {
                    _apiResponse.httpStatusCode = HttpStatusCode.NotFound;
                    _apiResponse.isExitoso = false;
                    return NotFound(_apiResponse);
                }

                var usuario = await _usuarioRepositorio.Get(u => u.Email == request.Email);
                if (usuario == null) 
                {
                    _apiResponse.httpStatusCode = HttpStatusCode.BadRequest;
                    _apiResponse.isExitoso = false;
                    _apiResponse.ErrorMessage.Add("User not found");
                    return BadRequest(_apiResponse);
                }

                var existing = await _usuarioNegocioRepositorio.Get(un => un.NegocioId == id && un.UsuarioId == usuario.Id);
                if (existing != null) 
                {
                    _apiResponse.httpStatusCode = HttpStatusCode.BadRequest;
                    _apiResponse.isExitoso = false;
                    _apiResponse.ErrorMessage.Add("User already added");
                    return BadRequest(_apiResponse);
                }

                var usuarioNegocio = new UsuarioNegocio { UsuarioId = usuario.Id, NegocioId = id };
                await _usuarioNegocioRepositorio.Crear(usuarioNegocio);

                foreach (var casaId in request.CasaIds)
                {
                    var permiso = new PermisoCasa { UsuarioId = usuario.Id, CasaId = casaId, Permisos = request.Permisos };
                    await _permisoCasaRepositorio.Crear(permiso);
                }

                _apiResponse.Data = "Trabajador añadido exitosamente.";
                _apiResponse.httpStatusCode = HttpStatusCode.OK;
            }
            catch (Exception ex)
            {
                _apiResponse.isExitoso = false;
                _apiResponse.ErrorMessage = new List<string> { ex.Message };
                _apiResponse.httpStatusCode = HttpStatusCode.InternalServerError;
                return StatusCode(500, _apiResponse);
            }
            return Ok(_apiResponse);
        }

        [HttpDelete("{id}/trabajadores/{trabajadorId}")]
        public async Task<ActionResult<ApiResponse>> RemoveTrabajador(int id, string trabajadorId)
        {
            try
            {
                if (!await IsCreator(id)) 
                {
                    _apiResponse.httpStatusCode = HttpStatusCode.Forbidden;
                    _apiResponse.isExitoso = false;
                    return StatusCode(403, _apiResponse);
                }

                var usuarioNegocio = await _usuarioNegocioRepositorio.Get(un => un.NegocioId == id && un.UsuarioId == trabajadorId);
                if (usuarioNegocio == null) 
                {
                    _apiResponse.httpStatusCode = HttpStatusCode.NotFound;
                    _apiResponse.isExitoso = false;
                    return NotFound(_apiResponse);
                }

                await _usuarioNegocioRepositorio.Remove(usuarioNegocio);

                var permisos = await _permisoCasaRepositorio.GetAll(pc => pc.UsuarioId == trabajadorId);
                foreach (var p in permisos.Where(p => p.Casa != null && p.Casa.NegocioId == id))
                {
                    await _permisoCasaRepositorio.Remove(p);
                }

                _apiResponse.httpStatusCode = HttpStatusCode.NoContent;
            }
            catch (Exception ex)
            {
                _apiResponse.isExitoso = false;
                _apiResponse.ErrorMessage = new List<string> { ex.Message };
                _apiResponse.httpStatusCode = HttpStatusCode.InternalServerError;
                return StatusCode(500, _apiResponse);
            }
            return Ok(_apiResponse);
        }
    }

    public class AddTrabajadorRequest
    {
        public string Email { get; set; } = string.Empty;
        public List<int> CasaIds { get; set; } = new List<int>();
        public PermisoCasaTipo Permisos { get; set; } = PermisoCasaTipo.Ver;
    }
}