namespace PizzaApp
{
    partial class MainAppPizza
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainAppPizza));
            this.ButtonStart = new System.Windows.Forms.Button();
            this.BbuttonClose = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // ButtonStart
            // 
            this.ButtonStart.Font = new System.Drawing.Font("Snap ITC", 12F);
            this.ButtonStart.Location = new System.Drawing.Point(317, 161);
            this.ButtonStart.Name = "ButtonStart";
            this.ButtonStart.Size = new System.Drawing.Size(180, 75);
            this.ButtonStart.TabIndex = 0;
            this.ButtonStart.Text = "Start";
            this.ButtonStart.UseVisualStyleBackColor = true;
            this.ButtonStart.Click += new System.EventHandler(this.ButtonStart_Click);
            // 
            // BbuttonClose
            // 
            this.BbuttonClose.Font = new System.Drawing.Font("Snap ITC", 12F);
            this.BbuttonClose.Location = new System.Drawing.Point(317, 282);
            this.BbuttonClose.Name = "BbuttonClose";
            this.BbuttonClose.Size = new System.Drawing.Size(180, 75);
            this.BbuttonClose.TabIndex = 1;
            this.BbuttonClose.Text = "Close";
            this.BbuttonClose.UseVisualStyleBackColor = true;
            this.BbuttonClose.Click += new System.EventHandler(this.BbuttonClose_Click);
            // 
            // MainAppPizza
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(815, 518);
            this.Controls.Add(this.BbuttonClose);
            this.Controls.Add(this.ButtonStart);
            this.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "MainAppPizza";
            this.Text = "MainAppPizza";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button ButtonStart;
        private System.Windows.Forms.Button BbuttonClose;
    }
}