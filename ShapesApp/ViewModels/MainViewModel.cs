using ShapesApp.Models.Factories;
using ShapesApp.Models.Products;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ShapesApp.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {

        private IShapeFactory _factory;
        private ObservableCollection<Product> _shapes;
        private string _selectedColor;

        public ObservableCollection<string> Colors { get; } =
            new() { "Красный", "Синий", "Зелёный" };

        public ObservableCollection<Product> Shapes
        {
            get => _shapes;
            set { _shapes = value; OnPropertyChanged(); }
        }

        public string SelectedColor
        {
            get => _selectedColor;
            set
            {
                _selectedColor = value;
                CreateShapes();
                OnPropertyChanged();
            }
        }

        public MainViewModel()
        {
            Shapes = new ObservableCollection<Product>();


            _factory = new RedShapeFactory();
            SelectedColor = "Красный";
        }

        private void CreateShapes()
        {
            Shapes.Clear();

            
            _factory = SelectedColor switch
            {
                "Красный" => new RedShapeFactory(),
                "Синий" => new BlueShapeFactory(),
                "Зелёный" => new GreenShapeFactory(),
                _ => new RedShapeFactory()
            };


            Shapes.Add(_factory.CreateCircle());
            Shapes.Add(_factory.CreateSquare());
            Shapes.Add(_factory.CreateTriangle());
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}