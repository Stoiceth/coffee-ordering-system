namespace Coffee
{
    partial class Home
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Home));
            this.Menu1 = new System.Windows.Forms.Button();
            this.About1 = new System.Windows.Forms.Button();
            this.Home1 = new System.Windows.Forms.Button();
            this.Featured1 = new System.Windows.Forms.Button();
            this.Contact2 = new System.Windows.Forms.Button();
            this.btnViewOrders = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            this.SuspendLayout();
            // 
            // Menu1
            // 
            this.Menu1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            resources.ApplyResources(this.Menu1, "Menu1");
            this.Menu1.Name = "Menu1";
            this.Menu1.UseVisualStyleBackColor = false;
            this.Menu1.Click += new System.EventHandler(this.Menu_Click);
            // 
            // About1
            // 
            this.About1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            resources.ApplyResources(this.About1, "About1");
            this.About1.Name = "About1";
            this.About1.UseVisualStyleBackColor = false;
            this.About1.Click += new System.EventHandler(this.About1_Click);
            // 
            // Home1
            // 
            this.Home1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            resources.ApplyResources(this.Home1, "Home1");
            this.Home1.Name = "Home1";
            this.Home1.UseVisualStyleBackColor = false;
            this.Home1.Click += new System.EventHandler(this.Home1_Click);
            // 
            // Featured1
            // 
            this.Featured1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            resources.ApplyResources(this.Featured1, "Featured1");
            this.Featured1.Name = "Featured1";
            this.Featured1.UseVisualStyleBackColor = false;
            this.Featured1.Click += new System.EventHandler(this.Featured1_Click);
            // 
            // Contact2
            // 
            this.Contact2.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            resources.ApplyResources(this.Contact2, "Contact2");
            this.Contact2.Name = "Contact2";
            this.Contact2.UseVisualStyleBackColor = false;
            this.Contact2.Click += new System.EventHandler(this.Contact1_Click);
            // 
            // btnViewOrders
            // 
            this.btnViewOrders.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            resources.ApplyResources(this.btnViewOrders, "btnViewOrders");
            this.btnViewOrders.Name = "btnViewOrders";
            this.btnViewOrders.UseVisualStyleBackColor = false;
            this.btnViewOrders.Click += new System.EventHandler(this.OrderNow1_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Pink;
            resources.ApplyResources(this.pictureBox1, "pictureBox1");
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.BackColor = System.Drawing.Color.Pink;
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Name = "label2";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.BackColor = System.Drawing.Color.Pink;
            this.label3.Name = "label3";
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.Pink;
            resources.ApplyResources(this.pictureBox2, "pictureBox2");
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            this.pictureBox3.BackColor = System.Drawing.Color.PaleVioletRed;
            resources.ApplyResources(this.pictureBox3, "pictureBox3");
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.TabStop = false;
            // 
            // Home
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoValidate = System.Windows.Forms.AutoValidate.EnablePreventFocusChange;
            resources.ApplyResources(this, "$this");
            this.Controls.Add(this.pictureBox3);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnViewOrders);
            this.Controls.Add(this.Home1);
            this.Controls.Add(this.Contact2);
            this.Controls.Add(this.Featured1);
            this.Controls.Add(this.About1);
            this.Controls.Add(this.Menu1);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox1);
            this.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Name = "Home";
            this.Tag = "";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button Menu1;
        private System.Windows.Forms.Button About1;
        private System.Windows.Forms.Button Home1;
        private System.Windows.Forms.Button Featured1;
        private System.Windows.Forms.Button Contact2;
        private System.Windows.Forms.Button btnViewOrders;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox3;
    }
}

