using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReservasConsole.Data;
using ReservasConsole.Models;
using WebApplication1.DTOs;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/[controller]")]

public class ReservationController : ControllerBase
{
    private readonly ReservationContext _context;
    public ReservationController(ReservationContext context)
    {
        _context = context;
    }

    [HttpGet]
    public ActionResult GetAll()
    {
        var reservation = _context.Reservations
            .Include(r => r.Costumer)
            .Include(r => r.Table)
            .Select(r => new ReservationDto
            {
                Cliente = r.Costumer.CostumerName,
                NumeroMesa = r.Table.TableNumber,
                Data = r.ReservationDate
            }).ToList();
        
            return Ok(reservation);
    }
    
    [HttpGet("{id}")]
    public ActionResult GetById(int id)
    {
        var reservation = _context.Reservations
            .Include(r => r.Costumer)
            .Include(r => r.Table)
            .FirstOrDefault(r => r.Id == id);
        if (reservation == null) return NotFound("Reserva não encontrada");

        var reservatioDto = new ReservationDto
        {
            Cliente = reservation.Costumer.CostumerName,
            NumeroMesa = reservation.Table.TableNumber,
            Data = reservation.ReservationDate

        };
        return Ok(reservatioDto);
    }
    
    [HttpPost]
    public ActionResult Create(CreateReservationDto dto)
    {
        var costumerExist = _context.Costumers.Any(c => c.Id == dto.ClienteId);
        if (!costumerExist) return BadRequest("Cliente não encontrado");

        var tableExist = _context.Tables.FirstOrDefault(t => t.Id == dto.NumeroMesa);
        if (tableExist == null) return BadRequest("Mesa não encontrada");

        var duplicatedReservation = _context.Reservations.Any(r => r.TableNumber == dto.NumeroMesa && r.ReservationDate == dto.Data);
        if (duplicatedReservation) return Conflict("Já existe reserva para esta mesa neste horário");

        var reservation = new Reservation
        {
            CostumerId = dto.ClienteId,
            TableNumber = dto.NumeroMesa,
            ReservationDate = dto.Data
        };

        _context.Reservations.Add(reservation);
        _context.SaveChanges();
        return CreatedAtAction("GetById", new { id = reservation.Id }, reservation);
    }
    
    [HttpDelete("{id}")]
    public ActionResult Delete(int id)
    {
        var reservation = _context.Reservations.Find(id);
        if (reservation == null) return NotFound();

        _context.Reservations.Remove(reservation);
        _context.SaveChanges();
        return NoContent();
    }
}