using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
namespace SpaceShooterWPF4B
{

    public class Boss : Entity
    {
        private Random random = new Random();
        public Boss( Canvas gameCanvas, double x, double y, int speed) : base("./assets/boss.png", x, y, 50, 50, speed)
        {
            gameCanvas.Children.Add(Image);
        }


        public override void Move()
        {
            Position = new Point(Position.X, Position.Y + Speed);
            Canvas.SetTop(Image, Position.Y);
        }
        public void Glitch()
        {
            
            if (random.Next(40) == 1) //wydarzenie co jakis czas
            {
                
                Canvas.SetLeft(Image, Position.X + random.Next(20, 200));
            }
        }
    }
}
