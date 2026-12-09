using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using UnivManagement.Models;

namespace UnivManagement.Data
{
    public class SeedData
    {
        internal static void Populate(UniversityDbContext? db)
        {
            if (db == null) throw new ArgumentNullException(nameof(db));

            PopulateEstadosReserva(db);
        }

        private static void PopulateEstadosReserva(UniversityDbContext db)
        {
            if (db.EstadoReserva.Any()) return;

            var estados = new List<EstadoReserva>
            {
                new EstadoReserva { Nome = "Pendente" },
                new EstadoReserva { Nome = "Confirmada" },
                new EstadoReserva { Nome = "Cancelada" },
                new EstadoReserva { Nome = "Consumida" }
            };

            db.EstadoReserva.AddRange(estados);
            db.SaveChanges();
        }
    }
}