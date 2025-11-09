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
            LblTit.Font = new Font("Imprint MT Shadow", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LblTit.Location = new Point(185, 33);
            LblTit.Name = "LblTit";
            LblTit.Size = new Size(318, 27);
            LblTit.TabIndex = 0;
            LblTit.Text = "ChatGPT – Cliente WinForms";
            // 
            // TxtBox_Hist
            // 
            TxtBox_Hist.Location = new Point(31, 97);
            TxtBox_Hist.Multiline = true;
            TxtBox_Hist.Name = "TxtBox_Hist";
            TxtBox_Hist.ReadOnly = true;
            TxtBox_Hist.ScrollBars = ScrollBars.Vertical;
            TxtBox_Hist.Size = new Size(616, 145);
            TxtBox_Hist.TabIndex = 1;
            // 
            // LblEsta
            // 
            LblEsta.AutoSize = true;
            LblEsta.Location = new Point(31, 245);
            LblEsta.Name = "LblEsta";
            LblEsta.Size = new Size(54, 20);
            LblEsta.TabIndex = 2;
            LblEsta.Text = "Estado";
            // 
            // Txtprompt
            // 
            Txtprompt.Location = new Point(31, 306);
            Txtprompt.Multiline = true;
            Txtprompt.Name = "Txtprompt";
            Txtprompt.Size = new Size(616, 46);
            Txtprompt.TabIndex = 3;
            // 
            // BtnEnv
            // 
            BtnEnv.Location = new Point(553, 409);
            BtnEnv.Name = "BtnEnv";
            BtnEnv.Size = new Size(94, 29);
            BtnEnv.TabIndex = 4;
            BtnEnv.Text = "Enviar";
            BtnEnv.UseVisualStyleBackColor = true;
            BtnEnv.Click += BtnEnv_Click;
            // 
            // BtnLimp
            // 
            BtnLimp.Location = new Point(453, 409);
            BtnLimp.Name = "BtnLimp";
            BtnLimp.Size = new Size(94, 29);
            BtnLimp.TabIndex = 5;
            BtnLimp.Text = "Limpiar";
            BtnLimp.UseVisualStyleBackColor = true;
            BtnLimp.Click += BtnLimp_Click;
            // 
            // BtnCop
            // 
            BtnCop.Location = new Point(353, 409);
            BtnCop.Name = "BtnCop";
            BtnCop.Size = new Size(94, 29);
            BtnCop.TabIndex = 6;
            BtnCop.Text = "Copiar";
            BtnCop.UseVisualStyleBackColor = true;
            BtnCop.Click += BtnCop_Click;
            // 
            // Chatbot
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(679, 450);
            Controls.Add(BtnCop);
            Controls.Add(BtnLimp);
            Controls.Add(BtnEnv);
            Controls.Add(Txtprompt);
            Controls.Add(LblEsta);
            Controls.Add(TxtBox_Hist);
            Controls.Add(LblTit);
            Name = "Chatbot";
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
