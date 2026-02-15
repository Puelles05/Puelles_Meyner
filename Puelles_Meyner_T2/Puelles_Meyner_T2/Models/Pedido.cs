using System;
using System.ComponentModel;

namespace Puelles_Meyner_T2.Models
{
    public class Pedido
    {
        [DisplayName("ID")] public int Id { get; set; }
        [DisplayName("Fecha de Pedido")] public DateTime fechaPedido { get; set; }
        [DisplayName("Apellidos")] public string apellidos { get; set; }
        [DisplayName("Nombres")] public string nombres { get; set; }
        [DisplayName("Dirección")] public string direccion { get; set; }
        [DisplayName("Ciudad de Destino")] public string ciudadDestino { get; set; }
    }

}