using ShapesApp.Models.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace ShapesApp.Models.Factories
{
    public interface IShapeFactory
    {
        Product CreateCircle();
        Product CreateSquare();
        Product CreateTriangle();
        string ColorName { get; }
        Brush ColorBrush { get; }
    }
}
