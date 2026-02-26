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
    public class XButton : Control
    {
        private Brush initBrush = new SolidColorBrush(Color.FromArgb(60, 60, 150, 200));
        public Color BackColor 
        { 
            set
            {
                this.Background = new SolidColorBrush(value);
            }
        }
        public Amoeba.World.Point Position { get; set; }
        public XButton()
            : this(0, 0, 20, 20)
        {
        }
        public XButton(int X, int Y)
            : this(X, Y, 20, 20)
        {
        }
        public XButton(int X, int Y, int Width, int Height)
        {
            this.DefaultStyleKey = typeof(XButton);
            this.Background = initBrush;
            this.BorderThickness = new Thickness(1);
            this.BorderBrush = new SolidColorBrush(Color.FromArgb(128, 0, 0, 255));
            this.HorizontalAlignment = System.Windows.HorizontalAlignment.Left;
            this.VerticalAlignment = System.Windows.VerticalAlignment.Top;
            this.Margin = new Thickness(X, Y, 0, 0);
            this.Width = Width;
            this.Height = Height;
        }
        public void Reset()
        {
            this.Background = initBrush;
        }
    }
}
