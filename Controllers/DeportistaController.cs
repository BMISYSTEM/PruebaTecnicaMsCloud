using Microsoft.AspNetCore.Mvc;
using PruebaTecnica.Model;
using PruebaTecnica.Model.Dtos;
using PruebaTecnica.Repository.IRepositorys;

namespace PruebaTecnica.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DeportistaController : ControllerBase
    {
        private readonly IDeportistasRepository _deportistaRepository;
        private readonly IPaisRepository _paisRepository;

        public DeportistaController(IDeportistasRepository deportistaRepository, IPaisRepository paisRepository)
        {
            _deportistaRepository = deportistaRepository;
            _paisRepository = paisRepository;
        }


        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult getDeportistas()
        {
            var deportistasAll = _deportistaRepository.GetDeportistas();
            return Ok(deportistasAll);
        }


        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult createDeportista([FromBody] DeportistaDto deportistaDto)
        {
            var exist = _deportistaRepository.ExistDeportista(deportistaDto.Nombre);
            if (exist)
            {
                return BadRequest($"El Deportista  que desea crear ya existe pruebe con otro nombre ");
            }
            var pais = _paisRepository.getPais(deportistaDto.PaisId);
            if (pais == null)
            {
                return BadRequest($"El Pais con el Id {deportistaDto.PaisId} verifique el que el pais exista ");
            }
            var deportista = new Deportista()
            {
                Nombre = deportistaDto.Nombre,
                PaisId = deportistaDto.PaisId,
                CreateAt = DateTime.Now,
                Pais = pais!
            };
            var createPais = _deportistaRepository.CreateDeportista(deportista);
            if (!createPais)
            {
                ModelState.AddModelError("CustomError", "Algo salio mal al momento de crear el Deportista ");
                return StatusCode(StatusCodes.Status500InternalServerError, ModelState);
            }

            return CreatedAtRoute("GetDeportista", new { id = deportista.Id }, deportista);
        }



        [HttpDelete("{id:int}", Name = "DeleteDeportista")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult deleteDeportista(int id)
        {
            var exist = _deportistaRepository.ExistDeportista(id);
            if (!exist)
            {
                return BadRequest($"El Deportista  que desea eliminar no existe ");
            }
            var deportista = _deportistaRepository.getDeportista(id);
            var deportistaDelete = _deportistaRepository.DeleteDeportista(deportista!);
            if (!deportistaDelete)
            {
                ModelState.AddModelError("CustomError", "Algo salio mal el Deportista  no se pudo eliminar ");
                return StatusCode(StatusCodes.Status500InternalServerError, ModelState);
            }
            return NoContent();
        }






        [HttpGet("{id:int}", Name = "GetDeportista")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult getDeportista(int id)
        {
            var deportista = _deportistaRepository.getDeportista(id);
            if (deportista == null)
            {
                return NotFound($"El Deportista  con el id {id} no existe ");
            }
            return Ok(deportista);
        }

    }
}
