using ShapesApp.Models.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace ShapesApp.Models.Factories
{
    public class GreenShapeFactory : IShapeFactory
    {
        public string ColorName => "Зелёный";
        public Brush ColorBrush => Brushes.Green;

        public Product CreateCircle() => new Circle { Color = ColorName };
        public Product CreateSquare() => new Square { Color = ColorName };
        public Product CreateTriangle() => new Triangle { Color = ColorName };
    }
}
