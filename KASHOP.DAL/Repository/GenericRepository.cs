using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using KASHOP.DAL.Data;
using KASHOP.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace KASHOP.DAL.Repository
{
    public class GenericRepository<T>: IGenericRepository<T> where T : class
    {
        private readonly ApplicationDbContext _context;
        public GenericRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<T> CreateAsync(T entity)
        {
            await _context.AddAsync(entity);
            return entity;
        }
        public async Task<List<T>> GetAllAsync(Expression<Func<T, bool>> ? filter = null, string[]? includes = null)
        {
            IQueryable<T> query = _context.Set<T>(); 

            if(includes != null)
            {
                foreach(var include in includes)
                {
                    query = query.Include(include);
                }
            }
            if(filter is not null) 
            {
                query = query.Where(filter);
            }

            return await query.ToListAsync();
             
        }

        public async Task<T>? GetOne(Expression<Func<T, bool>> filter, string[]? includes = null)
        {
            IQueryable<T> query = _context.Set<T>();
            if (includes != null)
            {
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            }
            return await query.FirstOrDefaultAsync(filter);
        }

        public void Delete(T entity)
        {
            _context.Remove(entity);
        }

        public T Update(T entity)
        {
            _context.Update(entity);
            return entity;
        }
    }
}
