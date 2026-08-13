using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace SpaceShooterWPF4B
{
    public abstract class Entity
    {
        public Image Image { get; set; }
        public Point Position { get; set; }
        public int Speed { get; set; }

        protected Entity(string imagePath, double x, double y, int width, int height, int speed) 
        {
            Image = new Image
            {
                Source = new BitmapImage(new Uri(imagePath, UriKind.Relative)),
                Width = width,
                Height = height,
            };
            Position = new Point(x, y);
            Speed = speed;
            Canvas.SetLeft(Image, Position.X);
            Canvas.SetTop(Image, Position.Y);
        }

        public abstract void Move();
    }
}
