using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;

namespace GestionEtudiants.Models
{
    public class GestionContext : DbContext
    {
        public GestionContext() : base("etudiantDB")
        {

        }
            public DbSet<Etudiant> Etudiants { get; set; }
    }
}