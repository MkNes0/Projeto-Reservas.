namespace ReservasConsole.Models;

public class Table
{
    public int Id { get; set; }
    public int TableNumber { get; set; }
    public int TableCapacity { get; set; }

    public bool Occupied { get; set; }
    public DateTime OccupiedOn { get; set; }
    
    public Table(int  tableNumber, int tableCapacity)
    {
        TableNumber = tableNumber;
        TableCapacity = tableCapacity;
        Occupied = false;
    }

    public Table()
    {
    }
}