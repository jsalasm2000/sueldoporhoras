// Validaciones e importaciones necesarias para Razor Pages
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace Empresa.Pages
{
    // Para calcular sueldo este es el modelo
    public class SueldoPorHoraModel : PageModel
    {
        // Esta propiedad converge el formulario y las horas que se capturan
        [BindProperty, Required, Range(0, 168)]
        public decimal HorasTrabajadas { get; set; }

        // Esta propiedad converge el formulario y las tarifas que se capturan
        [BindProperty, Required, Range(0.01, 1000)]
        public decimal TarifaHora { get; set; }

        // Arroja el resultado del cálculo
        public bool MostrarResultados { get; private set; }
        // Numero de las horas extra laboradas.
        public decimal HorasExtra { get; private set; }
        // Tarifa sobre el numero de las horas extra laboradas
        public decimal TarifaExtra { get; private set; }
        // Total del sueldo calculado.
        public decimal SueldoBruto { get; private set; }

        // Estas propiedades muestran los resultados a formato específico
        public string TarifaExtraString => TarifaExtra.ToString("C2");
        public string SueldoBrutoString => SueldoBruto.ToString("C2");

        // Método para el envío del formulario (POST).
        public void OnPost()
        {
            // Condicionante ante un modelo no valido, no se arrojan resultados
            if (!ModelState.IsValid)
            {
                MostrarResultados = false;
                return;
            }

            // De ser válido, el cálculo se realiza
            MostrarResultados = true;

            // Lógica del cálculo
            if (HorasTrabajadas <= 40)
            {
                HorasExtra = 0;
                TarifaExtra = 0;
                SueldoBruto = HorasTrabajadas * TarifaHora;
            }
            else
            {
                // De contar con horas extra, se coteja para arrojar el resultado condicionado a las horas extra
                HorasExtra = HorasTrabajadas - 40;
                TarifaExtra = TarifaHora * 1.10m;
                var sueldoBase = 40 * TarifaHora;
                var sueldoExtra = HorasExtra * TarifaExtra;
                SueldoBruto = sueldoBase + sueldoExtra;
            }
        }
    }
}
