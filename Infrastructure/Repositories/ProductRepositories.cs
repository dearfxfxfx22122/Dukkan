using Application.Interfaces;
using Domain.Models.ProductModel;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class ProductRepositories : IProductRepository
    {

        private readonly ApplicationDbContext _db;

        public ProductRepositories(ApplicationDbContext db)
        {
            _db = db;
        }


        public async Task< IReadOnlyList<Product>> GetAllAsync()
        {

            //join qurey
            return await _db.Products.Include(p => p.Category).ToListAsync();

        }


        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _db.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.id == id);
        }


        public async Task AddAsync(Product product)
        
            =>await _db.Products.AddAsync(product);




        public void Delete(Product product)
            => _db.Products.Remove(product);


        public void Update(Product product)
            => _db.Products.Update(product);

        public Task <int>SaveChangesAsync()
            => _db.SaveChangesAsync();

        Task<List<Product>> IProductRepository.GetAllAsync()
        {
            throw new NotImplementedException();
        }

        Task IProductRepository.SaveChangesAsync()
        {
            return SaveChangesAsync();
        }
    }
}
