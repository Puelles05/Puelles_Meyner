using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace Puelles_Meyner_T2.Models
{
    public class Trabajador
    {
        [DisplayName("DNI")] public string dni { get; set; }
        [DisplayName("Nombres")] public string nombres { get; set; }
        [DisplayName("Apellidos")] public string apellidos { get; set; }
        [DisplayName("Cargo")] public string cargo { get; set; }

        [DisplayFormat(DataFormatString = "S/ {0:N2}")]
        [DisplayName("Sueldo")] public double? sueldo { get; set; }

        public Trabajador() { }

        public Trabajador(string dni, string nombres, string apellidos, string cargo, double sueldo)
        {
            this.dni = dni;
            this.nombres = nombres;
            this.apellidos = apellidos;
            this.cargo = cargo;
            this.sueldo = sueldo;
        }

        public void ValidarDatosBasicos()
        {
            if (string.IsNullOrWhiteSpace(dni))
                throw new CampoVacioException("El DNI no puede estar vacío");

            if (string.IsNullOrWhiteSpace(nombres))
                throw new CampoVacioException("El nombre no puede estar vacío");

            if (string.IsNullOrWhiteSpace(apellidos))
                throw new CampoVacioException("El apellido no puede estar vacío");

            if (string.IsNullOrWhiteSpace(cargo))
                throw new CampoVacioException("Debe seleccionar un cargo");

            if (!long.TryParse(dni, out _))
                throw new CampoVacioException("El DNI solo puede contener números");

            if (!Regex.IsMatch(nombres, @"^[a-zA-Z\s]+$"))
                throw new CampoVacioException("El nombre solo puede contener letras");

            if (!Regex.IsMatch(apellidos, @"^[a-zA-Z\s]+$"))
                throw new CampoVacioException("El apellido solo puede contener letras");

            if (sueldo == null)
                throw new CampoVacioException("El sueldo no puede estar vacío");
            else if (sueldo < 0)
                throw new CampoVacioException("El sueldo debe ser un número positivo");

        }
    }

    public enum Cargos
    {
        Administrador,
        Contador,
        Secretaria,
        Supervisor,
        Operario
    }
}
