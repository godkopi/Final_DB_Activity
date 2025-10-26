namespace WinFormsApp4
{
    partial class ReservationForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReservationForm));
            txt_name = new TextBox();
            txt_ad = new TextBox();
            cb_event = new ComboBox();
            nm_tick = new NumericUpDown();
            cb_class = new ComboBox();
            txt_no = new TextBox();
            txt_emailad = new TextBox();
            txt_total = new TextBox();
            btn_submit = new Button();
            btn_clear = new Button();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)nm_tick).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // txt_name
            // 
            txt_name.Location = new Point(152, 212);
            txt_name.Name = "txt_name";
            txt_name.Size = new Size(212, 23);
            txt_name.TabIndex = 8;
            // 
            // txt_ad
            // 
            txt_ad.Location = new Point(152, 252);
            txt_ad.Name = "txt_ad";
            txt_ad.Size = new Size(212, 23);
            txt_ad.TabIndex = 9;
            // 
            // cb_event
            // 
            cb_event.FormattingEnabled = true;
            cb_event.Items.AddRange(new object[] { "Basketball Live", "News and Others", "Entertainment", "Car shows", "Seminar and Workshop", "Training" });
            cb_event.Location = new Point(152, 420);
            cb_event.Name = "cb_event";
            cb_event.Size = new Size(212, 23);
            cb_event.TabIndex = 10;
            // 
            // nm_tick
            // 
            nm_tick.Location = new Point(152, 496);
            nm_tick.Name = "nm_tick";
            nm_tick.Size = new Size(100, 23);
            nm_tick.TabIndex = 11;
            // 
            // cb_class
            // 
            cb_class.FormattingEnabled = true;
            cb_class.Items.AddRange(new object[] { "Upper Box", "Lower Box", "Gen Ad" });
            cb_class.Location = new Point(152, 460);
            cb_class.Name = "cb_class";
            cb_class.Size = new Size(212, 23);
            cb_class.TabIndex = 12;
            // 
            // txt_no
            // 
            txt_no.Location = new Point(152, 292);
            txt_no.Name = "txt_no";
            txt_no.Size = new Size(212, 23);
            txt_no.TabIndex = 13;
            // 
            // txt_emailad
            // 
            txt_emailad.Location = new Point(152, 332);
            txt_emailad.Name = "txt_emailad";
            txt_emailad.Size = new Size(212, 23);
            txt_emailad.TabIndex = 14;
            // 
            // txt_total
            // 
            txt_total.Location = new Point(152, 548);
            txt_total.Name = "txt_total";
            txt_total.Size = new Size(212, 23);
            txt_total.TabIndex = 15;
            // 
            // btn_submit
            // 
            btn_submit.BackColor = Color.FromArgb(24, 0, 173);
            btn_submit.FlatAppearance.BorderSize = 0;
            btn_submit.FlatStyle = FlatStyle.Flat;
            btn_submit.ForeColor = Color.White;
            btn_submit.Location = new Point(168, 596);
            btn_submit.Name = "btn_submit";
            btn_submit.Size = new Size(75, 28);
            btn_submit.TabIndex = 16;
            btn_submit.Text = "Submit";
            btn_submit.UseVisualStyleBackColor = false;
            btn_submit.Click += btn_submit_Click;
            // 
            // btn_clear
            // 
            btn_clear.BackColor = Color.FromArgb(24, 0, 173);
            btn_clear.FlatAppearance.BorderSize = 0;
            btn_clear.FlatStyle = FlatStyle.Flat;
            btn_clear.ForeColor = Color.White;
            btn_clear.Location = new Point(264, 596);
            btn_clear.Name = "btn_clear";
            btn_clear.Size = new Size(75, 28);
            btn_clear.TabIndex = 17;
            btn_clear.Text = "Clear";
            btn_clear.UseVisualStyleBackColor = false;
            btn_clear.Click += btn_clear_Click;
            // 
            // panel1
            // 
            panel1.BackgroundImage = (Image)resources.GetObject("panel1.BackgroundImage");
            panel1.Controls.Add(txt_name);
            panel1.Controls.Add(btn_clear);
            panel1.Controls.Add(txt_ad);
            panel1.Controls.Add(btn_submit);
            panel1.Controls.Add(txt_no);
            panel1.Controls.Add(txt_total);
            panel1.Controls.Add(txt_emailad);
            panel1.Controls.Add(nm_tick);
            panel1.Controls.Add(cb_class);
            panel1.Controls.Add(cb_event);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 720);
            panel1.TabIndex = 18;
            // 
            // ReservationForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(801, 714);
            Controls.Add(panel1);
            Name = "ReservationForm";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)nm_tick).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private TextBox txt_name;
        private TextBox txt_ad;
        private ComboBox cb_event;
        private NumericUpDown nm_tick;
        private ComboBox cb_class;
        private TextBox txt_no;
        private TextBox txt_emailad;
        private TextBox txt_total;
        private Button btn_submit;
        private Button btn_clear;
        private Panel panel1;
    }
}
