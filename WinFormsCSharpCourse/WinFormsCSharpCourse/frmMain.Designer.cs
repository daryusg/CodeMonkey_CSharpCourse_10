namespace WinFormsCSharpCourse
{
    partial class frmMain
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
            btnClickMe = new Button();
            lblText = new Label();
            btnResetLabel = new Button();
            SuspendLayout();
            // 
            // btnClickMe
            // 
            btnClickMe.Location = new Point(337, 197);
            btnClickMe.Name = "btnClickMe";
            btnClickMe.Size = new Size(75, 23);
            btnClickMe.TabIndex = 0;
            btnClickMe.Text = "&Click Me";
            btnClickMe.UseVisualStyleBackColor = true;
            btnClickMe.Click += btnClickMe_Click;
            // 
            // lblText
            // 
            lblText.AutoSize = true;
            lblText.BorderStyle = BorderStyle.Fixed3D;
            lblText.Cursor = Cursors.Hand;
            lblText.Font = new Font("Impact", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblText.Location = new Point(337, 172);
            lblText.Name = "lblText";
            lblText.Padding = new Padding(10, 0, 10, 0);
            lblText.Size = new Size(65, 22);
            lblText.TabIndex = 1;
            lblText.Text = "Label";
            // 
            // btnResetLabel
            // 
            btnResetLabel.Location = new Point(337, 376);
            btnResetLabel.Name = "btnResetLabel";
            btnResetLabel.Size = new Size(75, 23);
            btnResetLabel.TabIndex = 2;
            btnResetLabel.Text = "&Reset label";
            btnResetLabel.UseVisualStyleBackColor = true;
            btnResetLabel.Click += btnResetLabel_Click;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnResetLabel);
            Controls.Add(lblText);
            Controls.Add(btnClickMe);
            Name = "frmMain";
            Text = "Main";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnClickMe;
        private Label lblText;
        private Button btnResetLabel;
    }
}
