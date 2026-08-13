using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace SpaceShooterWPF4B
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        private bool goLeft, goRight;   //do obslugi poruszania gracza
        public bool isBossAlive = false;    //blokada zeby nie tworzylo sie pare bossow na raz
        int bossHits = 0; //licznik trafien bossa
        int bossMinHits = 0;
        int bossID = 0; //typ bossa ktory sie pojawi
        int asteroidRate = 30; //szybkosc pojawiania steroid w zalesnozsci od fali

        //do tworzenia tickow gry
        private DispatcherTimer gameTimer = new DispatcherTimer();

        //listy akturalnych na planszy wszytskich duszkow
        private List<Bullet> bullets = new List<Bullet>();
        private List<Asteroid> asteroids = new List<Asteroid>();
        private List<EnemyBullets> enemyBullets = new List<EnemyBullets>();
        private List<Boss> bosss = new List<Boss>();

        private Random random = new Random();
        public long Scorepoints = 0;
        public int Healthpoints = 3;


        public MainWindow()
        {
            InitializeComponent();
            LabelBoss.Visibility = Visibility.Hidden;
            LabelOver.Visibility = Visibility.Hidden;
            gameTimer.Tick += GameLoop;
            gameTimer.Interval = TimeSpan.FromMilliseconds(10);
            gameTimer.Start();

        }
        //IMPLEMENTACJA ASTEROIDY ORAZ JEJ SPAWN NA MAPIE GŁÓWNEJ
        private void GameLoop(object? sender, EventArgs e)
        {

            if (goLeft && Canvas.GetLeft(playerShip) > 0)
            {
                Canvas.SetLeft(playerShip, Canvas.GetLeft(playerShip) - 10);
            }
            if (goRight && Canvas.GetLeft(playerShip) + 50 < Application.Current.MainWindow.Width)
            {
                Canvas.SetLeft(playerShip, Canvas.GetLeft(playerShip) + 10);
            }

            BossEvent();

            if (random.Next(asteroidRate) == 1) //tworzenie spadajacej asteroidy w odstepach czasu
            {
                int x = random.Next(0, (int)this.Width - 50);
                asteroids.Add(new Asteroid(gameCanvas, x, -50, random.Next(2, 6)));
            }

            foreach (var asteroid in asteroids.ToArray()) //asteroidy
            {
                asteroid.Move();// ruch asteroidy co tick
                if (asteroid.Position.Y > this.Height) //usuwanie gdy poza ekranem
                {
                    gameCanvas.Children.Remove(asteroid.Image);
                    asteroids.Remove(asteroid);
                }
                if (IsCollision(playerShip, asteroid.Image)) //usuwanie gdy zderzenie z statkiem
                {
                    gameCanvas.Children.Remove(asteroid.Image);
                    asteroids.Remove(asteroid);

                    UpadteHealthPoints();
                }
            }

            

            foreach (var bullet in bullets.ToArray()) //pociski sprawdzanie dotyku i ruch
            {
                //OBSLUGA POCISKOW
                bullet.Move(); //ruch pocisku co tick
                if (bullet.Position.Y > this.Height) //usuwanie gdy poza ekranem
                {
                    gameCanvas.Children.Remove(bullet.Image);
                    bullets.Remove(bullet);
                }

                //OBSLUGA ASTEROID
                foreach (var asteroid in asteroids.ToArray()) //usuwanie asteroid gdy drzenie z pociskiem
                {
                    if (IsCollision(asteroid.Image, bullet.Image))
                    {
                        gameCanvas.Children.Remove(bullet.Image);
                        bullets.Remove(bullet);

                        gameCanvas.Children.Remove(asteroid.Image);
                        asteroids.Remove(asteroid);
                        Scorepoints = Scorepoints + 100;
                        LabelPoints.Content = "Points: " + Scorepoints;
                    }
                }

               
                

                //OBSLUGA BOSSA
                foreach (var b in bosss.ToArray()) //liczenie trafien bossa
                {
                    if (IsCollision(b.Image, bullet.Image))
                    {
                        bossHits++;
                        gameCanvas.Children.Remove(bullet.Image);
                        bullets.Remove(bullet);
                        if (bossHits >= bossMinHits)
                        {
                            gameCanvas.Children.Remove(b.Image);
                            bosss.Remove(b);
                            isBossAlive = false;
                            LabelBoss.Visibility = Visibility.Hidden;
                            LabelWave.Visibility = Visibility.Visible;
                        }
                    }
                }

                //poruszanie bossa
                if (isBossAlive == true)
                {
                    foreach (var boss in bosss.ToArray())
                    {
                        switch(bossID)
                        {
                            case 1:
                                if (random.Next(asteroidRate) == 1)
                                {
                                    boss.Move(); //spowolniony ruch
                                }
                                break;
                            case 2:
                                if (random.Next(asteroidRate) == 1)
                                {
                                    boss.Move(); 
                                }
                                if (random.Next(20) == 1)
                                {
                                    boss.Glitch();//aktywacja umiejętności glitch
                                }
                                break;
                            case 3:
                                if (random.Next(asteroidRate + 2) == 1)
                                {
                                    boss.Move();
                                    
                                }
                                break;
                        }

                        if (boss.Position.Y >= 500) //gdy wyjdzie poza mape przegrana
                        {
                            GameOver();
                        }
                        
                    }
                }
            }

        }

       /* private void LaserRain()//deszcz pociskow ostatni etap
        {
            if (isBossAlive == true && bossID == 3) 
            {
                if (random.Next(10) == 1) //twtworzenie laserka
                {
                    int x = random.Next(0, (int)this.Width - 50);
                    enemyBullets.Add(new EnemyBullets(gameCanvas, x + 40, 50, random.Next(2, 6)));
                }
                foreach (var bullet in enemyBullets.ToArray())
                {
                    bullet.Move();
                    if (bullet.Position.Y > this.Height) //usuwanie gdy poza ekranem
                    {
                        gameCanvas.Children.Remove(bullet.Image);
                        enemyBullets.Remove(bullet);
                    }
                    if (IsCollision(playerShip, bullet.Image)) //usuwanie gdy zderzenie z statkiem
                    {
                        gameCanvas.Children.Remove(bullet.Image);
                        enemyBullets.Remove(bullet);

                        UpadteHealthPoints();
                    }
                }
            }
          
        }*/

        void ShootBullet() //obsluga strzelania 
        {
            bullets.Add(new Bullet(gameCanvas, Canvas.GetLeft(playerShip) + 15, Canvas.GetTop(playerShip)));
           
        }
        void UpadteHealthPoints() //obsluga zyc 
        {
            if (Healthpoints > 0) //zmniejszenie zyc
            {
                Healthpoints = Healthpoints - 1;
                LabelHealth.Content = "Health: " + Healthpoints;
            }
            if (Healthpoints == 0) //wybuch statku
            {
                GameOver();
                playerShip.Source = new BitmapImage(new Uri("./assets/explosion.png", UriKind.Relative));
            }

        }

        void GameOver() //obsluga zakonczenia gry
        {
            gameTimer.Stop(); //zastrzymanie czasu
            LabelHealth.Content = "Health: DEAD"; //gameoverscreen
            LabelOver.Visibility = Visibility.Visible;
            foreach (var asteroid in asteroids.ToArray()) //usuwanie asteroid
            {
                gameCanvas.Children.Remove(asteroid.Image);
                asteroids.Remove(asteroid);
            }
            foreach (var laser in bullets.ToArray()) //usuwanie pociskow
            {
                gameCanvas.Children.Remove(laser.Image);
                bullets.Remove(laser);
            }
        }
        void BossEvent() //warunki do stworzenia bossa
        {
            if (isBossAlive == false) //dziala tylko gdy nie ma bossa na mapie
            {
                switch (Scorepoints) //tworzenie bossa w zaleznosci od ilosci puntkow
                {
                    case 1000:
                        bossID = 1;
                        bosss.Add(new Boss(gameCanvas, 400, -100, 1));
                        isBossAlive = true;
                        LabelBoss.Visibility = Visibility.Visible;
                        LabelWave.Visibility = Visibility.Hidden;
                        LabelWave.Content = "WAVE " + (bossID + 1).ToString();
                        break;
                    case 2000:
                        bossID = 2;
                        bosss.Add(new Boss(gameCanvas, 400, -100, 1));
                        isBossAlive = true;
                        LabelBoss.Visibility = Visibility.Visible;
                        LabelWave.Visibility = Visibility.Hidden;
                        LabelWave.Content = "WAVE " + (bossID + 1).ToString();
                        break;
                    case 3500:
                        bossID = 3;
                        bosss.Add(new Boss(gameCanvas, 400, -100, 1));
                        isBossAlive = true;
                        LabelBoss.Visibility = Visibility.Visible;
                        LabelWave.Visibility = Visibility.Hidden;
                        LabelWave.Content = "WAVE " + (bossID + 1).ToString();
                        break;
                    default:
                        break;
                }

                switch (bossID) //ustawianie poziomu trdunosci w zaleznosci od poziomu bossa
                {
                    case 1:
                        bossMinHits = 10;
                        asteroidRate = 30;
                        break;
                    case 2:
                        bossMinHits = 10;
                        asteroidRate = 20;
                        break;
                    case 3:
                        bossMinHits = 15;
                        asteroidRate = 10;
                        break;
                    default:
                        break;
                }
            }
        }

        private bool IsCollision(Image a, Image b)
        {
            double aLeft = Canvas.GetLeft(a);
            double aTop = Canvas.GetTop(a);
            double aRight = aLeft + a.Width;
            double aBottom = aTop + a.Height;

            double bLeft = Canvas.GetLeft(b);
            double bTop = Canvas.GetTop(b);
            double bRight = bLeft + b.Width;
            double bBottom = bTop + b.Height;

            return aLeft < bRight && aRight > bLeft && aTop < bBottom && aBottom > bTop;
        } //obsluga kolizji elementow

        //OBSLUGA PORUSZANIA
        private void Window_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Left) { goLeft = false; }
            if (e.Key == Key.Right) { goRight = false; }
        }
        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Left) { goLeft = true; }
            if (e.Key == Key.Right) { goRight = true; }
            if (e.Key == Key.Space) { ShootBullet(); }
        }
    }
}
