namespace ReservasConsole.Models;

public class Reservation
{
    public int Id { get; set; }
    public int CostumerId { get; set; }
    public Costumer Costumer { get; set; }
    public int TableNumber { get; set; }
    public Table Table { get; set; }
    
    public DateTime ReservationDate { get; set; }

    public Reservation()
    {}
}




