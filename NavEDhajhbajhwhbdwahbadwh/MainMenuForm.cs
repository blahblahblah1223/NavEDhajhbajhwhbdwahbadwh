using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Drawing;
using System.Drawing.Drawing2D;


namespace NavEDhajhbajhwhbdwahbadwh
{
    public partial class MainMenuForm : Form
    {
        public MainMenuForm()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string choice = MenucomboBox1.SelectedItem.ToString();
            if (choice == "🚪 Exit")
            {
                Application.Exit();
            }
            else if (choice == "🗺 Campus Map")
            {

            }
            else if (choice == "♿ Accessible Routes")
            {

            }
            MessageBox.Show($"You selected {choice}");
        }

        private void MainMenuForm_Load(object sender, EventArgs e)
        {
            UIHelper.RoundPictureBox(MAPpictureBox1, 30);
            MAPpictureBox1.Image = Image.FromFile("C:\\Users\\Drew\\source\\repos\\NavEDhajhbajhwhbdwahbadwh\\NavEDhajhbajhwhbdwahbadwh\\Images\\samplecampus.png");
            MAPpictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            NavpictureBox2.Image = Image.FromFile("C:\\Users\\Drew\\source\\repos\\NavEDhajhbajhwhbdwahbadwh\\NavEDhajhbajhwhbdwahbadwh\\Images\\nav1.png");
            NavpictureBox2.BackColor = Color.Transparent;
            NavpictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            userBox.Image = Image.FromFile("C:\\Users\\Drew\\source\\repos\\NavEDhajhbajhwhbdwahbadwh\\NavEDhajhbajhwhbdwahbadwh\\Images\\user.png");
            UIHelper.RoundPictureBox(userBox, userBox.Width / 2);
            userBox.SizeMode = PictureBoxSizeMode.StretchImage;
            MenucomboBox1.Items.Add("🗺 Campus Map");   // ✅
            MenucomboBox1.Items.Add("♿ Accessible Routes");     // ✅
            MenucomboBox1.Items.Add("📅 Events & Announcements");
            MenucomboBox1.Items.Add("📖 Class Schedule");
            MenucomboBox1.Items.Add("⚙️ Profile / Settings");
            MenucomboBox1.Items.Add("❓ Help / Assistant");
            MenucomboBox1.Items.Add("🚪 Exit");
            MenucomboBox1.SelectedIndex = 0;

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {

        }

        private void Dashboard1_Paint(object sender, PaintEventArgs e)
        {
            Dashboard1.BackColor = ColorTranslator.FromHtml("#70708C");
        }
    }
    public static class UIHelper
    {
        public static void RoundPictureBox(PictureBox picBox, int radius)
        {
            GraphicsPath gp = new GraphicsPath();
            gp.StartFigure();
            gp.AddArc(new Rectangle(0, 0, radius, radius), 180, 90);
            gp.AddArc(new Rectangle(picBox.Width - radius, 0, radius, radius), 270, 90);
            gp.AddArc(new Rectangle(picBox.Width - radius, picBox.Height - radius, radius, radius), 0, 90);
            gp.AddArc(new Rectangle(0, picBox.Height - radius, radius, radius), 90, 90);
            gp.CloseFigure();

            picBox.Region = new Region(gp); // apply rounded shape
        }
    }
}
