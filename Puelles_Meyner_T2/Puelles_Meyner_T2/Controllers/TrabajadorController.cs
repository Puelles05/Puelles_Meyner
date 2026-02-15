using Newtonsoft.Json;
using Puelles_Meyner_T2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace Puelles_Meyner_T2.Controllers
{
    public class TrabajadorController : Controller
    {
        private static List<Trabajador> lista = new List<Trabajador>();

        // Lista
        public ActionResult Index()
        {
            return View(lista);
        }

        // Agregar
        public ActionResult Agregar()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Agregar(Trabajador t)
        {
            try
            {
                t.ValidarDatosBasicos();

                if (lista.Any(x => x.dni == t.dni))
                {
                    ModelState.AddModelError("dni", "El DNI ya existe");
                    ViewBag.Style = "color:red";
                }
                else
                {
                    lista.Add(t);
                    ViewBag.Style = "color:green";
                    ViewBag.Exito = "Trabajador registrado correctamente";
                    ModelState.Clear();
                    t = new Trabajador();
                }

                ViewBag.Total = lista.Count;
            }
            catch (CampoVacioException ex)
            {
                ViewBag.Style = "color:red";

                ModelState.Clear();

                if (ex.Message.Contains("DNI"))
                    ModelState.AddModelError("dni", ex.Message);
                else if (ex.Message.Contains("nombre"))
                    ModelState.AddModelError("nombres", ex.Message);
                else if (ex.Message.Contains("apellido"))
                    ModelState.AddModelError("apellidos", ex.Message);
                else if (ex.Message.Contains("cargo"))
                    ModelState.AddModelError("cargo", ex.Message);
                else if (ex.Message.Contains("sueldo"))
                    ModelState.AddModelError("sueldo", ex.Message);
            }

            return View(t);
        }


        //Editar
        public ActionResult Edit(string dni)
        {
            var original = lista.FirstOrDefault(x => x.dni == dni);
            if (original == null) return HttpNotFound();
            return View(original);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Trabajador t)
        {
            try
            {
                t.ValidarDatosBasicos();

                var original = lista.FirstOrDefault(x => x.dni == t.dni);
                if (original == null)
                    return HttpNotFound();

                original.nombres = t.nombres;
                original.apellidos = t.apellidos;
                original.cargo = t.cargo;
                original.sueldo = t.sueldo ?? 0;

                return RedirectToAction("Index");
            }
            catch (CampoVacioException ex)
            {
                ModelState.Clear();

                if (ex.Message.Contains("DNI"))
                    ModelState.AddModelError("dni", ex.Message);
                else if (ex.Message.Contains("nombre"))
                    ModelState.AddModelError("nombres", ex.Message);
                else if (ex.Message.Contains("apellido"))
                    ModelState.AddModelError("apellidos", ex.Message);
                else if (ex.Message.Contains("cargo"))
                    ModelState.AddModelError("cargo", ex.Message);
                else if (ex.Message.Contains("sueldo"))
                    ModelState.AddModelError("sueldo", ex.Message);

                ViewBag.Style = "color:red";
                return View(t);
            }
        }


        // Detalles
        public ActionResult Details(string dni)
        {
            var trabajador = lista.FirstOrDefault(x => x.dni == dni);
            if (trabajador == null) return HttpNotFound();
            return View(trabajador);
        }

        // Eliminar
        public ActionResult Eliminar(string dni)
        {
            var trabajador = lista.FirstOrDefault(x => x.dni == dni);
            if (trabajador == null) return HttpNotFound();
            return View(trabajador);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Eliminar")]
        public ActionResult EliminarConfirmed(string dni)
        {
            var trabajador = lista.FirstOrDefault(x => x.dni == dni);
            if (trabajador != null)
                lista.Remove(trabajador);

            return RedirectToAction("Index");
        }

        // Serializar
        public ActionResult Serializar()
        {
            string rutaCarpeta = @"C:\Trabajadores";
            if (!System.IO.Directory.Exists(rutaCarpeta))
            {
                System.IO.Directory.CreateDirectory(rutaCarpeta);
            }
            string rutaArchivo = System.IO.Path.Combine(rutaCarpeta, "trabajadores.json");

            if (!System.IO.Directory.Exists(rutaCarpeta))
            {
                System.IO.Directory.CreateDirectory(rutaCarpeta);
            }

            string json = JsonConvert.SerializeObject(lista, Formatting.Indented);

            System.IO.File.WriteAllText(rutaArchivo, json);

            TempData["Mensaje"] = $"Datos almacenados correctamente en {rutaArchivo}";

            return RedirectToAction("Index");
        }

        // Deserializar
        public ActionResult Deserializar()
        {
            string rutaCarpeta = @"C:\Trabajadores";
            string rutaArchivo = System.IO.Path.Combine(rutaCarpeta, "trabajadores.json");

            if (!System.IO.File.Exists(rutaArchivo))
            {
                TempData["Error"] = "No se encontró el archivo JSON para deserializar.";
                return RedirectToAction("Index");
            }

            try
            {
                string json = System.IO.File.ReadAllText(rutaArchivo);

                lista = JsonConvert.DeserializeObject<List<Trabajador>>(json) ?? new List<Trabajador>();

                TempData["Mensaje"] = $"Datos cargados correctamente desde {rutaArchivo}";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al leer el archivo JSON: " + ex.Message;
            }

            return RedirectToAction("Index");
        }

    }
}
