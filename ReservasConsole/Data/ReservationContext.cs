using Microsoft.EntityFrameworkCore;
using ReservasConsole.Models;
using DotNetEnv;

namespace ReservasConsole.Data;

public class ReservationContext : DbContext
{
    public  ReservationContext()
    {
        
    }

    public ReservationContext(DbContextOptions<ReservationContext> options)
       : base(options)
    {
    }
    
    public DbSet<Costumer> Costumers { get; set; } 
    public DbSet<Table> Tables { get; set; }    
    public DbSet<Reservation> Reservations { get; set; }
    
    
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if  (!optionsBuilder.IsConfigured)
        {
            Env.Load();
            var CONNECTIONSTRING = Environment.GetEnvironmentVariable("CONNECTIONSTRING");
            Console.WriteLine(CONNECTIONSTRING);
            optionsBuilder.UseSqlServer(CONNECTIONSTRING);
        }
    }
}