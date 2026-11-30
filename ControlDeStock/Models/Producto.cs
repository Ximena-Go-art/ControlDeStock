using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ControlDeStock.Models
{
    public class Producto
    {
        public string? _id { get; set; }
        public string nombre { get; set; }
        public string categoria { get; set; }
        public decimal presio { get; set; }
        public int stock_actual { get; set; }

        public override string ToString()
        {
            return nombre;
        }
    }
}
