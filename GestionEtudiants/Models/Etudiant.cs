using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data.SqlTypes;
using System.Linq;
using System.Web;

namespace GestionEtudiants.Models
{
    public class Etudiant
    {
        
       
        [Key]
        public int Matricule { get; set; }

        [Required(ErrorMessage = "Veuillez taper le nom ")]
        public string NomEtudiant { get; set; }

        [Required(ErrorMessage = "Veuillez taper le nom")]
       
        public string PrenomEtudiant { get; set; }
        public int Age { get; set; }

        [DataType(DataType.PhoneNumber)]
        public string Telephone { get; set; }

        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }
    }
}