using Puelles_Meyner_T2.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.Mvc;

namespace Puelles_Meyner_T2.Controllers
{
    public class PedidoController : Controller
    {
        public ActionResult Consulta(int? anio)
        {
            List<Pedido> lista = new List<Pedido>();

            string BD = ConfigurationManager.ConnectionStrings["BD"].ConnectionString;

            using (SqlConnection sql = new SqlConnection(BD))
            {
                SqlCommand cmd;

                if (anio.HasValue)
                {
                    cmd = new SqlCommand("sp_ConsultaPedidosPorAnio", sql);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@anio", anio.Value);
                }
                else
                {
                    cmd = new SqlCommand("SELECT id, fechaPedido, apellidos, nombres, direccion, ciudadDestino FROM TablaPedidos", sql);
                    cmd.CommandType = CommandType.Text;
                }

                sql.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Pedido
                        {
                            Id = Convert.ToInt32(dr["id"]),
                            fechaPedido = Convert.ToDateTime(dr["fechaPedido"]),
                            apellidos = dr["apellidos"].ToString(),
                            nombres = dr["nombres"].ToString(),
                            direccion = dr["direccion"].ToString(),
                            ciudadDestino = dr["ciudadDestino"].ToString()
                        });
                    }
                }
            }

            return View(lista);
        }


        // GET: Pedido
        public ActionResult Index()
        {
            return View();
        }

        // GET: Pedido/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: Pedido/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Pedido/Create
        [HttpPost]
        public ActionResult Create(FormCollection collection)
        {
            try
            {
                // TODO: Add insert logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Pedido/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: Pedido/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add update logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Pedido/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: Pedido/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
