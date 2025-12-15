using CasoEstudio2.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Data.SqlClient;
using Dapper;


namespace CasoEstudio2.Controllers
{
    public class CasasController : Controller
    {
        private readonly IConfiguration _configuration;

        public CasasController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpGet]
        public IActionResult Consulta()
        {
            using (var context = new SqlConnection(_configuration["ConnectionStrings:conexion"]))
            {
                var resultado = context.Query<CasasModel>(
                    "sp_Casas_Consulta",
                    commandType: CommandType.StoredProcedure
                ).ToList();

                return View(resultado);
            }
        }

        [HttpGet]
        public IActionResult Alquilar()
        {
            using (var context = new SqlConnection(_configuration["ConnectionStrings:conexion"]))
            {
                var casas = context.Query(
                    "sp_Casas_Disponibles",
                    commandType: CommandType.StoredProcedure
                );

                ViewBag.Casas = casas;

                return View();
            }
        }

        [HttpPost]
        public IActionResult Alquilar(long IdCasa, string UsuarioAlquiler)
        {

            using (var context = new SqlConnection(_configuration["ConnectionStrings:conexion"]))
            {
                var parametros = new DynamicParameters();
                parametros.Add("@IdCasa", IdCasa);
                parametros.Add("@UsuarioAlquiler", UsuarioAlquiler);

                context.Execute(
                    "sp_Casas_Alquilar",
                    parametros,
                    commandType: CommandType.StoredProcedure
                );
            }

            TempData["Mensaje"] = "La casa fue alquilada correctamente.";
            return RedirectToAction("Consulta");
        }

        [HttpGet]
        public IActionResult ObtenerPrecio(long IdCasa)
        {
            using (var context = new SqlConnection(_configuration["ConnectionStrings:conexion"]))
            {
                var parametros = new DynamicParameters();
                parametros.Add("@IdCasa", IdCasa);

                var precio = context.QueryFirstOrDefault<decimal>(
                    "sp_Casas_PrecioPorId",
                    parametros,
                    commandType: CommandType.StoredProcedure
                );

                return Json(precio);
            }
        }
    }
}
