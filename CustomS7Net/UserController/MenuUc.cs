using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CustomS7Net.UserController
{
    public partial class MenuUc : UserControl
    {
        public event EventHandler MenuUcClick;
        public MenuUc()
        {
            InitializeComponent();

            this.Click += AllControlsClick;

            foreach (Control item in this.Controls)
            {
                item.Click += AllControlsClick;

                item.MouseEnter += MenuUc_MouseEnter;
                item.MouseLeave += MenuUc_MouseLeave;
                item.MouseUp += MenuUc_MouseUp;
                item.MouseDown += MenuUc_MouseDown;
            }
        }


        public void AllControlsClick(object sender, EventArgs e)
        {
            MenuUcClick?.Invoke(sender, e);
        }

        [Browsable(true)] //对外暴露属性
        [Description("设置控件Logo图片")]
        public Image MenuImage
        {
            get { return pictureBox1.Image; }
            set { pictureBox1.Image = value; }
        }

        [Browsable(true)]
        [Description("设置控件标签文字")]
        public string MenuText
        {
            get { return label1.Text; }
            set { label1.Text = value; }
        }

        [Browsable(false)]
        [Description("设置控件背景颜色")]
        public Color BaseMenuColor
        {
            get; set;
        } = Color.White;

        public Color EnterMenuColor
        {
            get; set;
        } = Color.AliceBlue;

        private void MenuUc_MouseEnter(object sender, EventArgs e)
        {
            this.BackColor = EnterMenuColor;
        }

        private void MenuUc_MouseLeave(object sender, EventArgs e)
        {
            this.BackColor = BaseMenuColor;
        }

        private void MenuUc_MouseDown(object sender, MouseEventArgs e)
        {
            this.BackColor = EnterMenuColor;
        }

        private void MenuUc_MouseUp(object sender, MouseEventArgs e)
        {
            this.BackColor = BaseMenuColor;
        }
    }
}
