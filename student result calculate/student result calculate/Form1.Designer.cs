namespace student_result_calculate
{
    partial class Form1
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
            this.lblproramingmarks = new System.Windows.Forms.Label();
            this.lblstudentname = new System.Windows.Forms.Label();
            this.lbldatabasemarks = new System.Windows.Forms.Label();
            this.lblnetworkingmarks = new System.Windows.Forms.Label();
            this.txtstudentname = new System.Windows.Forms.TextBox();
            this.txtnetworking = new System.Windows.Forms.TextBox();
            this.txtdatabase = new System.Windows.Forms.TextBox();
            this.txtprograming = new System.Windows.Forms.TextBox();
            this.btncalculate = new System.Windows.Forms.Button();
            this.lbltotal = new System.Windows.Forms.Label();
            this.lblgrade = new System.Windows.Forms.Label();
            this.lblaverage = new System.Windows.Forms.Label();
            this.lblstatus = new System.Windows.Forms.Label();
            this.lbltotalmarks = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblproramingmarks
            // 
            this.lblproramingmarks.AutoSize = true;
            this.lblproramingmarks.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblproramingmarks.Location = new System.Drawing.Point(45, 70);
            this.lblproramingmarks.Name = "lblproramingmarks";
            this.lblproramingmarks.Size = new System.Drawing.Size(194, 25);
            this.lblproramingmarks.TabIndex = 0;
            this.lblproramingmarks.Text = "Programing Marks:";
            // 
            // lblstudentname
            // 
            this.lblstudentname.AutoSize = true;
            this.lblstudentname.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblstudentname.Location = new System.Drawing.Point(70, 30);
            this.lblstudentname.Name = "lblstudentname";
            this.lblstudentname.Size = new System.Drawing.Size(156, 25);
            this.lblstudentname.TabIndex = 1;
            this.lblstudentname.Text = "Student Name:";
            // 
            // lbldatabasemarks
            // 
            this.lbldatabasemarks.AutoSize = true;
            this.lbldatabasemarks.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbldatabasemarks.Location = new System.Drawing.Point(56, 110);
            this.lbldatabasemarks.Name = "lbldatabasemarks";
            this.lbldatabasemarks.Size = new System.Drawing.Size(176, 25);
            this.lbldatabasemarks.TabIndex = 3;
            this.lbldatabasemarks.Text = "Database Marks:";
            // 
            // lblnetworkingmarks
            // 
            this.lblnetworkingmarks.AutoSize = true;
            this.lblnetworkingmarks.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblnetworkingmarks.Location = new System.Drawing.Point(47, 150);
            this.lblnetworkingmarks.Name = "lblnetworkingmarks";
            this.lblnetworkingmarks.Size = new System.Drawing.Size(191, 25);
            this.lblnetworkingmarks.TabIndex = 2;
            this.lblnetworkingmarks.Text = "Networking Marks:";
            // 
            // txtstudentname
            // 
            this.txtstudentname.Location = new System.Drawing.Point(245, 21);
            this.txtstudentname.Name = "txtstudentname";
            this.txtstudentname.Size = new System.Drawing.Size(236, 26);
            this.txtstudentname.TabIndex = 4;
            this.txtstudentname.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // txtnetworking
            // 
            this.txtnetworking.Location = new System.Drawing.Point(245, 150);
            this.txtnetworking.Name = "txtnetworking";
            this.txtnetworking.Size = new System.Drawing.Size(236, 26);
            this.txtnetworking.TabIndex = 5;
            // 
            // txtdatabase
            // 
            this.txtdatabase.Location = new System.Drawing.Point(245, 110);
            this.txtdatabase.Name = "txtdatabase";
            this.txtdatabase.Size = new System.Drawing.Size(236, 26);
            this.txtdatabase.TabIndex = 6;
            this.txtdatabase.TextChanged += new System.EventHandler(this.textBox3_TextChanged);
            // 
            // txtprograming
            // 
            this.txtprograming.Location = new System.Drawing.Point(245, 67);
            this.txtprograming.Name = "txtprograming";
            this.txtprograming.Size = new System.Drawing.Size(236, 26);
            this.txtprograming.TabIndex = 7;
            this.txtprograming.TextChanged += new System.EventHandler(this.textBox4_TextChanged);
            // 
            // btncalculate
            // 
            this.btncalculate.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btncalculate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncalculate.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.btncalculate.Location = new System.Drawing.Point(245, 194);
            this.btncalculate.Name = "btncalculate";
            this.btncalculate.Size = new System.Drawing.Size(148, 46);
            this.btncalculate.TabIndex = 8;
            this.btncalculate.Text = "Calculate";
            this.btncalculate.UseVisualStyleBackColor = false;
            this.btncalculate.Click += new System.EventHandler(this.btncalculate_Click);
            // 
            // lbltotal
            // 
            this.lbltotal.AutoSize = true;
            this.lbltotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltotal.Location = new System.Drawing.Point(57, 268);
            this.lbltotal.Name = "lbltotal";
            this.lbltotal.Size = new System.Drawing.Size(115, 22);
            this.lbltotal.TabIndex = 9;
            this.lbltotal.Text = "Total Marks";
            // 
            // lblgrade
            // 
            this.lblgrade.AutoSize = true;
            this.lblgrade.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblgrade.Location = new System.Drawing.Point(90, 342);
            this.lblgrade.Name = "lblgrade";
            this.lblgrade.Size = new System.Drawing.Size(71, 22);
            this.lblgrade.TabIndex = 10;
            this.lblgrade.Text = "Grade:";
            this.lblgrade.Click += new System.EventHandler(this.label2_Click);
            // 
            // lblaverage
            // 
            this.lblaverage.AutoSize = true;
            this.lblaverage.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblaverage.Location = new System.Drawing.Point(76, 308);
            this.lblaverage.Name = "lblaverage";
            this.lblaverage.Size = new System.Drawing.Size(90, 22);
            this.lblaverage.TabIndex = 11;
            this.lblaverage.Text = "Average:";
            // 
            // lblstatus
            // 
            this.lblstatus.AutoSize = true;
            this.lblstatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblstatus.Location = new System.Drawing.Point(38, 375);
            this.lblstatus.Name = "lblstatus";
            this.lblstatus.Size = new System.Drawing.Size(136, 22);
            this.lblstatus.TabIndex = 12;
            this.lblstatus.Text = "Result Status:";
            // 
            // lbltotalmarks
            // 
            this.lbltotalmarks.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbltotalmarks.Location = new System.Drawing.Point(213, 254);
            this.lbltotalmarks.Name = "lbltotalmarks";
            this.lbltotalmarks.Size = new System.Drawing.Size(220, 36);
            this.lbltotalmarks.TabIndex = 13;
            // 
            // label2
            // 
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Location = new System.Drawing.Point(213, 294);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(220, 33);
            this.label2.TabIndex = 13;
            // 
            // label3
            // 
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Location = new System.Drawing.Point(213, 329);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(220, 33);
            this.label3.TabIndex = 14;
            // 
            // label4
            // 
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Location = new System.Drawing.Point(213, 362);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(220, 33);
            this.label4.TabIndex = 15;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lbltotalmarks);
            this.Controls.Add(this.lblstatus);
            this.Controls.Add(this.lblaverage);
            this.Controls.Add(this.lblgrade);
            this.Controls.Add(this.lbltotal);
            this.Controls.Add(this.btncalculate);
            this.Controls.Add(this.txtprograming);
            this.Controls.Add(this.txtdatabase);
            this.Controls.Add(this.txtnetworking);
            this.Controls.Add(this.txtstudentname);
            this.Controls.Add(this.lbldatabasemarks);
            this.Controls.Add(this.lblnetworkingmarks);
            this.Controls.Add(this.lblstudentname);
            this.Controls.Add(this.lblproramingmarks);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblproramingmarks;
        private System.Windows.Forms.Label lblstudentname;
        private System.Windows.Forms.Label lbldatabasemarks;
        private System.Windows.Forms.Label lblnetworkingmarks;
        private System.Windows.Forms.TextBox txtstudentname;
        private System.Windows.Forms.TextBox txtnetworking;
        private System.Windows.Forms.TextBox txtdatabase;
        private System.Windows.Forms.TextBox txtprograming;
        private System.Windows.Forms.Button btncalculate;
        private System.Windows.Forms.Label lbltotal;
        private System.Windows.Forms.Label lblgrade;
        private System.Windows.Forms.Label lblaverage;
        private System.Windows.Forms.Label lblstatus;
        private System.Windows.Forms.Label lbltotalmarks;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
    }
}

