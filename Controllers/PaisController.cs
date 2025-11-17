using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using PruebaTecnica.Model;
using PruebaTecnica.Model.Dtos;
using PruebaTecnica.Repository.IRepositorys;

namespace PruebaTecnica.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaisController : ControllerBase
    {

        private readonly IPaisRepository _paisRepository;
        private readonly IMapper _mapper;
        public PaisController(IPaisRepository paisRepository, IMapper mapper)
        {
            _paisRepository = paisRepository;
            _mapper = mapper;
        }


        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult getPaises()
        {
            var paises = _paisRepository.GetPaises();
            return Ok(paises);
        }


        [HttpGet("{id:int}", Name = "GetPais")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult getPais(int id)
        {
            var pais = _paisRepository.getPais(id);
            if (pais == null)
            {
                return NotFound($"El pais con el id {id} no existe ");
            }
            var paisResult = _mapper.Map<PaisDto>(pais);
            return Ok(paisResult);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult createPais([FromBody] PaisCreateDto paisCreateDto)
        {
            var exist = _paisRepository.ExistePais(paisCreateDto.Nombre);
            if (exist)
            {
                return BadRequest($"El pais que desea crear ya existe pruebe con otro nombre ");
            }
            var pais = new Pais()
            {
                Iniciales = paisCreateDto.Iniciales,
                Nombre = paisCreateDto.Nombre,
                CreateAt = DateTime.Now
            };
            var createPais = _paisRepository.CreatePais(pais);
            if (!createPais)
            {
                ModelState.AddModelError("CustomError", "Algo salio mal al momento de crear el pais ");
                return StatusCode(StatusCodes.Status500InternalServerError, ModelState);
            }

            return CreatedAtRoute("GetPais", new { id = pais.Id }, pais);
        }

        [HttpDelete("{id:int}", Name = "DeletePais")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult deletPais(int id)
        {
            var exist = _paisRepository.ExistePais(id);
            if (!exist)
            {
                return BadRequest($"El pais que desea eliminar no existe ");
            }
            var pais = _paisRepository.getPais(id);
            var paisDelete = _paisRepository.DeletePais(pais!);
            if (!paisDelete)
            {
                ModelState.AddModelError("CustomError", "Algo salio mal el pais no se pudo eliminar ");
                return StatusCode(StatusCodes.Status500InternalServerError, ModelState);
            }
            return NoContent();
        }

    }
}
