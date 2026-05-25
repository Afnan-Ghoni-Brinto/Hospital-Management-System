namespace testHMS
{
    partial class adminPanel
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
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.AdminMainPanel = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.addNewTestBtn = new System.Windows.Forms.Button();
            this.adminAppointmentBookingBtn = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.adminPatientRegisterBtn = new System.Windows.Forms.Button();
            this.addnewUserBtn = new System.Windows.Forms.Button();
            this.adminPayment = new System.Windows.Forms.Button();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 400F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.AdminMainPanel, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1601, 821);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // AdminMainPanel
            // 
            this.AdminMainPanel.AutoScroll = true;
            this.AdminMainPanel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.AdminMainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.AdminMainPanel.Location = new System.Drawing.Point(403, 2);
            this.AdminMainPanel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.AdminMainPanel.Name = "AdminMainPanel";
            this.AdminMainPanel.Size = new System.Drawing.Size(1195, 817);
            this.AdminMainPanel.TabIndex = 3;
            this.AdminMainPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.panel4_Paint);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.addNewTestBtn);
            this.panel1.Controls.Add(this.adminAppointmentBookingBtn);
            this.panel1.Controls.Add(this.adminPayment);
            this.panel1.Controls.Add(this.button2);
            this.panel1.Controls.Add(this.adminPatientRegisterBtn);
            this.panel1.Controls.Add(this.addnewUserBtn);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 2);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(394, 817);
            this.panel1.TabIndex = 0;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // addNewTestBtn
            // 
            this.addNewTestBtn.BackColor = System.Drawing.Color.Aquamarine;
            this.addNewTestBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.addNewTestBtn.Location = new System.Drawing.Point(29, 47);
            this.addNewTestBtn.Margin = new System.Windows.Forms.Padding(4);
            this.addNewTestBtn.Name = "addNewTestBtn";
            this.addNewTestBtn.Size = new System.Drawing.Size(296, 49);
            this.addNewTestBtn.TabIndex = 0;
            this.addNewTestBtn.Text = "Add User Type";
            this.addNewTestBtn.UseVisualStyleBackColor = false;
            this.addNewTestBtn.Click += new System.EventHandler(this.addNewTestBtn_Click);
            // 
            // adminAppointmentBookingBtn
            // 
            this.adminAppointmentBookingBtn.BackColor = System.Drawing.Color.Aquamarine;
            this.adminAppointmentBookingBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.adminAppointmentBookingBtn.Location = new System.Drawing.Point(29, 250);
            this.adminAppointmentBookingBtn.Margin = new System.Windows.Forms.Padding(4);
            this.adminAppointmentBookingBtn.Name = "adminAppointmentBookingBtn";
            this.adminAppointmentBookingBtn.Size = new System.Drawing.Size(296, 50);
            this.adminAppointmentBookingBtn.TabIndex = 0;
            this.adminAppointmentBookingBtn.Text = "Appointment Booking";
            this.adminAppointmentBookingBtn.UseVisualStyleBackColor = false;
            this.adminAppointmentBookingBtn.Click += new System.EventHandler(this.adminAppointmentBookingBtn_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.Aquamarine;
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.Location = new System.Drawing.Point(29, 250);
            this.button2.Margin = new System.Windows.Forms.Padding(4);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(296, 50);
            this.button2.TabIndex = 0;
            this.button2.Text = "Add New User";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.addnewUserBtn_Click);
            // 
            // adminPatientRegisterBtn
            // 
            this.adminPatientRegisterBtn.BackColor = System.Drawing.Color.Aquamarine;
            this.adminPatientRegisterBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.adminPatientRegisterBtn.Location = new System.Drawing.Point(29, 192);
            this.adminPatientRegisterBtn.Margin = new System.Windows.Forms.Padding(4);
            this.adminPatientRegisterBtn.Name = "adminPatientRegisterBtn";
            this.adminPatientRegisterBtn.Size = new System.Drawing.Size(296, 50);
            this.adminPatientRegisterBtn.TabIndex = 0;
            this.adminPatientRegisterBtn.Text = "Patient Register";
            this.adminPatientRegisterBtn.UseVisualStyleBackColor = false;
            this.adminPatientRegisterBtn.Click += new System.EventHandler(this.adminPatientRegisterBtn_click);
            // 
            // addnewUserBtn
            // 
            this.addnewUserBtn.BackColor = System.Drawing.Color.Aquamarine;
            this.addnewUserBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.addnewUserBtn.Location = new System.Drawing.Point(29, 119);
            this.addnewUserBtn.Margin = new System.Windows.Forms.Padding(4);
            this.addnewUserBtn.Name = "addnewUserBtn";
            this.addnewUserBtn.Size = new System.Drawing.Size(296, 50);
            this.addnewUserBtn.TabIndex = 0;
            this.addnewUserBtn.Text = "Add New User";
            this.addnewUserBtn.UseVisualStyleBackColor = false;
            this.addnewUserBtn.Click += new System.EventHandler(this.addnewUserBtn_Click);
            // 
            // adminPayment
            // 
            this.adminPayment.BackColor = System.Drawing.Color.Aquamarine;
            this.adminPayment.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.adminPayment.Location = new System.Drawing.Point(29, 317);
            this.adminPayment.Margin = new System.Windows.Forms.Padding(4);
            this.adminPayment.Name = "adminPayment";
            this.adminPayment.Size = new System.Drawing.Size(296, 50);
            this.adminPayment.TabIndex = 0;
            this.adminPayment.Text = "Payment";
            this.adminPayment.UseVisualStyleBackColor = false;
            this.adminPayment.Click += new System.EventHandler(this.adminPayment_Click);
            // 
            // adminPanel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1601, 821);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "adminPanel";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "adminPanel";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.adminPanel_FormClosed);
            this.Load += new System.EventHandler(this.adminPanel_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel AdminMainPanel;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button addNewTestBtn;
        private System.Windows.Forms.Button addnewUserBtn;
        private System.Windows.Forms.Button adminAppointmentBookingBtn;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button adminPatientRegisterBtn;
        private System.Windows.Forms.Button adminPayment;
    }
}