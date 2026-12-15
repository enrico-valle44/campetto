using Microsoft.EntityFrameworkCore;

namespace Campetto.Infrastructure.Persistence;

public sealed class CampettoDbContext(DbContextOptions<CampettoDbContext> options) : DbContext(options);
