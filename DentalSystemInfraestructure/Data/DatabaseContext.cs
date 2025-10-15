using Audit.EntityFramework;
using DentalSystemDomain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DentalSystemInfraestructure.Data
{
    [AuditDbContext(Mode = AuditOptionMode.OptOut, IncludeEntityObjects = false, AuditEventType = "Audit_ApplicationDbContext")]
    public class DatabaseContext : IdentityDbContext<IdentityUser>
    {
        private readonly IHttpContextAccessor _accessor;
        private static DbContextHelper _dbContextHelper = new DbContextHelper();
        private readonly IAuditDbContext _auditDbContext;
        private readonly IConfiguration _configuration;
        public DatabaseContext(DbContextOptions<DatabaseContext> options, IHttpContextAccessor accessor, IConfiguration configuration)
            : base(options)
        {
            _accessor = accessor;
            _auditDbContext = new DefaultAuditContext(this);
            _dbContextHelper.SetConfig(_auditDbContext);
            _configuration = configuration;
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(_configuration.GetConnectionString("DefaultConnection"));
            }
        }
        public override int SaveChanges()
        {
            return _dbContextHelper.SaveChanges(_auditDbContext, () => base.SaveChanges());
        }
        public async override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return _auditDbContext is not null ? await _dbContextHelper.SaveChangesAsync(_auditDbContext, () => base.SaveChangesAsync(cancellationToken), cancellationToken) : await base.SaveChangesAsync(cancellationToken);
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.UseIdentityColumns();

            builder.Entity<IdentityUser>(b =>
            {
                b.ToTable("USUARIOS");
            });

            builder.Entity<IdentityRole>(b =>
            {
                b.ToTable("ROLES");
            });

            builder.Entity<IdentityUserRole<string>>(b => b.ToTable("USERROLS"));
            builder.Entity<IdentityUserClaim<string>>(b => b.ToTable("USERCLAIMS"));
            builder.Entity<IdentityUserLogin<string>>(b => b.ToTable("USERLOGINS"));
            builder.Entity<IdentityRoleClaim<string>>(b => b.ToTable("ROLECLAIMS"));
            builder.Entity<IdentityUserToken<string>>(b => b.ToTable("USERTOKENS"));

        }
        // Add-Migration -Name InitialMigration -Context DatabaseContext -Project DentalSystemInfraestructure
        // Update-Database -Context DatabaseContext -Project DentalSystemInfraestructure
        #region Modelos
        public DbSet<Paciente> Pacientes { get; set; }
        public DbSet<TipoDocumento> TipoDocumentos { get; set; }
        public DbSet<Odontologo> Odontologos { get; set; }
        public DbSet<Estado> Estados { get; set; }
        public DbSet<Cita> Citas { get; set; }

        #endregion

        public void CargarDatosIdentity<TEntity>(TEntity objetoActual, string userName = null, string macPc = null) where TEntity : BaseEntity
        {
            string usuarioString, mac;
            Odontologo usuario = null;
            DateTime fechaModificacion = DateTime.Now;
            if (_accessor.HttpContext != null)
            {
                mac = _accessor.HttpContext.Session.GetString("MacAddressSesion");
                usuarioString = _accessor.HttpContext.Session.GetString("usuarioAplicacion");
            }
            else if (userName != null)
            {
                usuarioString = "{'Username':'" + userName + "'} ";
                mac = macPc;
            }
            else
            {
                mac = "127.0.0.1";
                usuarioString = "{'Username':'DentalSystem'} ";
            }

            if (usuarioString != null)
            {
                usuario = JsonConvert.DeserializeObject<Odontologo>(usuarioString);
            }
        }
    }
}
