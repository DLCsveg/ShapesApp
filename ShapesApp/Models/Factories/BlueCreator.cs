using ShapesApp.Models.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapesApp.Models.Factories
{
    public class BlueCreator : Creator
    {
        public override Product CreateCircle() => new Circle { Color = "Синий" };
        public override Product CreateSquare() => new Square { Color = "Синий" };
        public override Product CreateTriangle() => new Triangle { Color = "Синий" };
    }
}
