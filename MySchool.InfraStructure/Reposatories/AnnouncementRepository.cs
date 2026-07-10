using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MySchool.Domain.Entities;
using MySchool.Domain.IReposatories;
using MySchool.InfraStructure.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.InfraStructure.Reposatories
{
    public class AnnouncementRepository : GenericRepository<Announcement>, IAnnouncementRepository
    {
        private readonly ILogger<GenericRepository<Announcement>> _logger;

        public AnnouncementRepository(AppDbContext context, ILogger<GenericRepository<Announcement>> logger) : base(context, logger)
        {
            _logger = logger;
        }

        public async Task<IEnumerable<Announcement>> GetByTargetTypeAsync(string targetType)
        {
            return await _context.Announcements
                .Where(a => a.TargetType == targetType)
                .ToListAsync();
        }

        public async Task<IEnumerable<Announcement>> GetByCreatedByAsync(Guid createdById)
        {
            _logger.LogInformation($"Fetching announcements created by user ID {createdById}");
            return await _context.Announcements.Include(s=>s.CreatedBy)
                .Where(a => a.CreatedById == createdById)
                .ToListAsync();
        }

        public async Task<IEnumerable<Announcement>> GetActiveAsync()
        {
            _logger.LogInformation("Fetching active announcements");
            return await _context.Announcements
                .Where(a => a.IsActive && (a.ExpirationDate == null || a.ExpirationDate > DateTime.Now))
                .ToListAsync();
        }

        public async Task<IEnumerable<Announcement>> GetExpiredAsync()
        {
            _logger.LogInformation("Fetching expired announcements");
            return await _context.Announcements
                .Where(a => a.ExpirationDate != null && a.ExpirationDate < DateTime.Now)
                .ToListAsync();
        }
    }
}

