using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace SpaceShooterWPF4B
{
    public class EnemyBullets : Entity
    {
        public EnemyBullets(Canvas gameCanvas, double x, double y, int speed)
            : base("./assets/laser2.png", x, y, 35, 35, speed)
        {
            gameCanvas.Children.Add(Image);
        }

        public override void Move()
        {
            Position = new Point(Position.X, Position.Y + Speed);
            Canvas.SetTop(Image, Position.Y);
        }
    }
}
