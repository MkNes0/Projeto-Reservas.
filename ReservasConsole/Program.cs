using DotEnv;
using Microsoft.EntityFrameworkCore;
using ReservasConsole.Data;
using ReservasConsole.Models;
using DotNetEnv;


internal class Program
{
    static void CreateCostumers()
    {
        
        Console.Clear();
        Console.WriteLine("Digite o nome do Cliente");
        string costumerName = Console.ReadLine();
        
        Console.WriteLine("Digite a idade do Cliente ");
        string sage = Console.ReadLine();
        if (int.TryParse(sage, out int costumerAge))
        {
            Costumer costumer = new Costumer(costumerName, costumerAge);

            using (var db = new ReservationContext())
            {
                db.Costumers.Add(costumer);
                db.SaveChanges();
                Console.WriteLine("Cliente cadastrado com sucesso!");
            }
        }
        else
        {
            Console.WriteLine("Digite a Idade do Cliente corretamente em numeros");
        }
    }
    
    
    
    
    
    
    
    
    
    private static void Main(string[] args)
    {}
}