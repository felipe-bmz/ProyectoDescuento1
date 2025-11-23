using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoDescuento
{
    public class Alimento : Producto
    {
        public Alimento(string nombre, decimal precio) : base (nombre, precio) { }
        
        public override decimal CalcularDescuento()
        {
            return Precio * 0.02m;
        }
    }
    
    }

