namespace ReservasConsole.Models;

public class Costumer
{
    public int Id { get; set; }
    public string CostumerName { get; set; }
    public int CostumerAge { get; set; }

    public Costumer(string costumerName, int costumerAge)
    {
        CostumerName = costumerName;
        CostumerAge = costumerAge;
    }
    public Costumer()
    {}
}