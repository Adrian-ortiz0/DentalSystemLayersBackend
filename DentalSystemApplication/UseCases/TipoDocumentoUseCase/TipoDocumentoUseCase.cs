using DentalSystemApplication.Services.Repositories;
using DentalSystemDomain.Entities;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DentalSystemApplication.UseCases.TipoDocumentoUseCase
{
    public class TipoDocumentoUseCase
    {
        private readonly IServiceProvider _serviceProvider;

        public TipoDocumentoUseCase(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public async Task<List<DentalSystemDomain.Entities.TipoDocumento>> GetAllTipoDocumentos()
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                var repo = scope.ServiceProvider.GetRequiredService<IGenericRepository<TipoDocumento>>();
                return repo.GetAll();
            }
        }
    }
}