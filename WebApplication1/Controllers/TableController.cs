using Microsoft.AspNetCore.Mvc;
using ReservasConsole.Data;
using ReservasConsole.Models;
using WebApplication1.DTOs;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/[controller]")]

public class TableController : ControllerBase
{
    private readonly ReservationContext _context;
    
    public TableController(ReservationContext context)
    {
        _context = context;
    }
    
    [HttpGet]
    public IActionResult GetAll()
    {
        var table = _context.Tables
            .Select(t => new TableDto
            {
                MesaNumero = t.TableNumber,
                Capacidade = t.TableCapacity,
                Reservada = t.Occupied,
            });
        
        return Ok(table);
    }
    
    [HttpGet("{id}")]
    
    public IActionResult GetById(int id)
    {
        var table = _context.Tables.Find(id);
        if (table == null) return NotFound("Mesa não encontrada");

        var tableDto = new TableDto
        {
            MesaNumero = table.TableNumber,
            Capacidade = table.TableCapacity,
            Reservada = table.Occupied,
        };
        
        return Ok(tableDto);
    }
    
    [HttpPost]
    
    public IActionResult Create(CreateTableDto dto)
    {
        var table = new Table
        {
            TableNumber = dto.NumeroMesa,
            TableCapacity = dto.Capacidade,
        };

        _context.Tables.Add(table);
        _context.SaveChanges();
        return CreatedAtAction(nameof(GetById), new { id = table.TableNumber}, table);
    }
    
    [HttpPut("{id}")]
    public IActionResult Update(int id, UpdateTableDto dto)
    {
        var existente = _context.Tables.Find(id);
        if (existente == null) return NotFound("Mesa não encontrada");

        existente.TableNumber = dto.NumeroMesa;
        existente.TableCapacity = dto.Capacidade;
        _context.SaveChanges();
        return NoContent();
    }
    
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var table = _context.Tables.Find(id);
        if (table == null) return NotFound();

        _context.Tables.Remove(table);
        _context.SaveChanges();
        return NoContent();
    }
}