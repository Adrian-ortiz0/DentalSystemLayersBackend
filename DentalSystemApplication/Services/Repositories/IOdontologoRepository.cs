using DentalSystemDomain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DentalSystemApplication.Services.Repositories
{
    public interface IOdontologoRepository
    {
        Task<int> CreateOdontologo(Odontologo odontologo);
        Task UpdateOdontologo(Odontologo odontologo);
        Task DeleteOdontologo(int id);
        Task<List<Odontologo>> GetAllOdontologos();
        Task<Odontologo> GetOdontologoById(int id);
        Task<Odontologo> GetUserByUsername(string username);
        Task<Odontologo> GetUserByIdentificacion(string numeroDocumento);
    }
}
