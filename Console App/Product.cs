using System;
using System.Collections.Generic;
using System.Text;

namespace Console_App
{
    public class Product:BaseEntity
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public override string ToString()
        {
            return $"ID: {Id} | Ad: {Name} | Qiymet: {Price} AZN";
        }
    }
}
