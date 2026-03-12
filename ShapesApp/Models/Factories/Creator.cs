using ShapesApp.Models.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapesApp.Models.Factories
{
    public abstract class Creator
    {
        public abstract Product CreateCircle();
        public abstract Product CreateSquare();
        public abstract Product CreateTriangle();
    }
}
