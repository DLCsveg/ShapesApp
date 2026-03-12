using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapesApp.Models.Products
{
    public abstract class Product
    {
        public string Color { get; set; }
        public abstract string Draw();
    }
}
