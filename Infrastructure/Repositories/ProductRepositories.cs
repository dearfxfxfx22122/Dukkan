using Application.Interfaces;
using Domain.Models.ProductModel;
using Infrastructure.Data;
using Infrastructure.Dukkan.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;


namespace Infrastructure.Repositories
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        public ProductRepository(ApplicationDbContext context) : base(context) { }

        public override async Task<IReadOnlyList<Product>> GetAllAsync()
            => await _set.Include(p => p.Category).ToListAsync();

        public override async Task<Product?> GetByIdAsync(int id)
            => await _set.Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.id == id);
    }



}



