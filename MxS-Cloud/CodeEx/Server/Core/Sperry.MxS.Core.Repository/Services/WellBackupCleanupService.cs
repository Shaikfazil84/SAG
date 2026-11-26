using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Comms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Repository.Services
{
    public class WellBackupCleanupService : BackgroundService
    {
        private readonly ILogger<WellBackupCleanupService> _logger;
        private readonly IServiceProvider _serviceProvider;
        private readonly TimeSpan _cleanupInterval = TimeSpan.FromHours(24);
        private readonly TimeSpan _retentionPeriod = TimeSpan.FromHours(24);

        public WellBackupCleanupService(
            ILogger<WellBackupCleanupService> logger,
            IServiceProvider serviceProvider)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Well Backup Cleanup Service started.");

            // Run immediately on startup
            await CleanUpUnusedWells(stoppingToken);

            // Then run periodically
            using PeriodicTimer timer = new PeriodicTimer(_cleanupInterval);

            try
            {
                while (await timer.WaitForNextTickAsync(stoppingToken))
                {
                    await CleanUpUnusedWells(stoppingToken);
                }
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("Well Backup Cleanup Service is stopping.");
            }
        }

        private async Task CleanUpUnusedWells(CancellationToken stoppingToken)
        {
            try
            {
                using IServiceScope scope = _serviceProvider.CreateScope();
                MxSDatabaseConnectionInfo connectionInfo = scope.ServiceProvider
                    .GetRequiredService<MxSDatabaseConnectionInfo>();

                DateTime cutoffTime = DateTime.Now.Subtract(_retentionPeriod);
                using MxSDBContext context = new MxSDBContext(connectionInfo);
                bool databaseExists = await context.Database.CanConnectAsync(stoppingToken);
                if (!databaseExists)
                {
                    _logger.LogInformation("Database not yet created. Skipping cleanup.");
                    return;
                }
                List<WellDetailsBackup> wellDetailsBackups = await context.WellDetailsBackup.Where(well => well.LastUpdated < cutoffTime).ToListAsync(stoppingToken);

                if (wellDetailsBackups.Any())
                {
                    context.WellDetailsBackup.RemoveRange(wellDetailsBackups);
                    await context.SaveChangesAsync(stoppingToken);
                }
                List<WellBackup> wellBackups = await context.WellBackup.Include(wb => wb.Wells).ToListAsync(stoppingToken);
                List<WellBackup> emptyWellBackups = wellBackups.Where(wb => wb.Wells == null || wb.Wells.Count == 0).ToList();
                if (emptyWellBackups.Any())
                {
                    context.WellBackup.RemoveRange(emptyWellBackups);
                    await context.SaveChangesAsync(stoppingToken);
                }

                _logger.LogInformation("Cleanup completed successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while cleaning up unused wells.");
            }
        }
    }
}
