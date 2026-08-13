using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace SpaceShooterWPF4B
{
    public class Bullet : Entity
    {
        public Bullet(Canvas gameCanvas, double x, double y) 
            : base("./assets/laser.png", x, y, 20, 20, 20)
        {
            gameCanvas.Children.Add(Image);
        }

        public override void Move()
        {
            Position = new Point(Position.X, Position.Y - Speed);
            Canvas.SetTop(Image, Position.Y);
        }
    }
}
