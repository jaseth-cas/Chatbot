namespace ChatIA
{
    partial class Chatbot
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
            LblTit = new Label();
            TxtBox_Hist = new TextBox();
            LblEsta = new Label();
            Txtprompt = new TextBox();
            BtnEnv = new Button();
            BtnLimp = new Button();
            BtnCop = new Button();
            SuspendLayout();
            // 
            // LblTit
            // 
            LblTit.AutoSize = true;
            LblTit.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LblTit.ForeColor = Color.DarkSlateGray;
            LblTit.Location = new Point(139, 22);
            LblTit.Name = "LblTit";
            LblTit.Size = new Size(254, 25);
            LblTit.TabIndex = 0;
            LblTit.Text = "ChatGPT – Cliente WinForms";
            // 
            // TxtBox_Hist
            // 
            TxtBox_Hist.BackColor = SystemColors.ButtonHighlight;
            TxtBox_Hist.Font = new Font("Constantia", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TxtBox_Hist.Location = new Point(23, 63);
            TxtBox_Hist.Margin = new Padding(3, 2, 3, 2);
            TxtBox_Hist.Multiline = true;
            TxtBox_Hist.Name = "TxtBox_Hist";
            TxtBox_Hist.ReadOnly = true;
            TxtBox_Hist.ScrollBars = ScrollBars.Vertical;
            TxtBox_Hist.Size = new Size(463, 96);
            TxtBox_Hist.TabIndex = 1;
            TxtBox_Hist.TextChanged += TxtBox_Hist_TextChanged;
            // 
            // LblEsta
            // 
            LblEsta.AutoSize = true;
            LblEsta.Font = new Font("MS Reference Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LblEsta.Location = new Point(23, 159);
            LblEsta.Name = "LblEsta";
            LblEsta.Size = new Size(52, 16);
            LblEsta.TabIndex = 2;
            LblEsta.Text = "Estado";
            // 
            // Txtprompt
            // 
            Txtprompt.BorderStyle = BorderStyle.FixedSingle;
            Txtprompt.Location = new Point(23, 199);
            Txtprompt.Margin = new Padding(3, 2, 3, 2);
            Txtprompt.Multiline = true;
            Txtprompt.Name = "Txtprompt";
            Txtprompt.Size = new Size(463, 49);
            Txtprompt.TabIndex = 3;
            // 
            // BtnEnv
            // 
            BtnEnv.Location = new Point(415, 266);
            BtnEnv.Margin = new Padding(3, 2, 3, 2);
            BtnEnv.Name = "BtnEnv";
            BtnEnv.Size = new Size(70, 19);
            BtnEnv.TabIndex = 4;
            BtnEnv.Text = "Enviar";
            BtnEnv.UseVisualStyleBackColor = true;
            BtnEnv.Click += BtnEnv_Click;
            // 
            // BtnLimp
            // 
            BtnLimp.Location = new Point(339, 266);
            BtnLimp.Margin = new Padding(3, 2, 3, 2);
            BtnLimp.Name = "BtnLimp";
            BtnLimp.Size = new Size(70, 19);
            BtnLimp.TabIndex = 5;
            BtnLimp.Text = "Limpiar";
            BtnLimp.UseVisualStyleBackColor = true;
            BtnLimp.Click += BtnLimp_Click;
            // 
            // BtnCop
            // 
            BtnCop.Location = new Point(265, 266);
            BtnCop.Margin = new Padding(3, 2, 3, 2);
            BtnCop.Name = "BtnCop";
            BtnCop.Size = new Size(70, 19);
            BtnCop.TabIndex = 6;
            BtnCop.Text = "Copiar";
            BtnCop.UseVisualStyleBackColor = true;
            BtnCop.Click += BtnCop_Click;
            // 
            // Chatbot
            // 
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.InactiveCaption;
            ClientSize = new Size(509, 293);
            Controls.Add(BtnCop);
            Controls.Add(BtnLimp);
            Controls.Add(BtnEnv);
            Controls.Add(Txtprompt);
            Controls.Add(LblEsta);
            Controls.Add(TxtBox_Hist);
            Controls.Add(LblTit);
            Font = new Font("Microsoft Sans Serif", 8.25F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 2, 3, 2);
            Name = "Chatbot";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label LblTit;
        private TextBox TxtBox_Hist;
        private Label LblEsta;
        private TextBox Txtprompt;
        private Button BtnEnv;
        private Button BtnLimp;
        private Button BtnCop;
    }
}
