namespace Memory_Card_Game
{
    partial class Main_Menu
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.Field_Four_on_Four_Button = new System.Windows.Forms.Button();
            this.Field_Ten_on_Ten_Button = new System.Windows.Forms.Button();
            this.Field_Six_on_Six_Button = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(236, 39);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(148, 42);
            this.label1.TabIndex = 0;
            this.label1.Text = "Память";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(191, 110);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(228, 42);
            this.label2.TabIndex = 1;
            this.label2.Text = "Начать игру";
            // 
            // Field_Four_on_Four_Button
            // 
            this.Field_Four_on_Four_Button.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Field_Four_on_Four_Button.Location = new System.Drawing.Point(12, 199);
            this.Field_Four_on_Four_Button.Name = "Field_Four_on_Four_Button";
            this.Field_Four_on_Four_Button.Size = new System.Drawing.Size(190, 50);
            this.Field_Four_on_Four_Button.TabIndex = 2;
            this.Field_Four_on_Four_Button.Text = "поле 4x4";
            this.Field_Four_on_Four_Button.UseVisualStyleBackColor = true;
            this.Field_Four_on_Four_Button.Click += new System.EventHandler(this.Field_Four_on_Four_Button_Click);
            // 
            // Field_Ten_on_Ten_Button
            // 
            this.Field_Ten_on_Ten_Button.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Field_Ten_on_Ten_Button.Location = new System.Drawing.Point(404, 199);
            this.Field_Ten_on_Ten_Button.Name = "Field_Ten_on_Ten_Button";
            this.Field_Ten_on_Ten_Button.Size = new System.Drawing.Size(190, 50);
            this.Field_Ten_on_Ten_Button.TabIndex = 3;
            this.Field_Ten_on_Ten_Button.Text = "поле 10x10";
            this.Field_Ten_on_Ten_Button.UseVisualStyleBackColor = true;
            this.Field_Ten_on_Ten_Button.Click += new System.EventHandler(this.Field_Ten_on_Ten_Button_Click);
            // 
            // Field_Six_on_Six_Button
            // 
            this.Field_Six_on_Six_Button.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Field_Six_on_Six_Button.Location = new System.Drawing.Point(208, 199);
            this.Field_Six_on_Six_Button.Name = "Field_Six_on_Six_Button";
            this.Field_Six_on_Six_Button.Size = new System.Drawing.Size(190, 50);
            this.Field_Six_on_Six_Button.TabIndex = 4;
            this.Field_Six_on_Six_Button.Text = "поле 6x6";
            this.Field_Six_on_Six_Button.UseVisualStyleBackColor = true;
            this.Field_Six_on_Six_Button.Click += new System.EventHandler(this.Field_Six_on_Six_Button_Click);
            // 
            // Main_Menu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(606, 277);
            this.Controls.Add(this.Field_Six_on_Six_Button);
            this.Controls.Add(this.Field_Ten_on_Ten_Button);
            this.Controls.Add(this.Field_Four_on_Four_Button);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "Main_Menu";
            this.Text = "Главное меню";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button Field_Four_on_Four_Button;
        private System.Windows.Forms.Button Field_Ten_on_Ten_Button;
        private System.Windows.Forms.Button Field_Six_on_Six_Button;
    }
}