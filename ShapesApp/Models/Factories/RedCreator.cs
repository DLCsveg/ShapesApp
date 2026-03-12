using ShapesApp.Models.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapesApp.Models.Factories
{
    public class RedCreator : Creator
    {
        public override Product CreateCircle() => new Circle { Color = "Красный" };
        public override Product CreateSquare() => new Square { Color = "Красный" };
        public override Product CreateTriangle() => new Triangle { Color = "Красный" };
    }
}
