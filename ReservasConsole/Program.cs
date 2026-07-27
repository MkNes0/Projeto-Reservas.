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

    static void ListCostumers()
    {
        Console.Write("Lista de Clientes:");
        using (var db = new ReservationContext())
        {
            var costumers = db.Costumers.ToList();

            if (costumers.Count == 0)
            {
                Console.WriteLine("Nenhum Cliente foi encontrado!");
            }
            else
            {
                foreach (var c in costumers)
                {
                    Console.WriteLine($"{c.Id} - Nome: {c.CostumerName} -  Idade: {c.CostumerAge}");
                }
            }
            
        }
    }
    
    static void DeleteCostumer()
    {
        ListCostumers();
        Console.Write("Digite o ID do Cliente que deseja excluir: ");
        int id = int.Parse(Console.ReadLine());
        
        using (var db = new ReservationContext())
        {
            db.Costumers.Remove(db.Costumers.Find(id));
            db.SaveChanges();
            Console.WriteLine("Cliente excluido com sucesso!");
        }
    }
    
    static void CreateTable()
    {
        Console.WriteLine("Digite o numero da Mesa");
        if (int.TryParse(Console.ReadLine(), out int tableNumber))
        {
            Console.Write("Digite o numero de assentos: ");
            if(int.TryParse(Console.ReadLine(), out int tableCapacity))
            {
                using (var db = new ReservationContext())
                {
                    if (db.Tables.Any(t => t.TableNumber == tableNumber))
                    {
                        Console.WriteLine($"{tableNumber} Já está cadastrada!");
                        return;
                    }
                    
                    Table table = new Table(tableNumber, tableCapacity);
                    db.Tables.Add(table);
                    db.SaveChanges();
                    Console.WriteLine("Mesa cadastrada com sucesso!");
                }
            }
        }
        
    }
    
    static void ListTables()
    {
        Console.Write("Lista de mesas:");
        using (var db = new ReservationContext())
        {
            var tables = db.Tables.ToList();
            if (tables.Count == 0)
            {
                Console.WriteLine("Nenhuma Mesa foi encontrado!");
            }
            else 
            {
                foreach (var t in tables)
                {
                    string status = t.Occupied ? "Reservada" : "Disponivel";
                    Console.WriteLine("------------------------");
                    Console.WriteLine($"Mesa:  {t.TableNumber}");
                    Console.WriteLine($"Status:  {status}");
                    Console.WriteLine($"");
                    
                }
            }
        }
    }
    
    static void DeleteTable()
    {
        ListTables();
        Console.Write("Digite o numero da Mesa: ");
        if (int.TryParse(Console.ReadLine(), out int tableNumber))
        {
            using (var db = new ReservationContext())
            {
                var table = db.Tables.FirstOrDefault(t => t.TableNumber == tableNumber);
                if (table == null)
                {
                    Console.WriteLine("Nenhuma Mesa foi encontrado!");
                    return;
                }
                
                if (table.Occupied)
                {
                    Console.WriteLine($"Mesa{table.TableNumber} está Reservada e não pode ser deletada.");
                    return;
                }
                
                db.Tables.Remove(table);
                db.SaveChanges();
                
                Console.WriteLine("Mesa Removida com sucesso!");
                
            }
        }
    }
    
    static void CreateReservation()
    {
        Console.WriteLine("Digite o ID do cliente que deseja reservar");
        if (int.TryParse(Console.ReadLine(), out int costumerID))
        {
            Console.Write("Digite qual o Numero da Mesa que deseja reservar: ");
            if (int.TryParse(Console.ReadLine(), out int tableNumber))
            {
                Console.WriteLine("Digite para quando deseja reservar (dd/mm HH:mm)");
                
                string input = Console.ReadLine();
                using (var db = new ReservationContext())
                {
                    DateTime reservationDate;
                    
                    if (DateTime.TryParseExact(input, "dd/MM HH:mm", null, System.Globalization.DateTimeStyles.None, out DateTime date))
                    { 
                        reservationDate = new DateTime(DateTime.Now.Year, date.Month, date.Day, date.Hour, date.Minute, 0);
                    }
                    else
                    {
                        Console.WriteLine("Data Invalida!");
                        return;
                    }
                    var costumer = db.Costumers.Find(costumerID);
                    var table = db.Tables.FirstOrDefault(t => t.TableNumber == tableNumber);
                    
                    if (costumer == null)
                    {
                        Console.WriteLine("Cliente não foi encontrado!");
                        return;
                    }
                    
                    if (table == null)
                    {
                        Console.WriteLine("Nenhuma Mesa foi encontrado!");
                        return;
                    }
                    
                    if  (table.Occupied)
                    {
                        Console.WriteLine("Mesa já está reservada, tente outra mesa.");
                        return;
                    }


                    var reservartion = new Reservation
                    {
                        CostumerId = costumer.Id,
                        TableNumber = tableNumber,
                        Costumer = costumer,
                        Table = table,
                        ReservationDate = reservationDate,
                    };
                    table.Occupied = true;
                    
                    db.Reservations.Add(reservartion);
                    db.SaveChanges();
                    
                    Console.WriteLine($"Mesa {table.TableNumber} reservada com sucesso!");
                }
            }
        }
    }
    
    static void ListReservations()
    {
        Console.WriteLine("Lista de Reservas:");
        using (var db = new ReservationContext())
        {
            var reservations = db.Reservations.Include(r => r.Costumer).Include(r => r.Table).ToList();
            if(reservations.Count == 0)
            {
                Console.WriteLine("Não Há nenhuma Reserva no momento");
                return;
            }
            
            foreach (var r in reservations)
            {
                Console.WriteLine($"Mesa: {r.TableNumber} ");
                Console.WriteLine($"Cliente: {r.Costumer.CostumerName} ");
                Console.WriteLine($"Data: {r.ReservationDate} ");
            }
        }
    }

    

    private static void Main(string[] args)
    {
        Menu();
    }
    
    static void Menu()
    {
        bool repeat = true;
        
        while (repeat)
        {
            Console.WriteLine("Menu");
            Console.WriteLine("1 - Criar Clientes");
            Console.WriteLine("2 - Listar Clientes");
            Console.WriteLine("3 - Deletar Clientes");
            Console.WriteLine("4 - Criar Mesas");
            Console.WriteLine("5 - Listar Mesas");
            Console.WriteLine("6 - Remover Mesas");
            Console.WriteLine("7 - Criar Reserva");
            Console.WriteLine("8 - Listar Reservas");
            Console.WriteLine("0 - Sair");
        
            if(int.TryParse(Console.ReadLine(), out int result))
            {
                switch (result)
                {
                    case 1:
                        Console.Clear();
                        CreateCostumers();
                        break;
                    case 2:
                        Console.Clear();
                        ListCostumers();
                        break;
                    case 3:
                        Console.Clear();
                        DeleteCostumer();
                        break;
                    case 4:
                        Console.Clear();
                        CreateTable();
                        break;
                    case 5:
                        Console.Clear();
                        ListTables();
                        break;
                    case 6:
                        Console.Clear();
                        DeleteTable();
                        break;
                    case 7:
                        Console.Clear();
                        CreateReservation();
                        break;
                    case 8:
                        Console.Clear();
                        ListReservations();
                        break;
                    case 0:
                        Console.Clear();
                        repeat = false;
                        break;
                    default:
                        Console.WriteLine("Selecione uma das opções");
                        break;
                }
            }
        }
    }
}