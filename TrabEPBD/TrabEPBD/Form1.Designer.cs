namespace TrabEPBD
{
    partial class Form1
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
            btnCredito = new Button();
            btnDebito = new Button();
            btnExtrato = new Button();
            txbDescricao = new TextBox();
            lblDescricao = new Label();
            txbValor = new TextBox();
            lblValor = new Label();
            txbData = new TextBox();
            lblData = new Label();
            lblSaldo = new Label();
            lblSaldo2 = new Label();
            groupBox1 = new GroupBox();
            label2 = new Label();
            label1 = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // btnCredito
            // 
            btnCredito.BackColor = SystemColors.ControlLightLight;
            btnCredito.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold);
            btnCredito.Location = new Point(123, 369);
            btnCredito.Name = "btnCredito";
            btnCredito.Size = new Size(82, 38);
            btnCredito.TabIndex = 0;
            btnCredito.Text = "Crédito";
            btnCredito.UseVisualStyleBackColor = false;
            btnCredito.Click += btnCredito_Click;
            // 
            // btnDebito
            // 
            btnDebito.BackColor = SystemColors.ControlLightLight;
            btnDebito.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold);
            btnDebito.Location = new Point(229, 369);
            btnDebito.Name = "btnDebito";
            btnDebito.Size = new Size(82, 38);
            btnDebito.TabIndex = 1;
            btnDebito.Text = "Débito";
            btnDebito.UseVisualStyleBackColor = false;
            btnDebito.Click += btnDebito_Click;
            // 
            // btnExtrato
            // 
            btnExtrato.BackColor = SystemColors.ControlLightLight;
            btnExtrato.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold);
            btnExtrato.Location = new Point(328, 442);
            btnExtrato.Name = "btnExtrato";
            btnExtrato.Size = new Size(75, 36);
            btnExtrato.TabIndex = 2;
            btnExtrato.Text = "Extrato";
            btnExtrato.UseVisualStyleBackColor = false;
            btnExtrato.Click += btnExtrato_Click;
            // 
            // txbDescricao
            // 
            txbDescricao.BackColor = Color.OldLace;
            txbDescricao.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold);
            txbDescricao.ForeColor = SystemColors.ActiveCaptionText;
            txbDescricao.Location = new Point(108, 135);
            txbDescricao.Multiline = true;
            txbDescricao.Name = "txbDescricao";
            txbDescricao.Size = new Size(211, 85);
            txbDescricao.TabIndex = 3;
            // 
            // lblDescricao
            // 
            lblDescricao.AutoSize = true;
            lblDescricao.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold);
            lblDescricao.ForeColor = SystemColors.ControlLightLight;
            lblDescricao.Location = new Point(108, 113);
            lblDescricao.Name = "lblDescricao";
            lblDescricao.Size = new Size(73, 17);
            lblDescricao.TabIndex = 4;
            lblDescricao.Text = "Descrição";
            // 
            // txbValor
            // 
            txbValor.BackColor = Color.OldLace;
            txbValor.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold);
            txbValor.ForeColor = SystemColors.ActiveCaptionText;
            txbValor.Location = new Point(123, 274);
            txbValor.Name = "txbValor";
            txbValor.Size = new Size(82, 25);
            txbValor.TabIndex = 5;
            // 
            // lblValor
            // 
            lblValor.AutoSize = true;
            lblValor.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold);
            lblValor.ForeColor = SystemColors.ControlLightLight;
            lblValor.Location = new Point(123, 254);
            lblValor.Name = "lblValor";
            lblValor.Size = new Size(42, 17);
            lblValor.TabIndex = 6;
            lblValor.Text = "Valor";
            // 
            // txbData
            // 
            txbData.BackColor = Color.OldLace;
            txbData.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold);
            txbData.ForeColor = SystemColors.ActiveCaptionText;
            txbData.Location = new Point(229, 274);
            txbData.Name = "txbData";
            txbData.Size = new Size(82, 25);
            txbData.TabIndex = 7;
            // 
            // lblData
            // 
            lblData.AutoSize = true;
            lblData.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold);
            lblData.ForeColor = SystemColors.ControlLightLight;
            lblData.Location = new Point(229, 254);
            lblData.Name = "lblData";
            lblData.Size = new Size(38, 17);
            lblData.TabIndex = 8;
            lblData.Text = "Data";
            // 
            // lblSaldo
            // 
            lblSaldo.AutoSize = true;
            lblSaldo.Font = new Font("Times New Roman", 20.25F, FontStyle.Bold);
            lblSaldo.ForeColor = SystemColors.ControlLightLight;
            lblSaldo.Location = new Point(116, 320);
            lblSaldo.Name = "lblSaldo";
            lblSaldo.Size = new Size(89, 31);
            lblSaldo.TabIndex = 9;
            lblSaldo.Text = "Saldo:";
            // 
            // lblSaldo2
            // 
            lblSaldo2.AutoSize = true;
            lblSaldo2.Font = new Font("Times New Roman", 20.25F, FontStyle.Bold);
            lblSaldo2.ForeColor = SystemColors.ControlLightLight;
            lblSaldo2.Location = new Point(256, 320);
            lblSaldo2.Name = "lblSaldo2";
            lblSaldo2.Size = new Size(63, 31);
            lblSaldo2.TabIndex = 10;
            lblSaldo2.Text = "0,00";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.DarkOliveGreen;
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(txbDescricao);
            groupBox1.Controls.Add(lblSaldo2);
            groupBox1.Controls.Add(btnCredito);
            groupBox1.Controls.Add(lblSaldo);
            groupBox1.Controls.Add(btnDebito);
            groupBox1.Controls.Add(lblData);
            groupBox1.Controls.Add(btnExtrato);
            groupBox1.Controls.Add(txbData);
            groupBox1.Controls.Add(lblDescricao);
            groupBox1.Controls.Add(lblValor);
            groupBox1.Controls.Add(txbValor);
            groupBox1.Location = new Point(292, 41);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(421, 495);
            groupBox1.TabIndex = 11;
            groupBox1.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 20.25F, FontStyle.Bold);
            label2.ForeColor = SystemColors.ControlLightLight;
            label2.Location = new Point(211, 320);
            label2.Name = "label2";
            label2.Size = new Size(48, 31);
            label2.TabIndex = 12;
            label2.Text = "R$";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Lucida Handwriting", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlLightLight;
            label1.Location = new Point(20, 40);
            label1.Name = "label1";
            label1.Size = new Size(383, 41);
            label1.TabIndex = 11;
            label1.Text = "Controle Financeiro";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.OliveDrab;
            ClientSize = new Size(1031, 607);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button btnCredito;
        private Button btnDebito;
        private Button btnExtrato;
        private TextBox txbDescricao;
        private Label lblDescricao;
        private TextBox txbValor;
        private Label lblValor;
        private TextBox txbData;
        private Label lblData;
        private Label lblSaldo;
        private Label lblSaldo2;
        private GroupBox groupBox1;
        private Label label1;
        private Label label2;
    }
}
