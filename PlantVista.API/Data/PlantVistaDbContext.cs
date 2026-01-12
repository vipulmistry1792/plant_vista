using Microsoft.EntityFrameworkCore;
using PlantVista.API.Models;
using PlantVista.API.Models.Legacy;
namespace PlantVista.API.Data
{
    public class PlantVistaDbContext : DbContext
    {
        public PlantVistaDbContext(DbContextOptions<PlantVistaDbContext> options)
            : base(options)
        {
        }

        // Existing PLC tables
        public DbSet<PlcConnection> PlcConnections { get; set; }
        public DbSet<PlcTag> PlcTags { get; set; }
        public DbSet<PlcTagLog> PlcTagLogs { get; set; }
        public DbSet<PlcHealthLog> PlcHealthLogs { get; set; }
        public DbSet<PlcAlarm> PlcAlarms { get; set; }

        // New tables
        public DbSet<User> Users { get; set; }
        public DbSet<UserPermission> UserPermissions { get; set; }
        public DbSet<ProjectSetting> ProjectSettings { get; set; }
        public DbSet<EmailSetting> EmailSettings { get; set; }
        public DbSet<DbConnection> DbConnections { get; set; }
        public DbSet<ReportMaster> ReportMasters { get; set; }
        public DbSet<ReportDataSource> ReportDataSources { get; set; }
        public DbSet<ReportJoin> ReportJoins { get; set; }
        public DbSet<ReportColumn> ReportColumns { get; set; }
        public DbSet<TextListCategory> TextListCategories { get; set; }
        public DbSet<TextListItem> TextListItems { get; set; }
        public DbSet<ColorCondition> ColorConditions { get; set; }
        public DbSet<Menu> Menus { get; set; }
        public DbSet<ShiftMaster> ShiftMasters { get; set; }
        public DbSet<ReportIntervalConfig> ReportIntervalConfigs { get; set; }
        public DbSet<AutoExportConfig> AutoExportConfigs { get; set; }
        public DbSet<AutoExportLog> AutoExportLogs { get; set; }
        // Legacy Tables
        public DbSet<AutoExportLogMaster> AutoExportLogMasters { get; set; }
        public DbSet<GraphicalReportMaster> GraphicalReportMasters { get; set; }
        public DbSet<ContactMaster> ContactMasters { get; set; }
        public DbSet<ReportConfig> ReportConfigs { get; set; }
        public DbSet<ReportConnection> ReportConnections { get; set; }

        // 🆕 NEW: No-code reporting tables
        public DbSet<ReportFilter> ReportFilters { get; set; }
        public DbSet<ReportVisualization> ReportVisualizations { get; set; }
        public DbSet<ReportTemplate> ReportTemplates { get; set; }
        public DbSet<ReportVersion> ReportVersions { get; set; }
        public DbSet<ReportSchedule> ReportSchedules { get; set; }
        public DbSet<ReportLayout> ReportLayouts { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // USERS
            modelBuilder.Entity<User>(e =>
            {
                e.HasKey(x => x.UserId);
                e.Property(x => x.Username).HasMaxLength(50).IsRequired();
                e.Property(x => x.PasswordHash).HasMaxLength(256).IsRequired();
                e.Property(x => x.Email).HasMaxLength(100);
                e.Property(x => x.CreatedAt).HasDefaultValueSql("SYSDATETIME()");
                e.HasIndex(x => x.Username).IsUnique();
            });

            // USER PERMISSIONS
            modelBuilder.Entity<UserPermission>(e =>
            {
                e.HasKey(x => x.PermissionId);
                e.Property(x => x.MenuKey).HasMaxLength(100).IsRequired();
                e.HasOne(x => x.User)
                    .WithMany(u => u.Permissions)
                    .HasForeignKey(x => x.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // PROJECT SETTINGS
            modelBuilder.Entity<ProjectSetting>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.ClientName).HasMaxLength(100);
                e.Property(x => x.ProjectName).HasMaxLength(100);
                e.Property(x => x.Theme).HasMaxLength(20);
            });

            // EMAIL SETTINGS
            modelBuilder.Entity<EmailSetting>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.ProfileName).HasMaxLength(100);
                e.Property(x => x.EmailId).HasMaxLength(150);
            });

            // DB CONNECTIONS
            modelBuilder.Entity<DbConnection>(e =>
            {
                e.HasKey(x => x.ConnectionId);
                e.Property(x => x.Name).HasMaxLength(100);
                e.Property(x => x.ServerName).HasMaxLength(100);
                e.Property(x => x.DatabaseName).HasMaxLength(100);
                e.Property(x => x.AuthType).HasMaxLength(20);
                e.Property(x => x.DbType).HasMaxLength(30).HasDefaultValue("SQLSERVER");
            });

            // REPORT MASTER
            modelBuilder.Entity<ReportMaster>(e =>
            {
                e.HasKey(x => x.ReportId);
                e.Property(x => x.ReportName).HasMaxLength(150);
                e.Property(x => x.ReportType).HasMaxLength(50);
                e.Property(x => x.DateTimeColumn).HasMaxLength(150);
            });

            // REPORT DATASOURCES
            modelBuilder.Entity<ReportDataSource>(e =>
            {
                e.HasKey(x => x.DataSourceId);
                e.Property(x => x.SchemaName).HasMaxLength(50);
                e.Property(x => x.TableName).HasMaxLength(150);
                e.Property(x => x.Alias).HasMaxLength(50);

                e.HasOne(x => x.Report)
                    .WithMany(r => r.DataSources)
                    .HasForeignKey(x => x.ReportId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(x => x.Connection)
                    .WithMany(c => c.ReportDataSources)
                    .HasForeignKey(x => x.ConnectionId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // REPORT JOINS
            modelBuilder.Entity<ReportJoin>(e =>
            {
                e.HasKey(x => x.JoinId);
                e.Property(x => x.JoinType).HasMaxLength(10);
                e.HasOne(x => x.Report)
                    .WithMany(r => r.Joins)
                    .HasForeignKey(x => x.ReportId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // REPORT COLUMNS
            modelBuilder.Entity<ReportColumn>(e =>
            {
                e.HasKey(x => x.ColumnId);
                e.Property(x => x.AggregationType).HasMaxLength(20);
                e.HasCheckConstraint("CK_ReportColumns_Aggregation",
                    "(AggregationType IN ('AVG','SUM','MIN','MAX','COUNT','NONE') OR AggregationType IS NULL)");

                e.HasOne(x => x.Report)
                    .WithMany(r => r.Columns)
                    .HasForeignKey(x => x.ReportId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(x => x.ColorCondition)
                    .WithMany()
                    .HasForeignKey(x => x.ColorConditionId)
                    .OnDelete(DeleteBehavior.SetNull);

                e.HasOne(x => x.TextListCategory)
                    .WithMany()
                    .HasForeignKey(x => x.TextListCategoryId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // TEXT LIST CATEGORY
            modelBuilder.Entity<TextListCategory>(e =>
            {
                e.HasKey(x => x.CategoryId);
                e.Property(x => x.Name).HasMaxLength(100);
            });

            // TEXT LIST ITEMS
            modelBuilder.Entity<TextListItem>(e =>
            {
                e.HasKey(x => x.ItemId);
                e.Property(x => x.IfValue).HasMaxLength(50);
                e.Property(x => x.ThenText).HasMaxLength(100);

                e.HasOne(x => x.Category)
                    .WithMany(c => c.Items)
                    .HasForeignKey(x => x.CategoryId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // COLOR CONDITIONS
            modelBuilder.Entity<ColorCondition>(e =>
            {
                e.HasKey(x => x.ConditionId);
                e.Property(x => x.Name).HasMaxLength(100);
                e.Property(x => x.Operator).HasMaxLength(10);
                e.Property(x => x.ColorHex).HasMaxLength(10);
                e.Property(x => x.ApplyOn).HasMaxLength(10);
            });

            // MENUS
            modelBuilder.Entity<Menu>(e =>
            {
                e.HasKey(x => x.MenuId);
                e.Property(x => x.Name).HasMaxLength(100);

                e.HasOne(x => x.ParentMenu)
                    .WithMany(m => m.ChildMenus)
                    .HasForeignKey(x => x.ParentMenuId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.Report)
                    .WithMany()
                    .HasForeignKey(x => x.ReportId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // SHIFT MASTER
            modelBuilder.Entity<ShiftMaster>(e =>
            {
                e.HasKey(x => x.ShiftId);
                e.Property(x => x.ShiftName).HasMaxLength(50);
                e.Property(x => x.IsActive).HasDefaultValue(true);
            });

            // REPORT INTERVAL CONFIG
            modelBuilder.Entity<ReportIntervalConfig>(e =>
            {
                e.HasKey(x => x.IntervalId);
                e.Property(x => x.AggregationType).HasMaxLength(20).IsRequired();
                e.Property(x => x.DateTimeColumn).HasMaxLength(150).IsRequired();
                e.Property(x => x.CreatedAt).HasDefaultValueSql("SYSDATETIME()");

                e.HasOne(x => x.Report)
                    .WithMany(r => r.IntervalConfigs)
                    .HasForeignKey(x => x.ReportId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // AUTO EXPORT CONFIG
            modelBuilder.Entity<AutoExportConfig>(e =>
            {
                e.HasKey(x => x.ExportId);
                e.Property(x => x.Format).HasMaxLength(50);
                e.Property(x => x.ScheduleType).HasMaxLength(20);
                e.Property(x => x.OutputPath).HasMaxLength(260);

                e.HasOne(x => x.Report)
                    .WithMany(r => r.AutoExports)
                    .HasForeignKey(x => x.ReportId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // AUTO EXPORT LOG
            modelBuilder.Entity<AutoExportLog>(e =>
            {
                e.HasKey(x => x.LogId);
                e.Property(x => x.Status).HasMaxLength(50);
                e.Property(x => x.OutputFile).HasMaxLength(260);

                e.HasOne(x => x.Export)
                    .WithMany()
                    .HasForeignKey(x => x.ExportId)
                    .OnDelete(DeleteBehavior.SetNull);
            });
            // ================= LEGACY TABLES =================

            // AutoExportLogMaster
            modelBuilder.Entity<AutoExportLogMaster>(e =>
            {
                e.ToTable("AutoExportLogMaster");
                e.HasKey(x => x.LogId);
                e.Property(x => x.ReportName).HasMaxLength(250);
                e.Property(x => x.ScheduleType).HasMaxLength(50);
                e.Property(x => x.LogStatus).HasMaxLength(50);
                e.Property(x => x.FullPath).HasMaxLength(1000);
            });

            // GraphicalReportMaster
            modelBuilder.Entity<GraphicalReportMaster>(e =>
            {
                e.ToTable("GraphicalReportMaster");
                e.HasKey(x => x.GrId);
                e.Property(x => x.ChartType).HasMaxLength(100);
                e.Property(x => x.SeriesName).HasMaxLength(100);
                e.Property(x => x.XValueMember).HasMaxLength(250);
                e.Property(x => x.YValueMember).HasMaxLength(250);
                e.Property(x => x.ChartTitle).HasMaxLength(1000);
                e.Property(x => x.ChartAxisXTitle).HasMaxLength(1000);
                e.Property(x => x.ChartAxisYTitle).HasMaxLength(1000);
            });

            // ContactMaster
            modelBuilder.Entity<ContactMaster>(e =>
            {
                e.ToTable("ContactMaster");
                e.HasKey(x => x.CId);
                e.Property(x => x.ContactName).HasMaxLength(250);
                e.Property(x => x.ContactEmailId).HasMaxLength(250);
                e.Property(x => x.AutoMail).HasMaxLength(50);
            });

            // ReportConfig
            modelBuilder.Entity<ReportConfig>(e =>
            {
                e.ToTable("Report_Config");
                e.HasKey(x => x.Rid);
                e.Property(x => x.ReportName).HasMaxLength(250);
                e.Property(x => x.ConnName).HasMaxLength(50);
                e.Property(x => x.TableName).HasMaxLength(250);
                e.Property(x => x.ColumnName).HasMaxLength(250);
                e.Property(x => x.DataType).HasMaxLength(250);
                e.Property(x => x.DisplayName).HasMaxLength(250);
                e.Property(x => x.CondDisplay).HasMaxLength(50);
                e.Property(x => x.ColCondName).HasMaxLength(50);
                e.Property(x => x.TextListName).HasMaxLength(250);
            });

            // ReportConnection
            modelBuilder.Entity<ReportConnection>(e =>
            {
                e.ToTable("Report_Connection");
                e.HasNoKey(); // because table has no PK
                e.Property(x => x.ConName).HasMaxLength(50);
                e.Property(x => x.ConType).HasMaxLength(50);
                e.Property(x => x.ServerName).HasMaxLength(250);
                e.Property(x => x.DatabaseName).HasMaxLength(250);
                e.Property(x => x.UserName).HasMaxLength(50);
                e.Property(x => x.Password).HasMaxLength(50);
                e.Property(x => x.StringName).HasMaxLength(1000);
            });

            // REPORT FILTERS
            modelBuilder.Entity<ReportFilter>(e =>
            {
                e.HasKey(x => x.FilterId);
                e.Property(x => x.Operator).HasMaxLength(50);
                e.Property(x => x.ColumnName).HasMaxLength(150);

                e.HasOne(x => x.Report)
                    .WithMany(r => r.Filters)
                    .HasForeignKey(x => x.ReportId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // REPORT VISUALIZATIONS
            modelBuilder.Entity<ReportVisualization>(e =>
            {
                e.HasKey(x => x.VisualizationId);
                e.Property(x => x.ChartType).HasMaxLength(50);
                e.Property(x => x.Title).HasMaxLength(200);

                e.HasOne(x => x.Report)
                    .WithMany(r => r.Visualizations)
                    .HasForeignKey(x => x.ReportId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // REPORT TEMPLATES
            modelBuilder.Entity<ReportTemplate>(e =>
            {
                e.HasKey(x => x.TemplateId);
                e.Property(x => x.TemplateName).HasMaxLength(100);
                e.Property(x => x.Category).HasMaxLength(50);
            });

            // REPORT VERSIONS
            modelBuilder.Entity<ReportVersion>(e =>
            {
                e.HasKey(x => x.VersionId);
                e.Property(x => x.CreatedBy).HasMaxLength(100);
                e.Property(x => x.CreatedAt).HasDefaultValueSql("SYSDATETIME()");

                e.HasOne(x => x.Report)
                    .WithMany(r => r.Versions)
                    .HasForeignKey(x => x.ReportId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // REPORT SCHEDULES
            modelBuilder.Entity<ReportSchedule>(e =>
            {
                e.HasKey(x => x.ScheduleId);
                e.Property(x => x.Frequency).HasMaxLength(50);
                e.Property(x => x.Format).HasMaxLength(20);

                e.HasOne(x => x.Report)
                    .WithMany()
                    .HasForeignKey(x => x.ReportId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
            // REPORT LAYOUTS (Visual Canvas Positions)
            modelBuilder.Entity<ReportLayout>(e =>
            {
                e.HasKey(x => x.LayoutId);
                e.Property(x => x.NodeType).HasMaxLength(50).IsRequired();
                e.Property(x => x.NodeId).HasMaxLength(100).IsRequired();
                e.Property(x => x.CreatedAt).HasDefaultValueSql("SYSDATETIME()");

                // Unique constraint: One NodeId per Report
                e.HasIndex(x => new { x.ReportId, x.NodeId }).IsUnique();

                e.HasOne(x => x.Report)
                    .WithMany()
                    .HasForeignKey(x => x.ReportId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
            modelBuilder.Entity<ReportMaster>(e =>
            {
                e.HasKey(x => x.ReportId);
                e.Property(x => x.ReportName).HasMaxLength(150);
                e.Property(x => x.ReportType).HasMaxLength(50);
                e.Property(x => x.DateTimeColumn).HasMaxLength(150);

                // ✅ Add these lines:
                e.Property(x => x.CreatedBy).HasMaxLength(100);
                e.Property(x => x.UpdatedBy).HasMaxLength(100);
                e.Property(x => x.DeletedBy).HasMaxLength(100);
                e.Property(x => x.CreatedAt).HasDefaultValueSql("GETDATE()");
                e.Property(x => x.IsDeleted).HasDefaultValue(false);

                e.HasIndex(x => x.IsDeleted); // For faster queries
            });
        }
    }
}

