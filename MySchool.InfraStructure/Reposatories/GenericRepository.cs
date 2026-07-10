using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MySchool.Domain.IReposatories;
using MySchool.InfraStructure.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace MySchool.InfraStructure.Reposatories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly AppDbContext _context;
        protected readonly DbSet<T> _dbSet;
        private readonly ILogger<GenericRepository<T>> _logger;

        public GenericRepository(AppDbContext context, ILogger<GenericRepository<T>> logger)
        {
            _context = context;
            _dbSet = context.Set<T>();
            _logger = logger;
        }

        // ✅ النسخة القديمة (الافتراضية)
        public async Task<T?> GetByIdAsync(Guid id)
        {
            _logger.LogInformation("Fetching entity {Entity} with ID {Id}", typeof(T).Name, id);
            return await _dbSet.FindAsync(id);
        }

        // ✅ النسخة الجديدة (تسمح بـ Includes)
        public async Task<T?> GetByIdAsync(Guid id, params Expression<Func<T, object>>[] includes)
        {
            _logger.LogInformation("Fetching entity {Entity} with ID {Id} and includes", typeof(T).Name, id);

            IQueryable<T> query = _dbSet.AsQueryable();

            // تطبيق الـ Includes الممررة
            foreach (var include in includes)
            {
                query = query.Include(include);
            }

            return await query.FirstOrDefaultAsync(e => EF.Property<Guid>(e, "Id") == id);
        }

        // ✅ جلب جميع الكيانات مع إمكانية تمرير Includes
        public async Task<IEnumerable<T>> GetAllAsync(params Expression<Func<T, object>>[] includes)
        {
            _logger.LogInformation("Fetching all entities of type {Entity} with includes", typeof(T).Name);

            IQueryable<T> query = _dbSet.AsQueryable();

            foreach (var include in includes)
            {
                query = query.Include(include);
            }

            return await query.ToListAsync();
        }

        public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
        {
            _logger.LogInformation("Finding entities of type {Entity} with predicate {Predicate}", typeof(T).Name, predicate);
            return await _dbSet.Where(predicate).ToListAsync();
        }

        //public async Task AddAsync(T entity)
        //{
        //    _logger.LogInformation("Adding entity of type {Entity}", typeof(T).Name);
        //    await _dbSet.AddAsync(entity);
        //    await SaveChangesAsync();
          
        //}

        public async Task AddRangeAsync(IEnumerable<T> entities)
        {
            _logger.LogInformation("Adding range of entities of type {Entity}", typeof(T).Name);
            await _dbSet.AddRangeAsync(entities);
            await SaveChangesAsync();
        }

        public async Task UpdateAsync(T entity)
        {
            _logger.LogInformation("Updating entity of type {Entity}", typeof(T).Name);
            _dbSet.Update(entity);
            await SaveChangesAsync();
        }

        public async Task RemoveAsync(T entity)
        {
            _logger.LogInformation("Removing entity of type {Entity}", typeof(T).Name);
            _dbSet.Remove(entity);
            await SaveChangesAsync();
        }

        public async Task RemoveRangeAsync(IEnumerable<T> entities)
        {
            _logger.LogInformation("Removing range of entities of type {Entity}", typeof(T).Name);
            _dbSet.RemoveRange(entities);
            await SaveChangesAsync();
        }

        public async Task<int> SaveChangesAsync()
        {
            _logger.LogInformation("Saving changes for {Entity}", typeof(T).Name);
            return await _context.SaveChangesAsync();
        }

        public async Task<T> AddAsync(T entity)
        {
            _logger.LogInformation("Adding entity of type {Entity}", typeof(T).Name);
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        // ✅ 2. تجيب عنصر واحد بالـ Id مع Include للعلاقات المطلوبة
        public async Task<T?> GetByIdWithIncludesAsync(Guid id, params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = _dbSet;

            foreach (var include in includes)
                query = query.Include(include);

            return await query.FirstOrDefaultAsync(e => EF.Property<Guid>(e, "Id") == id);
        }

        // ✅ 3. تجيب كل العناصر مع Include (بدون فلترة)
        public async Task<IEnumerable<T>> GetAllWithIncludesAsync(params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = _dbSet;

            foreach (var include in includes)
                query = query.Include(include);

            return await query.ToListAsync();
        }
    }
    
}
