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
    [Route("api/negocios/{negocioId}/[controller]")]
    [Authorize]
    public class CasaController : ControllerBase
    {
        private readonly IRepositorio<Casa> _casaRepositorio;
        private readonly IRepositorio<Negocio> _negocioRepositorio;
        private readonly IRepositorio<PermisoCasa> _permisoCasaRepositorio;
        private readonly IMapper _mapper;
        protected ApiResponse _apiResponse;

        public CasaController(
            IRepositorio<Casa> casaRepositorio,
            IRepositorio<Negocio> negocioRepositorio,
            IRepositorio<PermisoCasa> permisoCasaRepositorio,
            IMapper mapper)
        {
            _casaRepositorio = casaRepositorio;
            _negocioRepositorio = negocioRepositorio;
            _permisoCasaRepositorio = permisoCasaRepositorio;
            _mapper = mapper;
            _apiResponse = new ApiResponse();
        }

        private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        private async Task<bool> HasAccessToNegocio(int negocioId)
        {
            var userId = GetUserId();
            var negocio = await _negocioRepositorio.Get(n => n.Id == negocioId && n.CreadorId == userId);
            if (negocio != null) return true;

            var usuarioNegocio = await _negocioRepositorio.Get(n => n.Id == negocioId);
            return usuarioNegocio?.UsuarioNegocios?.Any(un => un.UsuarioId == userId) == true;
        }

        private async Task<bool> IsCreator(int negocioId)
        {
            var userId = GetUserId();
            var negocio = await _negocioRepositorio.Get(n => n.Id == negocioId && n.CreadorId == userId);
            return negocio != null;
        }

        private async Task<bool> HasPermission(int casaId, PermisoCasaTipo permission)
        {
            var userId = GetUserId();
            var permiso = await _permisoCasaRepositorio.Get(pc => pc.CasaId == casaId && pc.UsuarioId == userId);
            return permiso != null && (permiso.Permisos & permission) == permission;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse>> GetCasas(int negocioId, [FromQuery] string? sort = null)
        {
            try
            {
                if (!await HasAccessToNegocio(negocioId)) 
                {
                    _apiResponse.httpStatusCode = HttpStatusCode.Forbidden;
                    _apiResponse.isExitoso = false;
                    _apiResponse.ErrorMessage.Add("No tienes acceso a este negocio.");
                    return StatusCode(403, _apiResponse);
                }

                var userId = GetUserId();
                var isCreator = await IsCreator(negocioId);

                var spec = new CasaSpec(negocioId, sort);
                var casas = await _casaRepositorio.GetAllSpecification(spec);

                if (!isCreator)
                {
                    var permisos = await _permisoCasaRepositorio.GetAll(pc => pc.UsuarioId == userId);
                    var casaIdsPermitidas = permisos.Select(pc => pc.CasaId).ToList();
                    casas = casas.Where(c => casaIdsPermitidas.Contains(c.Id)).ToList();
                }

                _apiResponse.Data = _mapper.Map<List<CasaDto>>(casas);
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
        public async Task<ActionResult<ApiResponse>> GetCasa(int negocioId, int id)
        {
            try
            {
                if (!await HasAccessToNegocio(negocioId)) 
                {
                    _apiResponse.httpStatusCode = HttpStatusCode.Forbidden;
                    _apiResponse.isExitoso = false;
                    return StatusCode(403, _apiResponse);
                }

                var spec = new CasaSpec(id, negocioId);
                var casa = await _casaRepositorio.GetSpecification(spec);

                if (casa == null) 
                {
                    _apiResponse.httpStatusCode = HttpStatusCode.NotFound;
                    _apiResponse.isExitoso = false;
                    return NotFound(_apiResponse);
                }

                if (!await IsCreator(negocioId) && !await HasPermission(id, PermisoCasaTipo.Ver))
                {
                    _apiResponse.httpStatusCode = HttpStatusCode.Forbidden;
                    _apiResponse.isExitoso = false;
                    return StatusCode(403, _apiResponse);
                }

                _apiResponse.Data = _mapper.Map<CasaDto>(casa);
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
        public async Task<ActionResult<ApiResponse>> CreateCasa(int negocioId, [FromBody] CasaCreateDto casaDto)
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

                if (!await IsCreator(negocioId))
                {
                    _apiResponse.httpStatusCode = HttpStatusCode.Forbidden;
                    _apiResponse.isExitoso = false;
                    return StatusCode(403, _apiResponse);
                }

                var casa = _mapper.Map<Casa>(casaDto);
                casa.NegocioId = negocioId;
                
                await _casaRepositorio.Crear(casa);

                _apiResponse.Data = _mapper.Map<CasaDto>(casa);
                _apiResponse.httpStatusCode = HttpStatusCode.Created;
                return CreatedAtAction(nameof(GetCasa), new { negocioId, id = casa.Id }, _apiResponse);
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
        public async Task<ActionResult<ApiResponse>> UpdateCasa(int negocioId, int id, [FromBody] CasaCreateDto updatedCasaDto)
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

                var casa = await _casaRepositorio.Get(c => c.Id == id && c.NegocioId == negocioId);
                if (casa == null)
                {
                    _apiResponse.httpStatusCode = HttpStatusCode.NotFound;
                    _apiResponse.isExitoso = false;
                    return NotFound(_apiResponse);
                }

                if (!await IsCreator(negocioId) && !await HasPermission(id, PermisoCasaTipo.Editar))
                {
                    _apiResponse.httpStatusCode = HttpStatusCode.Forbidden;
                    _apiResponse.isExitoso = false;
                    return StatusCode(403, _apiResponse);
                }

                _mapper.Map(updatedCasaDto, casa);
                await _casaRepositorio.Update(casa);

                _apiResponse.Data = _mapper.Map<CasaDto>(casa);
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
        public async Task<ActionResult<ApiResponse>> DeleteCasa(int negocioId, int id)
        {
            try
            {
                if (!await IsCreator(negocioId))
                {
                    _apiResponse.httpStatusCode = HttpStatusCode.Forbidden;
                    _apiResponse.isExitoso = false;
                    return StatusCode(403, _apiResponse);
                }

                var casa = await _casaRepositorio.Get(c => c.Id == id && c.NegocioId == negocioId);
                if (casa == null)
                {
                    _apiResponse.httpStatusCode = HttpStatusCode.NotFound;
                    _apiResponse.isExitoso = false;
                    return NotFound(_apiResponse);
                }

                await _casaRepositorio.Remove(casa);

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

        [HttpPost("{id}/permisos")]
        public async Task<ActionResult<ApiResponse>> AssignPermisos(int negocioId, int id, [FromBody] AssignPermisoRequest request)
        {
            try
            {
                if (!await IsCreator(negocioId))
                {
                    _apiResponse.httpStatusCode = HttpStatusCode.Forbidden;
                    _apiResponse.isExitoso = false;
                    return StatusCode(403, _apiResponse);
                }

                var casa = await _casaRepositorio.Get(c => c.Id == id && c.NegocioId == negocioId);
                if (casa == null)
                {
                    _apiResponse.httpStatusCode = HttpStatusCode.NotFound;
                    _apiResponse.isExitoso = false;
                    return NotFound(_apiResponse);
                }

                var existing = await _permisoCasaRepositorio.Get(pc => pc.CasaId == id && pc.UsuarioId == request.TrabajadorId);
                if (existing != null)
                {
                    existing.Permisos = request.Permisos;
                    await _permisoCasaRepositorio.Update(existing);
                }
                else
                {
                    var permiso = new PermisoCasa { UsuarioId = request.TrabajadorId, CasaId = id, Permisos = request.Permisos };
                    await _permisoCasaRepositorio.Crear(permiso);
                }

                _apiResponse.Data = "Permisos asignados exitosamente.";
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
    }

    public class AssignPermisoRequest
    {
        public string TrabajadorId { get; set; } = string.Empty;
        public PermisoCasaTipo Permisos { get; set; }
    }
}