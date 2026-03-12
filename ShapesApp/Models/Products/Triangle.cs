using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapesApp.Models.Products
{
    public class Triangle : Product
    {
        public override string Draw() => $"Треугольник ({Color})";
    }
}
