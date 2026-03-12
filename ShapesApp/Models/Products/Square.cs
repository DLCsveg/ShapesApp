using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapesApp.Models.Products
{
    public class Square : Product
    {
        public override string Draw() => $"Квадрат ({Color})";
    }
}
