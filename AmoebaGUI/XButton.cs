using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing;

namespace Amoeba.GUI
{
    class XButton : System.Windows.Forms.UserControl
    {
        public Pen Border { get; set; }
        private Font font = new Font(FontFamily.GenericSerif, 6);
        private Brush brush = Brushes.Black;

        private string _text;
        public override string Text
        {
            get
            {
                return _text;
            }
            set
            {
                _text = value;
                this.Refresh();
            }
        }

        private string _text2;
        public string Text2
        {
            get { return _text2; }
            set 
            { 
                _text2 = value;
                this.Refresh();
            }
        }

        private string _text3;

        public string Text3
        {
            get { return _text3; }
            set 
            { 
                _text3 = value;
                this.Refresh(); 
            }
        }


        public XButton()
            : base()
        {
            this.Border = Pens.CornflowerBlue;
  
            this.BackColor = System.Drawing.SystemColors.Control;
        }

        public XButton(int x, int y) : this()
        {
            this.Position = new World.Point(x, y);
            this.Name = string.Format("Btn_{0:00}_{1:00}", x, y);
        }
        public Amoeba.World.Point Position { get; set; }
        public override string ToString()
        {
            return base.Name;
        }
        public void Reset()
        {
            this.Enabled = true;
            this.BackColor = System.Drawing.SystemColors.Control;
            this._text = string.Empty;
            this._text2 = string.Empty;
            this._text3 = string.Empty;
            this.Border = Pens.CornflowerBlue;
            this.Refresh();
        }
        protected override void OnPaint(System.Windows.Forms.PaintEventArgs e)
        {
            //base.OnPaint(e);
            e.Graphics.DrawString(Text, font, Brushes.Black, 1, 0);
            e.Graphics.DrawString(Text2, font, Brushes.DarkGreen, 1, 7);
            e.Graphics.DrawString(Text3, font, Brushes.DarkRed, 1, 15);
            e.Graphics.DrawRectangle(Border, 0, 0, this.Width - 1, this.Height - 1);
        }
    }
}
