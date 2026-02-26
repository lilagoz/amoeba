using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Amoeba.GUI
{
    public partial class GUI : Form
    {
        XButton[,] button;
        private int btnW = 25;
        private int btnH = 25;
        private int WW = Program.storyTeller.world.Width;
        private int WH = Program.storyTeller.world.Height;

        private Amoeba.World.Point ResponsePoint;
        private bool nyomhatod = false;

        private List<Amoeba.World.Point> oldHits = null;

        public GUI()
        {
            button = new XButton[WW,WH];
            InitializeComponent();
            Program.guihid.MustStep += new World.PointEventHandler(guihid_MustStep);
            Program.storyTeller.world.WorldChanged += new World.PointEventHandler(world_WorldChanged);
            Program.storyTeller.Win += new World.PlayerEventHandler(storyTeller_Win);
#if DEBUG
            Program.mi.Debug += new World.PointEventHandler(mi_Debug);
#endif
        }
        private void GUI_Load(object sender, EventArgs e)
        {
            this.Width =  (WW+1) * btnW + this.panel1.Left*2 + 30;
            this.Height = WH * btnH + this.panel1.Top + 100;
            //this.panel1.Width = WW * btnW;
            //this.panel1.Height = WH * btnH;
            
            for (int y = 0; y < WH ; y++)
            {
                Label l = new Label();
                l.Text = y.ToString();
                l.Location = new Point(0, y * btnH + 30);
                l.Width = 20;
                this.panel1.Controls.Add(l);
                for (int x = 0; x < WW ; x++)
                {
                    if (y == 0)
                    {
                        Label ll = new Label();
                        ll.Text = x.ToString();
                        ll.Location = new Point(x * btnW + 25, 0);
                        ll.Width = 20;
                        this.panel1.Controls.Add(ll);
                    }
                    button[x, y] = new XButton(x,y);
                    button[x, y].Location = new Point(x * btnW + 20, y * btnH + 25);
                    button[x, y].Size = new Size(btnW, btnH);
                    button[x, y].TabIndex = y * WH + x;
                    //button[x, y].Click += new EventHandler(button_Click);
                    button[x, y].MouseEnter += new EventHandler(GUI_MouseEnter);
                    button[x, y].MouseClick += new MouseEventHandler(GUI_MouseClick);
                    this.panel1.Controls.Add(button[x, y]);
                }
            }
            //this.panel1.Enabled = false;
            Program.storyTeller.BeginGameAsync();
        }

        void GUI_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == System.Windows.Forms.MouseButtons.Left)
            {
                if (nyomhatod)
                {
                    ResponsePoint = ((XButton)sender).Position;
                }
            }
#if DEBUG
            else if (e.Button == System.Windows.Forms.MouseButtons.Right)
            {
                Program.mi.DebugedPoints.Add( ((XButton)sender).Position );
                ((XButton)sender).Border = Pens.Red;
                ((XButton)sender).Text = "Debug";
                //((XButton)sender).Refresh();
            }
#endif
        }

        void GUI_MouseEnter(object sender, EventArgs e)
        {
            toolStripStatusLabel1.Text = ((XButton)sender).Position.ToString();
        }

        private delegate void DebugDelegate(World.PointEventArgs e);
        void mi_Debug(object sender, World.PointEventArgs e)
        {
            Debug(e);
        }
        private void Debug(World.PointEventArgs e)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new DebugDelegate(Debug),new object[]{ e });
            }
            else
            {
                if (oldHits != null)
                {
                    foreach (Amoeba.World.Point point in oldHits)
                    {
                        button[point.X, point.Y].Position = point;
                        button[point.X, point.Y].Text = string.Empty;
                        button[point.X, point.Y].Text2 = string.Empty;
                        button[point.X, point.Y].Text3 = string.Empty;
                    }
                }
                oldHits = e.pointList;
                foreach (Amoeba.World.Point point in e.pointList)
                {
                    switch (point.Num)
                    {
                        case 1:
                            button[point.X, point.Y].Text = "Att";
                            break;
                        case 2:
                            button[point.X, point.Y].Text = "Def";
                            break;
                        default:
                            break;
                    }
                    button[point.X, point.Y].Position = point;
                    button[point.X, point.Y].Text2 = point.Def.ToString();
                    button[point.X, point.Y].Text3 = point.Att.ToString();
                }
            }
        }

        private delegate void ChangeButtonStateDelegate(Amoeba.World.Point point, Color color);
        private void world_WorldChanged(object sender, World.PointEventArgs e)
        {
            Amoeba.World.World world = (Amoeba.World.World)sender;
            int i = world[e.point];
            Color color;
            switch (i)
            {
                case 1:
                    color = Color.LightGreen;
                    break;
                case 2:
                    color = Color.IndianRed;
                    break;
                case 3:
                    color = Color.Blue;
                    break;
                case 4:
                    color = Color.HotPink;
                    break;
                case 5:
                    color = Color.Gold;
                    break;
                default:
                    color = Color.Black;
                    break;
            }
            ChangeButtonState(e.point, color);
        }
        private void ChangeButtonState(Amoeba.World.Point point, Color color)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new ChangeButtonStateDelegate(ChangeButtonState), new object[] { point, color });
            }
            else
            {
                XButton btn = button[point.X, point.Y];
                btn.BackColor = color;
            }
        }

        private delegate void MethodDelegate();
        void guihid_MustStep(object sender, World.PointEventArgs e)
        {
            ResponsePoint = null;
            this.Invoke(new MethodDelegate(panel1_Enabled_true));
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
            this.Invoke(new MethodDelegate(panel1_Enabled_false));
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

        private void btnStart_Click(object sender, EventArgs e)
        {
            Reset();
            Program.storyTeller.BeginGameAsync();
        }
        private void Reset()
        {
            Program.storyTeller.InterruptGameAsync();
            Program.ResetUniverse();
            Program.guihid.MustStep += new World.PointEventHandler(guihid_MustStep);
            Program.storyTeller.world.WorldChanged += new World.PointEventHandler(world_WorldChanged);
            Program.storyTeller.Win += new World.PlayerEventHandler(storyTeller_Win);
#if DEBUG
            Program.mi.Debug += new World.PointEventHandler(mi_Debug);
#endif
            oldHits = null;
            for (int y = 0; y < WH; y++)
            {
                for (int x = 0; x < WW; x++)
                {
                    button[x, y].Reset();
                }
            }
        }

        void storyTeller_Win(object sender, World.PlayerEventArgs e)
        {
            MessageBox.Show(Program.storyTeller.PlayerName( e.PlayerNr ),"This Winner:");
        }

    }
}
