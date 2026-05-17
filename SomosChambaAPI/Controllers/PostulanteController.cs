using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SomosChambaAPI.Business;
using SomosChambaAPI.Models;

namespace SomosChambaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostulanteController : ControllerBase
    {
        private readonly PostulanteBusiness _postulanteBusiness;
        public PostulanteController(PostulanteBusiness postulanteBusiness)
        {
            _postulanteBusiness = postulanteBusiness;
        }

        [HttpPost("registrar")]
        public IActionResult RegistrarPostulante([FromBody] PostulanteRegistroModel postulante_registro_model)
        {
            try
            {
                postulante_registro_model.id = _postulanteBusiness.RegistrarPostulante(postulante_registro_model);
                return Ok(postulante_registro_model);
            }
            catch (ArgumentException ex)
            {
                // Capturar errores de validación de contraseña
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpGet("verificar-correo")]
        public IActionResult VerificarCorreoExistente([FromQuery] string correo)
        {
            try
            {
                bool existe = _postulanteBusiness.VerificarCorreoExistente(correo);
                return Ok(existe);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}
