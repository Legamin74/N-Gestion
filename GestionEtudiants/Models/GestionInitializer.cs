using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;

namespace GestionEtudiants.Models
{
    public class GestionInitializer : DropCreateDatabaseIfModelChanges<GestionContext>
    {
        protected override void Seed(GestionContext context)
        {
            base.Seed(context);
            var EtudiantList = new List<Etudiant>
            {
                new Etudiant
                {
                    Matricule=1,
                    NomEtudiant= "Nikiema",
                    PrenomEtudiant = "Zakaria",
                    Age = 22,
                    Telephone="54846780",
                    Email="nikiema@gmail.com"
                    
                },
                new Etudiant
                {
                     Matricule=2,
                    NomEtudiant= "Nikiema",
                    PrenomEtudiant = "Zakaria",
                    Age = 22,
                    Telephone="54846780",
                    Email="nikiema@gmail.com"


                },
                new Etudiant
                { Matricule=3,
                    NomEtudiant= "Nikiema",
                    PrenomEtudiant = "Zakaria",
                    Age = 22,
                    Telephone="54846780",
                    Email="nikiema@gmail.com",

                }
            };
            EtudiantList.ForEach(p => context.Etudiants.Add(p));
            context.SaveChanges();
        }
    }
}
