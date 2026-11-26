using Microsoft.EntityFrameworkCore;
using Sperry.Survey.QC.Common.Models;
using Sperry.Survey.QC.Common.Models.Mails;
using Sperry.Survey.QC.Common.Models.Witsml;
using Sperry.Survey.QC.Repository.Configurations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.Survey.QC.Repository
{
    public  class SurveyQCDbContext:DbContext
    {
        private readonly DatabaseConnectionInfo _connectionInfo;
        public SurveyQCDbContext(DatabaseConnectionInfo databaseConnectionInfo)
        {
             _connectionInfo = databaseConnectionInfo;
        }

        public virtual DbSet<WellboreSurveyTable> WellboreSurvey { get; set; }

        public virtual DbSet<WellboreInfoTable> WellboreInfo { get; set; }

        public virtual DbSet<ProcessConfiguration> ProcessConfiguration { get; set; }

        public virtual DbSet<FACLimits> FACLimits { get; set; }

        public virtual DbSet<EmailConfiguration> EmailConfiguration { get; set; }

        public virtual DbSet<WellboreServiceCompanyInfoTable> WellboreServiceCompanyInfo { get; set; }

        public virtual DbSet<WitsmlConnectionInfo> WitsmlConfiguration { get;set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if(!optionsBuilder.IsConfigured)
            {
                if (!string.IsNullOrEmpty(_connectionInfo.ConnectionString))
                {
                    ConfigureSqlServer(optionsBuilder, _connectionInfo.ConnectionString);
                }
                else
                {
                    ConfigureSqlite(optionsBuilder);
                }
            }
            base.OnConfiguring(optionsBuilder);
        }
        private void ConfigureSqlite(DbContextOptionsBuilder optionsBuilder)
        {
            string basePath = _connectionInfo.DatabasePath;
            string appData = _connectionInfo.IsSimulation
                ? Path.Combine(basePath, "SimulationDB")
                : Path.Combine(basePath, "RealtimeDB");

            if (!Directory.Exists(appData))
            {
                Directory.CreateDirectory(appData);
            }
            string dbPath = Path.Combine(appData, "SurveyQC.db");
            optionsBuilder.UseSqlite($"Data Source={dbPath}", options => options.CommandTimeout(300));
        }

        private void ConfigureSqlServer(DbContextOptionsBuilder optionsBuilder, string connectionString)
        {
            optionsBuilder.UseSqlServer(connectionString, options => options.CommandTimeout(300));
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfiguration(new WellboreInfoConfigurations());
            modelBuilder.ApplyConfiguration(new WellboreSurveysConfigurations());
            modelBuilder.ApplyConfiguration(new WellboreServiceCompanyInfoConfigurations());
            modelBuilder.ApplyConfiguration(new ProcessTableConfigurations());
            modelBuilder.ApplyConfiguration(new FACLimitsConfigurations());
        }
    }
}
