using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

namespace AmoebaSL
{
    public partial class MainPage : UserControl
    {
        private int WW = App.storyTeller.world.Width;
        private int WH = App.storyTeller.world.Height;

        XButton[,] button;
        private Amoeba.World.Point ResponsePoint;
        private bool nyomhatod = false;

        private Color green = Color.FromArgb(128, 0, 255, 0);
        private Color red = Color.FromArgb(128, 255, 0, 0);

        public MainPage()
        {
            InitializeComponent();
            button = new XButton[WW, WH];
            for (int y = 0; y < WH; y++)
            {
                for (int x = 0; x < WW; x++)
                {
                    button[x, y] = new XButton(x * 20, y * 20 + 50, 20, 20);
                    button[x, y].Position = new Amoeba.World.Point(x, y);
                    button[x, y].MouseLeftButtonDown += new MouseButtonEventHandler(buttonarray_MouseLeftButtonDown);
                    this.LayoutRoot.Children.Add(button[x,y]);
                }
            }
        }
        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            App.guihid.MustStep += new Amoeba.World.PointEventHandler(guihid_MustStep);
            App.storyTeller.world.WorldChanged += new Amoeba.World.PointEventHandler(world_WorldChanged);
            App.storyTeller.Win += new Amoeba.World.PlayerEventHandler(storyTeller_Win);

            App.storyTeller.BeginGameAsync();
        }

        void buttonarray_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (nyomhatod)
            {
                ResponsePoint = ((XButton)sender).Position;
            }
        }

        private delegate void MethodDelegate();
        void guihid_MustStep(object sender, Amoeba.World.PointEventArgs e)
        {
            ResponsePoint = null;
            this.Dispatcher.BeginInvoke(new MethodDelegate(panel1_Enabled_true));
            while (ResponsePoint == null)
            {
                try
                {
                    System.Threading.Thread.Sleep(10);
                }
                catch (Exception)
                {
                    return;
                }
            }
            this.Dispatcher.BeginInvoke(new MethodDelegate(panel1_Enabled_false));
            e.point = ResponsePoint;
        }
        private void panel1_Enabled_true()
        {
            //this.panel1.Enabled = true;
            nyomhatod = true;
        }
        private void panel1_Enabled_false()
        {
            //this.panel1.Enabled = false;
            nyomhatod = false;
        }

        private delegate void ChangeButtonStateDelegate(Amoeba.World.Point point, Color color);
        private void world_WorldChanged(object sender, Amoeba.World.PointEventArgs e)
        {
            Amoeba.World.World world = (Amoeba.World.World)sender;
            int i = world[e.point];
            Color color;
            switch (i)
            {
                case 1:
                    color = green;
                    break;
                case 2:
                    color = red;
                    break;
                case 3:
                    color = Colors.Blue;
                    break;
                case 4:
                    color = Colors.Purple;
                    break;
                case 5:
                    color = Colors.Yellow;
                    break;
                default:
                    color = Colors.Black;
                    break;
            }
            this.Dispatcher.BeginInvoke(new ChangeButtonStateDelegate(ChangeButtonState), new object[] { e.point, color });
        }
        private void ChangeButtonState(Amoeba.World.Point point, Color color)
        {
            button[point.X, point.Y].BackColor = color;
        }

        private delegate void WinDelegate(string Winner);
        void storyTeller_Win(object sender, Amoeba.World.PlayerEventArgs e)
        {
            System.Threading.Thread.Sleep(100);
            this.Dispatcher.BeginInvoke(new WinDelegate(Win), new object[] { App.storyTeller.PlayerName(e.PlayerNr) } );
        }
        private void Win(string Winner)
        {
            MessageBox.Show(Winner, "The Winner:",MessageBoxButton.OK);
        }

        private void xButton1_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            App.storyTeller.InterruptGameAsync();
            App.ResetUniverse();
            App.guihid.MustStep += new Amoeba.World.PointEventHandler(guihid_MustStep);
            App.storyTeller.world.WorldChanged += new Amoeba.World.PointEventHandler(world_WorldChanged);
            App.storyTeller.Win += new Amoeba.World.PlayerEventHandler(storyTeller_Win);
            for (int y = 0; y < WH; y++)
            {
                for (int x = 0; x < WW; x++)
                {
                    button[x, y].Reset();
                }
            }
            App.storyTeller.BeginGameAsync();
        }
    }
}
