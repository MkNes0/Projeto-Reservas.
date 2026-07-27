namespace WebApplication1.DTOs;

public class CreateReservationDto
{
    public int ClienteId { get; set; }
    public int NumeroMesa  { get; set; }
    public DateTime Data { get; set; }
}