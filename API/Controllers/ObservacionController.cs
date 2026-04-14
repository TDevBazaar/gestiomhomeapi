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
    public class ObservacionController : ControllerBase
    {
        private readonly IRepositorio<Observacion> _observacionRepositorio;
        private readonly IRepositorio<Negocio> _negocioRepositorio;
        private readonly IRepositorio<PermisoCasa> _permisoCasaRepositorio;
        private readonly IMapper _mapper;
        protected ApiResponse _apiResponse;

        public ObservacionController(
            IRepositorio<Observacion> observacionRepositorio,
            IRepositorio<Negocio> negocioRepositorio,
            IRepositorio<PermisoCasa> permisoCasaRepositorio,
            IMapper mapper)
        {
            _observacionRepositorio = observacionRepositorio;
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
        public async Task<ActionResult<ApiResponse>> GetObservaciones(int negocioId, int casaId, [FromQuery] string? sort = null)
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

                var spec = new ObservacionSpec(casaId, sort);
                var observaciones = await _observacionRepositorio.GetAllSpecification(spec);

                _apiResponse.Data = _mapper.Map<List<ObservacionDto>>(observaciones);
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
        public async Task<ActionResult<ApiResponse>> GetObservacion(int negocioId, int casaId, int id)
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

                var spec = new ObservacionSpec(id, casaId);
                var observacion = await _observacionRepositorio.GetSpecification(spec);
                
                if (observacion == null) 
                {
                    _apiResponse.httpStatusCode = HttpStatusCode.NotFound;
                    _apiResponse.isExitoso = false;
                    return NotFound(_apiResponse);
                }

                _apiResponse.Data = _mapper.Map<ObservacionDto>(observacion);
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
        public async Task<ActionResult<ApiResponse>> CreateObservacion(int negocioId, int casaId, [FromBody] ObservacionCreateDto dto)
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
                
                if (!await IsCreator(negocioId) && !await HasPermission(casaId, PermisoCasaTipo.GestionarObservaciones)) 
                {
                    _apiResponse.httpStatusCode = HttpStatusCode.Forbidden;
                    _apiResponse.isExitoso = false;
                    return StatusCode(403, _apiResponse);
                }

                var userId = GetUserId();
                var observacion = _mapper.Map<Observacion>(dto);
                observacion.CasaId = casaId;
                observacion.Autor = userId;
                observacion.Fecha = DateTime.UtcNow;
                
                await _observacionRepositorio.Crear(observacion);

                _apiResponse.Data = _mapper.Map<ObservacionDto>(observacion);
                _apiResponse.httpStatusCode = HttpStatusCode.Created;
                return CreatedAtAction(nameof(GetObservacion), new { negocioId, casaId, id = observacion.Id }, _apiResponse);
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
        public async Task<ActionResult<ApiResponse>> UpdateObservacion(int negocioId, int casaId, int id, [FromBody] ObservacionCreateDto updatedDto)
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
                
                if (!await IsCreator(negocioId) && !await HasPermission(casaId, PermisoCasaTipo.GestionarObservaciones)) 
                {
                    _apiResponse.httpStatusCode = HttpStatusCode.Forbidden;
                    _apiResponse.isExitoso = false;
                    return StatusCode(403, _apiResponse);
                }

                var observacion = await _observacionRepositorio.Get(o => o.Id == id && o.CasaId == casaId);
                if (observacion == null) 
                {
                    _apiResponse.httpStatusCode = HttpStatusCode.NotFound;
                    _apiResponse.isExitoso = false;
                    return NotFound(_apiResponse);
                }

                _mapper.Map(updatedDto, observacion);
                await _observacionRepositorio.Update(observacion);

                _apiResponse.Data = _mapper.Map<ObservacionDto>(observacion);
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
        public async Task<ActionResult<ApiResponse>> DeleteObservacion(int negocioId, int casaId, int id)
        {
            try
            {
                if (!await HasAccessToNegocio(negocioId)) 
                {
                    _apiResponse.httpStatusCode = HttpStatusCode.Forbidden;
                    _apiResponse.isExitoso = false;
                    return StatusCode(403, _apiResponse);
                }
                
                if (!await IsCreator(negocioId) && !await HasPermission(casaId, PermisoCasaTipo.GestionarObservaciones)) 
                {
                    _apiResponse.httpStatusCode = HttpStatusCode.Forbidden;
                    _apiResponse.isExitoso = false;
                    return StatusCode(403, _apiResponse);
                }

                var observacion = await _observacionRepositorio.Get(o => o.Id == id && o.CasaId == casaId);
                if (observacion == null) 
                {
                    _apiResponse.httpStatusCode = HttpStatusCode.NotFound;
                    _apiResponse.isExitoso = false;
                    return NotFound(_apiResponse);
                }

                await _observacionRepositorio.Remove(observacion);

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