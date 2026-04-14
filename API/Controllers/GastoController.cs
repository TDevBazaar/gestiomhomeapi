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
    [Route("api/negocios/{negocioId}/casas/{casaId}/[controller]")]
    [Authorize]
    public class GastoController : ControllerBase
    {
        private readonly IRepositorio<Gasto> _gastoRepositorio;
        private readonly IRepositorio<Negocio> _negocioRepositorio;
        private readonly IRepositorio<PermisoCasa> _permisoCasaRepositorio;
        private readonly IMapper _mapper;
        protected ApiResponse _apiResponse;

        public GastoController(
            IRepositorio<Gasto> gastoRepositorio,
            IRepositorio<Negocio> negocioRepositorio,
            IRepositorio<PermisoCasa> permisoCasaRepositorio,
            IMapper mapper)
        {
            _gastoRepositorio = gastoRepositorio;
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
        public async Task<ActionResult<ApiResponse>> GetGastos(int negocioId, int casaId, [FromQuery] string? categoria = null, [FromQuery] string? estado = null, [FromQuery] string? sort = null)
        {
            try
            {
                if (!await HasAccessToNegocio(negocioId)) 
                {
                    _apiResponse.httpStatusCode = HttpStatusCode.Forbidden;
                    _apiResponse.isExitoso = false;
                    return StatusCode(403, _apiResponse);
                }
                
                if (!await IsCreator(negocioId) && !await HasPermission(casaId, PermisoCasaTipo.Ver)) 
                {
                    _apiResponse.httpStatusCode = HttpStatusCode.Forbidden;
                    _apiResponse.isExitoso = false;
                    return StatusCode(403, _apiResponse);
                }

                var spec = new GastoSpec(casaId, categoria, estado, sort);
                var gastos = await _gastoRepositorio.GetAllSpecification(spec);

                _apiResponse.Data = _mapper.Map<List<GastoDto>>(gastos);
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
        public async Task<ActionResult<ApiResponse>> GetGasto(int negocioId, int casaId, int id)
        {
            try
            {
                if (!await HasAccessToNegocio(negocioId)) 
                {
                    _apiResponse.httpStatusCode = HttpStatusCode.Forbidden;
                    _apiResponse.isExitoso = false;
                    return StatusCode(403, _apiResponse);
                }
                
                if (!await IsCreator(negocioId) && !await HasPermission(casaId, PermisoCasaTipo.Ver)) 
                {
                    _apiResponse.httpStatusCode = HttpStatusCode.Forbidden;
                    _apiResponse.isExitoso = false;
                    return StatusCode(403, _apiResponse);
                }

                var spec = new GastoSpec(id, casaId);
                var gasto = await _gastoRepositorio.GetSpecification(spec);
                
                if (gasto == null) 
                {
                    _apiResponse.httpStatusCode = HttpStatusCode.NotFound;
                    _apiResponse.isExitoso = false;
                    return NotFound(_apiResponse);
                }

                _apiResponse.Data = _mapper.Map<GastoDto>(gasto);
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
        public async Task<ActionResult<ApiResponse>> CreateGasto(int negocioId, int casaId, [FromBody] GastoCreateDto gastoDto)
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
                
                if (!await HasAccessToNegocio(negocioId)) 
                {
                    _apiResponse.httpStatusCode = HttpStatusCode.Forbidden;
                    _apiResponse.isExitoso = false;
                    return StatusCode(403, _apiResponse);
                }
                
                if (!await IsCreator(negocioId) && !await HasPermission(casaId, PermisoCasaTipo.GestionarGastos)) 
                {
                    _apiResponse.httpStatusCode = HttpStatusCode.Forbidden;
                    _apiResponse.isExitoso = false;
                    return StatusCode(403, _apiResponse);
                }

                var gasto = _mapper.Map<Gasto>(gastoDto);
                gasto.CasaId = casaId;
                gasto.FechaRegistrada = DateTime.Now;
                
                await _gastoRepositorio.Crear(gasto);

                _apiResponse.Data = _mapper.Map<GastoDto>(gasto);
                _apiResponse.httpStatusCode = HttpStatusCode.Created;
                return CreatedAtAction(nameof(GetGasto), new { negocioId, casaId, id = gasto.Id }, _apiResponse);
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
        public async Task<ActionResult<ApiResponse>> UpdateGasto(int negocioId, int casaId, int id, [FromBody] GastoCreateDto updatedGastoDto)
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
                
                if (!await HasAccessToNegocio(negocioId)) 
                {
                    _apiResponse.httpStatusCode = HttpStatusCode.Forbidden;
                    _apiResponse.isExitoso = false;
                    return StatusCode(403, _apiResponse);
                }
                
                if (!await IsCreator(negocioId) && !await HasPermission(casaId, PermisoCasaTipo.GestionarGastos)) 
                {
                    _apiResponse.httpStatusCode = HttpStatusCode.Forbidden;
                    _apiResponse.isExitoso = false;
                    return StatusCode(403, _apiResponse);
                }

                var gasto = await _gastoRepositorio.Get(g => g.Id == id && g.CasaId == casaId);
                if (gasto == null) 
                {
                    _apiResponse.httpStatusCode = HttpStatusCode.NotFound;
                    _apiResponse.isExitoso = false;
                    return NotFound(_apiResponse);
                }

                _mapper.Map(updatedGastoDto, gasto);
                await _gastoRepositorio.Update(gasto);

                _apiResponse.Data = _mapper.Map<GastoDto>(gasto);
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
        public async Task<ActionResult<ApiResponse>> DeleteGasto(int negocioId, int casaId, int id)
        {
            try
            {
                if (!await HasAccessToNegocio(negocioId)) 
                {
                    _apiResponse.httpStatusCode = HttpStatusCode.Forbidden;
                    _apiResponse.isExitoso = false;
                    return StatusCode(403, _apiResponse);
                }
                
                if (!await IsCreator(negocioId) && !await HasPermission(casaId, PermisoCasaTipo.GestionarGastos)) 
                {
                    _apiResponse.httpStatusCode = HttpStatusCode.Forbidden;
                    _apiResponse.isExitoso = false;
                    return StatusCode(403, _apiResponse);
                }

                var gasto = await _gastoRepositorio.Get(g => g.Id == id && g.CasaId == casaId);
                if (gasto == null) 
                {
                    _apiResponse.httpStatusCode = HttpStatusCode.NotFound;
                    _apiResponse.isExitoso = false;
                    return NotFound(_apiResponse);
                }

                await _gastoRepositorio.Remove(gasto);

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
}