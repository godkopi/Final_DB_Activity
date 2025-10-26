namespace WinFormsApp4
{
    partial class Records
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Records));
            dataGridView1 = new DataGridView();
            button1 = new Button();
            txt_emailad = new TextBox();
            txt_no = new TextBox();
            cb_class = new ComboBox();
            nm_tick = new NumericUpDown();
            cb_event = new ComboBox();
            txt_ad = new TextBox();
            txt_name = new TextBox();
            txt_search = new TextBox();
            cb_del = new CheckBox();
            button2 = new Button();
            txt_trans = new TextBox();
            btn_search = new Button();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nm_tick).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(432, 140);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.Size = new Size(836, 280);
            dataGridView1.TabIndex = 0;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(24, 0, 173);
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.ForeColor = Color.White;
            button1.Location = new Point(436, 436);
            button1.Name = "button1";
            button1.Size = new Size(91, 32);
            button1.TabIndex = 2;
            button1.Text = "Refresh";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // txt_emailad
            // 
            txt_emailad.Location = new Point(184, 404);
            txt_emailad.Name = "txt_emailad";
            txt_emailad.Size = new Size(208, 23);
            txt_emailad.TabIndex = 9;
            // 
            // txt_no
            // 
            txt_no.Location = new Point(184, 372);
            txt_no.Name = "txt_no";
            txt_no.Size = new Size(208, 23);
            txt_no.TabIndex = 8;
            // 
            // cb_class
            // 
            cb_class.FormattingEnabled = true;
            cb_class.Items.AddRange(new object[] { "Upper Box", "Lower Box", "Gen Ad" });
            cb_class.Location = new Point(184, 340);
            cb_class.Name = "cb_class";
            cb_class.Size = new Size(208, 23);
            cb_class.TabIndex = 7;
            // 
            // nm_tick
            // 
            nm_tick.Location = new Point(184, 304);
            nm_tick.Name = "nm_tick";
            nm_tick.Size = new Size(88, 23);
            nm_tick.TabIndex = 6;
            // 
            // cb_event
            // 
            cb_event.FormattingEnabled = true;
            cb_event.Items.AddRange(new object[] { "Basketball Live", "News and Others", "Entertainment", "Car shows", "Seminar and Workshop", "Training" });
            cb_event.Location = new Point(184, 272);
            cb_event.Name = "cb_event";
            cb_event.Size = new Size(208, 23);
            cb_event.TabIndex = 5;
            // 
            // txt_ad
            // 
            txt_ad.Location = new Point(184, 240);
            txt_ad.Name = "txt_ad";
            txt_ad.Size = new Size(208, 23);
            txt_ad.TabIndex = 4;
            // 
            // txt_name
            // 
            txt_name.Location = new Point(184, 208);
            txt_name.Name = "txt_name";
            txt_name.Size = new Size(208, 23);
            txt_name.TabIndex = 3;
            // 
            // txt_search
            // 
            txt_search.Location = new Point(224, 84);
            txt_search.Name = "txt_search";
            txt_search.Size = new Size(120, 23);
            txt_search.TabIndex = 1;
            // 
            // cb_del
            // 
            cb_del.AutoSize = true;
            cb_del.BackColor = Color.Transparent;
            cb_del.ForeColor = Color.White;
            cb_del.Location = new Point(132, 444);
            cb_del.Name = "cb_del";
            cb_del.Size = new Size(58, 19);
            cb_del.TabIndex = 30;
            cb_del.Text = "delete";
            cb_del.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            button2.BackColor = Color.Beige;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Location = new Point(272, 440);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 31;
            button2.Text = "Update";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // txt_trans
            // 
            txt_trans.Location = new Point(184, 176);
            txt_trans.Name = "txt_trans";
            txt_trans.Size = new Size(208, 23);
            txt_trans.TabIndex = 2;
            // 
            // btn_search
            // 
            btn_search.BackColor = Color.FromArgb(24, 0, 173);
            btn_search.FlatAppearance.BorderSize = 0;
            btn_search.FlatStyle = FlatStyle.Flat;
            btn_search.ForeColor = Color.White;
            btn_search.Location = new Point(356, 84);
            btn_search.Name = "btn_search";
            btn_search.Size = new Size(56, 23);
            btn_search.TabIndex = 34;
            btn_search.Text = "Search";
            btn_search.UseVisualStyleBackColor = false;
            btn_search.Click += button3_Click;
            // 
            // panel1
            // 
            panel1.BackgroundImage = (Image)resources.GetObject("panel1.BackgroundImage");
            panel1.Controls.Add(dataGridView1);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(btn_search);
            panel1.Controls.Add(txt_trans);
            panel1.Controls.Add(txt_name);
            panel1.Controls.Add(txt_search);
            panel1.Controls.Add(cb_del);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(txt_ad);
            panel1.Controls.Add(cb_event);
            panel1.Controls.Add(nm_tick);
            panel1.Controls.Add(txt_emailad);
            panel1.Controls.Add(cb_class);
            panel1.Controls.Add(txt_no);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1284, 556);
            panel1.TabIndex = 35;
            // 
            // Records
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1280, 554);
            Controls.Add(panel1);
            Name = "Records";
            Text = "Form1";
            Load += Records_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)nm_tick).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private Button button1;
        private TextBox txt_emailad;
        private TextBox txt_no;
        private ComboBox cb_class;
        private NumericUpDown nm_tick;
        private ComboBox cb_event;
        private TextBox txt_ad;
        private TextBox txt_name;
        private TextBox txt_search;
        private CheckBox cb_del;
        private Button button2;
        private TextBox txt_trans;
        private Button btn_search;
        private Panel panel1;
    }
}