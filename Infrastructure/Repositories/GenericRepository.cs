using Application.Repositories.Interface;
using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {

        private readonly FDADbContext _dbcontext;

        public GenericRepository(FDADbContext dbcontext)
        {
            _dbcontext = dbcontext;

        }
        public async Task<T> GetById(int id)
        {
            return await _dbcontext.Set<T>().FindAsync(id);
        }
        public IQueryable<T> GetAll()
        {
            return _dbcontext.Set<T>();

        }
        public async Task Insert(T entity)
        {
            await _dbcontext.Set<T>().AddAsync(entity);


        }
        public async Task InsertRange(List<T> entity)
        {
            await _dbcontext.Set<T>().AddRangeAsync(entity);


        }
        public void Update(T entity)
        {
            _dbcontext.Entry(entity).State = EntityState.Modified;
        }
        public async Task Delete(T entity)
        {
            _dbcontext.Set<T>().Remove(entity);
        }
        public async Task DeleteRange(List<T> entity)
        {
            _dbcontext.Set<T>().RemoveRange(entity);
        }
        public async Task<int> SaveChanges()
        {
            return await _dbcontext.SaveChangesAsync();
        }

    }
}
