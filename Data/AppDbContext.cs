using Microsoft.EntityFrameworkCore;
using InvestmentAiAssistant.Models;

namespace InvestmentAiAssistant.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<InvestmentDecision> Decisions => Set<InvestmentDecision>();
}