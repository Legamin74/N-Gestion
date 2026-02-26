using GestionEtudiants.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace GestionEtudiants.Controllers
{
    public class EtudiantsController : Controller
    {
        GestionContext context = new GestionContext();
       

        public ActionResult ListeEtudiant()
        {
            return View("ListeEtudiant", context.Etudiants.ToList());
        }

        public ActionResult AfficherEtudiant(int id)
        {
            Etudiant e = context.Etudiants.Find(id);
            if (e != null)
                return View("AfficherEtudiant", e);
            else
                return HttpNotFound();
        }

        public ActionResult AjouterEtudiant()
        {
            Etudiant e = new Etudiant();
            return View("AjouterEtudiant", e);
        }

        [HttpPost]
        public ActionResult AjouterEtudiant(Etudiant e)
        {
            if (ModelState.IsValid)
            {
                context.Etudiants.Add(e);
                context.SaveChanges();
                return RedirectToAction("ListeEtudiant");
            }
            return View("AjouterEtudiant", e);
        }

        public ActionResult ListeSuppression()
        {
            return View("ListeSuppression", context.Etudiants.ToList());
        }

        public ActionResult Supprimer(int id)
        {
            Etudiant e = context.Etudiants.Find(id);
            if (e != null)
                return View("Supprimer", e);
            else
                return HttpNotFound();
        }

        [HttpPost, ActionName("Supprimer")]
        [ValidateAntiForgeryToken]
        public ActionResult ConfirmerSuppression(int id)
        {
            Etudiant e = context.Etudiants.Find(id);
            if (e != null)
            {
                context.Etudiants.Remove(e);
                context.SaveChanges();
                return RedirectToAction("ListeSuppression");
            }
            return HttpNotFound();
        }

        public ActionResult ListeModification()
        {
            return View("ListeModification", context.Etudiants.ToList());
        }
        public ActionResult Modifier(int id)
        {
            Etudiant e = context.Etudiants.Find(id);
            if (e != null)
                return View("Modifier", e);
            else
                return HttpNotFound();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Modifier(Etudiant e)
        {
            if (ModelState.IsValid)
            {
                context.Entry(e).State = EntityState.Modified;
                context.SaveChanges();
                
                return RedirectToAction("ListeEtudiant");
            }
            return View("Modifier", e);
        }







    }
}