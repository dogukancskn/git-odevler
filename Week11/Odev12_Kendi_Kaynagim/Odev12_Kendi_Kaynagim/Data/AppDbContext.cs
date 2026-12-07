using System;
using KendiKaynagim.Models;
using Microsoft.EntityFrameworkCore;

namespace KendiKaynagim.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<EquipmentLoan> EquipmentLoans => Set<EquipmentLoan>();
}
