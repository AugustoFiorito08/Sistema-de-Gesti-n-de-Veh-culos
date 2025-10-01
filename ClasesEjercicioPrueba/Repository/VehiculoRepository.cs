using ClasesEjercicioPrueba.Data1;
using ClasesEjercicioPrueba.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClasesEjercicioPrueba.Repository
{
    public class VehiculoRepository
    {
        public void Agregar(Vehiculo vehiculo)
        {
            using var context = new ApplicationDbContext();
            context.Vehiculos.Add(vehiculo);
            context.SaveChanges();
        }

        public List<Vehiculo> ObtenerTodos()
        {
            using var context = new ApplicationDbContext();
            return context.Vehiculos.ToList();
        }
    }
}
