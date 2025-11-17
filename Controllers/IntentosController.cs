using Microsoft.AspNetCore.Mvc;
using PruebaTecnica.Model;
using PruebaTecnica.Model.Dtos;
using PruebaTecnica.Repository.IRepositorys;

namespace PruebaTecnica.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IntentosController : ControllerBase
    {
        private readonly IIntentosRepository _intentosRepository;
        private readonly IDeportistasRepository _deportistaRepository;

        public IntentosController(IIntentosRepository intentosRepository, IDeportistasRepository deportistaRepository)
        {
            _intentosRepository = intentosRepository;
            _deportistaRepository = deportistaRepository;
        }

        // crear intentos 
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult createDeportista([FromBody] IntentosCreateDto intentosCreateDto)
        {

            var deportista = _deportistaRepository.getDeportista(intentosCreateDto.DeportistaId);
            if (deportista == null)
            {
                return BadRequest($"El deportista con el Id no existe  {intentosCreateDto.DeportistaId} verifique el que el pais exista ");
            }
            if (_intentosRepository.GetIntentos().Count(i => i.DeportistaId == intentosCreateDto.DeportistaId) >= 3)
            {
                return BadRequest($"El deportista con el Id  {intentosCreateDto.DeportistaId} ya tiene el maximo de intentos permitidos (3) ");
            }
            var intento = new Intentos()
            {
                DeportistaId = intentosCreateDto.DeportistaId,
                Envion = intentosCreateDto.Envion,
                Modalidad = "",
                Arranque = intentosCreateDto.Arranque,
                Deportista = deportista!,
            };
            var createIntento = _intentosRepository.CreateIntento(intento);
            if (!createIntento)
            {
                ModelState.AddModelError("CustomError", "Algo salio mal al momento de crear el intento  ");
                return StatusCode(StatusCodes.Status500InternalServerError, ModelState);
            }

            return CreatedAtRoute("GetIntento", new { id = deportista.Id }, intento);
        }

        //consultar intento por id

        [HttpGet("{id:int}", Name = "GetIntento")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult getIntento(int id)
        {
            var intento = _intentosRepository.getIntento(id);
            if (intento == null)
            {
                return NotFound($"El intento  con el id {id} no existe ");
            }
            return Ok(intento);
        }


        // consultar intentos 

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult getDeportistas()
        {
            var intentosAll = _intentosRepository.GetIntentos();
            return Ok(intentosAll);
        }


        // consultar resumen 

        [HttpGet("resumen")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult getResumen()
        {
            var resumen = _intentosRepository.getResumenIntentos();
            return Ok(resumen);
        }




    }
}
