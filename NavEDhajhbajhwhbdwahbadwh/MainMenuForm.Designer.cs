namespace NavEDhajhbajhwhbdwahbadwh
{
    partial class MainMenuForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Dashboard1 = new Panel();
            userBox = new PictureBox();
            MenucomboBox1 = new ComboBox();
            MAPpictureBox1 = new PictureBox();
            NavpictureBox2 = new PictureBox();
            Dashboard1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)userBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)MAPpictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)NavpictureBox2).BeginInit();
            SuspendLayout();
            // 
            // Dashboard1
            // 
            Dashboard1.Controls.Add(userBox);
            Dashboard1.Controls.Add(MenucomboBox1);
            Dashboard1.Location = new Point(12, 12);
            Dashboard1.Name = "Dashboard1";
            Dashboard1.Size = new Size(371, 51);
            Dashboard1.TabIndex = 0;
            Dashboard1.Paint += Dashboard1_Paint;
            // 
            // userBox
            // 
            userBox.Location = new Point(12, -8);
            userBox.Name = "userBox";
            userBox.Size = new Size(59, 59);
            userBox.TabIndex = 1;
            userBox.TabStop = false;
            userBox.Click += pictureBox1_Click_1;
            // 
            // MenucomboBox1
            // 
            MenucomboBox1.FormattingEnabled = true;
            MenucomboBox1.ItemHeight = 20;
            MenucomboBox1.Location = new Point(233, 12);
            MenucomboBox1.Name = "MenucomboBox1";
            MenucomboBox1.Size = new Size(135, 28);
            MenucomboBox1.TabIndex = 0;
            MenucomboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // MAPpictureBox1
            // 
            MAPpictureBox1.Location = new Point(12, 69);
            MAPpictureBox1.Name = "MAPpictureBox1";
            MAPpictureBox1.Size = new Size(371, 585);
            MAPpictureBox1.TabIndex = 1;
            MAPpictureBox1.TabStop = false;
            MAPpictureBox1.Click += pictureBox1_Click;
            // 
            // NavpictureBox2
            // 
            NavpictureBox2.Location = new Point(175, 537);
            NavpictureBox2.Name = "NavpictureBox2";
            NavpictureBox2.Size = new Size(58, 62);
            NavpictureBox2.TabIndex = 2;
            NavpictureBox2.TabStop = false;
            // 
            // MainMenuForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(395, 666);
            Controls.Add(NavpictureBox2);
            Controls.Add(MAPpictureBox1);
            Controls.Add(Dashboard1);
            Name = "MainMenuForm";
            Text = "MainMenuForm";
            Load += MainMenuForm_Load;
            Dashboard1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)userBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)MAPpictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)NavpictureBox2).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel Dashboard1;
        private PictureBox MAPpictureBox1;
        private PictureBox NavpictureBox2;
        private ComboBox MenucomboBox1;
        private PictureBox userBox;
    }
}