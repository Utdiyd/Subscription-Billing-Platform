using BillingPlatform.Domain.Interfaces;
using BillingPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BillingPlatform.Infrastructure.Repositories;

// T is the entity type — Plan, Customer, Subscription etc.
// This single class handles GetById, GetAll, Add, Update, Delete
// for ALL entities — no need to repeat these 5 methods in every repository
public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    protected readonly AppDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public GenericRepository(AppDbContext context)
    {
        _context = context;
        // DbSet<T> gives us direct access to the table for entity T
        _dbSet = context.Set<T>();
    }

    // Fetch single record by primary key
    public async Task<T?> GetByIdAsync(Guid id)
    {
        return await _dbSet.FindAsync(id);
    }

    // Fetch all records from the table
    public async Task<IEnumerable<T>> GetAllAsync()
    {
        return await _dbSet.ToListAsync();
    }

    // Insert a new record
    public async Task AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
        await _context.SaveChangesAsync();
    }

    // Update an existing record
    // EF Core tracks changes automatically — just mark as Modified and save
    public async Task UpdateAsync(T entity)
    {
        _dbSet.Update(entity);
        await _context.SaveChangesAsync();
    }

    // Delete a record
    public async Task DeleteAsync(T entity)
    {
        _dbSet.Remove(entity);
        await _context.SaveChangesAsync();
    }
}