using Microsoft.EntityFrameworkCore;
using MyCms.Domain.Entities;
using System.Collections.Generic;

namespace MyCms.Application.Abstractions;

public interface IAppDbContext
{
    DbSet<Post> Posts { get; }
    DbSet<Product> Products { get; }
    DbSet<Order> Orders { get; }
    DbSet<OrderItem> OrderItems { get; }
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
