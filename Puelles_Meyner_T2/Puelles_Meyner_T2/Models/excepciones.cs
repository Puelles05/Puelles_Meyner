using System;

namespace Puelles_Meyner_T2.Models
{
    public class CampoVacioException : Exception
    {
        public CampoVacioException(string mensaje) : base(mensaje)
        {
        }
    }
}