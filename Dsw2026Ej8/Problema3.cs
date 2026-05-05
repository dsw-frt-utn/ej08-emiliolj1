using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8
{
    public class Problema3
    {
        public string CompararCopias(int originalValue, Product product)
        {
            int valorOriginal = originalValue;
            valorOriginal = valorOriginal++;
            var local = product;
            local.description = "Nueva Descripcion";

            return $"{originalValue}-{valorOriginal}-{local.description}";
        }
    }
}
