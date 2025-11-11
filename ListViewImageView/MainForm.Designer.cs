namespace ListViewImageView
{
    partial class MainForm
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
            myLv = new ListView();
            button1 = new Button();
            SuspendLayout();
            // 
            // myLv
            // 
            myLv.Location = new Point(12, 93);
            myLv.Name = "myLv";
            myLv.Size = new Size(609, 345);
            myLv.TabIndex = 0;
            myLv.UseCompatibleStateImageBehavior = false;
            // 
            // button1
            // 
            button1.Location = new Point(103, 43);
            button1.Name = "button1";
            button1.Size = new Size(112, 34);
            button1.TabIndex = 1;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(myLv);
            Name = "MainForm";
            Text = "Файловий провідник";
            ResumeLayout(false);
        }

        #endregion

        private ListView myLv;
        private Button button1;
    }
}
