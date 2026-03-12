using ShapesApp.Models.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapesApp.Models.Factories
{
    public class GreenCreator : Creator
    {
        public override Product CreateCircle() => new Circle { Color = "Зелёный" };
        public override Product CreateSquare() => new Square { Color = "Зелёный" };
        public override Product CreateTriangle() => new Triangle { Color = "Зелёный" };
    }
}
