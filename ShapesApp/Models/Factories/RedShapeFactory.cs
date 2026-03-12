using ShapesApp.Models.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace ShapesApp.Models.Factories
{
    public class RedShapeFactory : IShapeFactory
    {
        public string ColorName => "Красный";
        public Brush ColorBrush => Brushes.Red;

        public Product CreateCircle() => new Circle { Color = ColorName };
        public Product CreateSquare() => new Square { Color = ColorName };
        public Product CreateTriangle() => new Triangle { Color = ColorName };
    }
}
