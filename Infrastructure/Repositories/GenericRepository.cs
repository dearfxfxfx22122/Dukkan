using Application.Interfaces;
using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Dukkan.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : BaseClass
{
    protected readonly DbContext _context;
    protected readonly DbSet<T> _set;

    public GenericRepository(DbContext context)
    {
        _context = context;
        _set = context.Set<T>();
    }

    public virtual async Task<IReadOnlyList<T>> GetAllAsync()
        => await _set.ToListAsync();

    public virtual async Task<T?> GetByIdAsync(int id)
        => await _set.FindAsync(id);

    public async Task<T> AddAsync(T entity)
    {
        await _set.AddAsync(entity);
        return entity;
    }

    public void Update(T entity) => _set.Update(entity);
    public void Delete(T entity) => _set.Remove(entity);
    public Task<int> SaveChangesAsync() => _context.SaveChangesAsync();
}
