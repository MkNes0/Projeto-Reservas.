using Microsoft.AspNetCore.Mvc;
using ReservasConsole.Models;
using ReservasConsole.Data;
using WebApplication1.DTOs;
namespace WebApplication1.Controllers;



    [ApiController]
    [Route("api/[controller]")]

    public class CostumerController : ControllerBase
    {
        private readonly ReservationContext _context;
        
        public CostumerController(ReservationContext context)
        {
            _context = context;
        }
        
        [HttpGet]
        
        public IActionResult GetAll()
        {
            var costumers = _context.Costumers
                .Select(c => new CostumerDto
                {
                    NomeCliente = c.CostumerName,
                    Idade = c.CostumerAge,
                })
                .ToList();
            return Ok(costumers);
        }
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var costumer = _context.Costumers.Find(id);
            if (costumer == null) return NotFound("Cliente não encontrado");

            var costumerDto = new CostumerDto
            {
                NomeCliente = costumer.CostumerName,
                Idade = costumer.CostumerAge,
            };
            return Ok(costumerDto);
        }
        
        [HttpPost]
        public IActionResult Create(CreateCostumerDto dto)
        {
            var costumer = new Costumer
            {
                CostumerName = dto.NomeCliente,
                CostumerAge = dto.Idade
            };
            
            _context.Costumers.Add(costumer);
            _context.SaveChanges();
            return CreatedAtAction(nameof(GetById), new { id = costumer.Id }, costumer);
        }
        
        [HttpPut("{id}")]
        
        public IActionResult Update(int id, UpdateCostumerDto dto)
        {
            var existente  = _context.Costumers.Find(id);
            if (existente == null) return NotFound("Cliente não encontrado");

            existente.CostumerName = dto.Nome;
            existente.CostumerAge = dto.Idade;
            _context.SaveChanges();
            return NoContent();
        }
        
        [HttpDelete("{id}")]
        
        public IActionResult Delete(int id)
        {
            var costumer = _context.Costumers.Find(id);
            if (costumer == null) return NotFound();
            
            _context.Costumers.Remove(costumer);
            _context.SaveChanges();
            return NoContent();
        }
        
    }
