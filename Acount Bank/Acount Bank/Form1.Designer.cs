namespace Acount_Bank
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
            this.lbldisplay = new System.Windows.Forms.Label();
            this.lbltotal = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btntotalcount = new System.Windows.Forms.Button();
            this.btnRead = new System.Windows.Forms.Button();
            this.btnclear = new System.Windows.Forms.Button();
            this.btndelete = new System.Windows.Forms.Button();
            this.btnupdate = new System.Windows.Forms.Button();
            this.btnsave = new System.Windows.Forms.Button();
            this.txtdatecreated = new System.Windows.Forms.TextBox();
            this.txtdeposit = new System.Windows.Forms.TextBox();
            this.txtacountid = new System.Windows.Forms.TextBox();
            this.txtacountname = new System.Windows.Forms.TextBox();
            this.lbldatacreated = new System.Windows.Forms.Label();
            this.lbldeposit = new System.Windows.Forms.Label();
            this.lblacountid = new System.Windows.Forms.Label();
            this.lblacountname = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // lbldisplay
            // 
            this.lbldisplay.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbldisplay.Location = new System.Drawing.Point(736, 224);
            this.lbldisplay.Name = "lbldisplay";
            this.lbldisplay.Size = new System.Drawing.Size(100, 23);
            this.lbldisplay.TabIndex = 55;
            this.lbldisplay.Click += new System.EventHandler(this.lbldisplay_Click);
            // 
            // lbltotal
            // 
            this.lbltotal.AutoSize = true;
            this.lbltotal.Location = new System.Drawing.Point(724, 181);
            this.lbltotal.Name = "lbltotal";
            this.lbltotal.Size = new System.Drawing.Size(92, 20);
            this.lbltotal.TabIndex = 54;
            this.lbltotal.Text = "Total count:";
            this.lbltotal.UseMnemonic = false;
            this.lbltotal.Click += new System.EventHandler(this.lbltotal_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(30, 284);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(660, 204);
            this.dataGridView1.TabIndex = 53;
            // 
            // btntotalcount
            // 
            this.btntotalcount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btntotalcount.Location = new System.Drawing.Point(569, 205);
            this.btntotalcount.Name = "btntotalcount";
            this.btntotalcount.Size = new System.Drawing.Size(138, 42);
            this.btntotalcount.TabIndex = 47;
            this.btntotalcount.Text = "Total Count:";
            this.btntotalcount.UseVisualStyleBackColor = true;
            this.btntotalcount.Click += new System.EventHandler(this.btntotalcount_Click);
            // 
            // btnRead
            // 
            this.btnRead.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRead.Location = new System.Drawing.Point(443, 205);
            this.btnRead.Name = "btnRead";
            this.btnRead.Size = new System.Drawing.Size(96, 42);
            this.btnRead.TabIndex = 48;
            this.btnRead.Text = "Read:";
            this.btnRead.UseVisualStyleBackColor = true;
            this.btnRead.Click += new System.EventHandler(this.btnRead_Click);
            // 
            // btnclear
            // 
            this.btnclear.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnclear.Location = new System.Drawing.Point(341, 205);
            this.btnclear.Name = "btnclear";
            this.btnclear.Size = new System.Drawing.Size(96, 42);
            this.btnclear.TabIndex = 49;
            this.btnclear.Text = "Clear:";
            this.btnclear.UseVisualStyleBackColor = true;
            this.btnclear.Click += new System.EventHandler(this.btnclear_Click);
            // 
            // btndelete
            // 
            this.btndelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btndelete.Location = new System.Drawing.Point(239, 205);
            this.btndelete.Name = "btndelete";
            this.btndelete.Size = new System.Drawing.Size(96, 42);
            this.btndelete.TabIndex = 50;
            this.btndelete.Text = "Delete:";
            this.btndelete.UseVisualStyleBackColor = true;
            this.btndelete.Click += new System.EventHandler(this.btndelete_Click);
            // 
            // btnupdate
            // 
            this.btnupdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnupdate.Location = new System.Drawing.Point(137, 205);
            this.btnupdate.Name = "btnupdate";
            this.btnupdate.Size = new System.Drawing.Size(96, 42);
            this.btnupdate.TabIndex = 51;
            this.btnupdate.Text = "Update:";
            this.btnupdate.UseVisualStyleBackColor = true;
            this.btnupdate.Click += new System.EventHandler(this.btnupdate_Click);
            // 
            // btnsave
            // 
            this.btnsave.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsave.Location = new System.Drawing.Point(35, 205);
            this.btnsave.Name = "btnsave";
            this.btnsave.Size = new System.Drawing.Size(96, 42);
            this.btnsave.TabIndex = 52;
            this.btnsave.Text = "Save:";
            this.btnsave.UseVisualStyleBackColor = true;
            this.btnsave.Click += new System.EventHandler(this.btnsave_Click);
            // 
            // txtdatecreated
            // 
            this.txtdatecreated.Location = new System.Drawing.Point(172, 135);
            this.txtdatecreated.Name = "txtdatecreated";
            this.txtdatecreated.Size = new System.Drawing.Size(205, 26);
            this.txtdatecreated.TabIndex = 43;
            // 
            // txtdeposit
            // 
            this.txtdeposit.Location = new System.Drawing.Point(172, 91);
            this.txtdeposit.Name = "txtdeposit";
            this.txtdeposit.Size = new System.Drawing.Size(205, 26);
            this.txtdeposit.TabIndex = 44;
            // 
            // txtacountid
            // 
            this.txtacountid.Location = new System.Drawing.Point(172, 43);
            this.txtacountid.Name = "txtacountid";
            this.txtacountid.Size = new System.Drawing.Size(205, 26);
            this.txtacountid.TabIndex = 45;
            // 
            // txtacountname
            // 
            this.txtacountname.Location = new System.Drawing.Point(172, 3);
            this.txtacountname.Name = "txtacountname";
            this.txtacountname.Size = new System.Drawing.Size(205, 26);
            this.txtacountname.TabIndex = 46;
            // 
            // lbldatacreated
            // 
            this.lbldatacreated.AutoSize = true;
            this.lbldatacreated.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbldatacreated.Location = new System.Drawing.Point(20, 135);
            this.lbldatacreated.Name = "lbldatacreated";
            this.lbldatacreated.Size = new System.Drawing.Size(135, 22);
            this.lbldatacreated.TabIndex = 42;
            this.lbldatacreated.Text = "Date Created:";
            // 
            // lbldeposit
            // 
            this.lbldeposit.AutoSize = true;
            this.lbldeposit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbldeposit.Location = new System.Drawing.Point(61, 91);
            this.lbldeposit.Name = "lbldeposit";
            this.lbldeposit.Size = new System.Drawing.Size(84, 22);
            this.lbldeposit.TabIndex = 41;
            this.lbldeposit.Text = "Deposit:";
            // 
            // lblacountid
            // 
            this.lblacountid.AutoSize = true;
            this.lblacountid.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblacountid.Location = new System.Drawing.Point(47, 47);
            this.lblacountid.Name = "lblacountid";
            this.lblacountid.Size = new System.Drawing.Size(100, 22);
            this.lblacountid.TabIndex = 40;
            this.lblacountid.Text = "Acount Id:";
            // 
            // lblacountname
            // 
            this.lblacountname.AutoSize = true;
            this.lblacountname.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblacountname.Location = new System.Drawing.Point(19, 7);
            this.lblacountname.Name = "lblacountname";
            this.lblacountname.Size = new System.Drawing.Size(135, 22);
            this.lblacountname.TabIndex = 39;
            this.lblacountname.Text = "Acount Name:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(854, 518);
            this.Controls.Add(this.lbldisplay);
            this.Controls.Add(this.lbltotal);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btntotalcount);
            this.Controls.Add(this.btnRead);
            this.Controls.Add(this.btnclear);
            this.Controls.Add(this.btndelete);
            this.Controls.Add(this.btnupdate);
            this.Controls.Add(this.btnsave);
            this.Controls.Add(this.txtdatecreated);
            this.Controls.Add(this.txtdeposit);
            this.Controls.Add(this.txtacountid);
            this.Controls.Add(this.txtacountname);
            this.Controls.Add(this.lbldatacreated);
            this.Controls.Add(this.lbldeposit);
            this.Controls.Add(this.lblacountid);
            this.Controls.Add(this.lblacountname);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbldisplay;
        private System.Windows.Forms.Label lbltotal;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btntotalcount;
        private System.Windows.Forms.Button btnRead;
        private System.Windows.Forms.Button btnclear;
        private System.Windows.Forms.Button btndelete;
        private System.Windows.Forms.Button btnupdate;
        private System.Windows.Forms.Button btnsave;
        private System.Windows.Forms.TextBox txtdatecreated;
        private System.Windows.Forms.TextBox txtdeposit;
        private System.Windows.Forms.TextBox txtacountid;
        private System.Windows.Forms.TextBox txtacountname;
        private System.Windows.Forms.Label lbldatacreated;
        private System.Windows.Forms.Label lbldeposit;
        private System.Windows.Forms.Label lblacountid;
        private System.Windows.Forms.Label lblacountname;
    }
}

