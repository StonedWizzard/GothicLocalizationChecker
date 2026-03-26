namespace GothicLocalizationChecker
{
    partial class MainForm
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.SelectSourceTextPathTxtBox = new System.Windows.Forms.TextBox();
            this.SelectSourceTextBtn = new System.Windows.Forms.Button();
            this.SelectLocalizationTextBtn = new System.Windows.Forms.Button();
            this.SelectLocalizationTextPathTxtBox = new System.Windows.Forms.TextBox();
            this.ResultBox = new System.Windows.Forms.TextBox();
            this.AnalyseBtn = new System.Windows.Forms.Button();
            this.FileSelectDialog = new System.Windows.Forms.OpenFileDialog();
            this.SuspendLayout();
            // 
            // SelectSourceTextPathTxtBox
            // 
            this.SelectSourceTextPathTxtBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.SelectSourceTextPathTxtBox.Location = new System.Drawing.Point(198, 16);
            this.SelectSourceTextPathTxtBox.Name = "SelectSourceTextPathTxtBox";
            this.SelectSourceTextPathTxtBox.ReadOnly = true;
            this.SelectSourceTextPathTxtBox.Size = new System.Drawing.Size(572, 22);
            this.SelectSourceTextPathTxtBox.TabIndex = 0;
            // 
            // SelectSourceTextBtn
            // 
            this.SelectSourceTextBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.SelectSourceTextBtn.Location = new System.Drawing.Point(12, 12);
            this.SelectSourceTextBtn.Name = "SelectSourceTextBtn";
            this.SelectSourceTextBtn.Size = new System.Drawing.Size(180, 30);
            this.SelectSourceTextBtn.TabIndex = 1;
            this.SelectSourceTextBtn.Text = "Select source text...";
            this.SelectSourceTextBtn.UseVisualStyleBackColor = true;
            this.SelectSourceTextBtn.Click += new System.EventHandler(this.SelectSourceTextBtn_Click);
            // 
            // SelectLocalizationTextBtn
            // 
            this.SelectLocalizationTextBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.SelectLocalizationTextBtn.Location = new System.Drawing.Point(12, 48);
            this.SelectLocalizationTextBtn.Name = "SelectLocalizationTextBtn";
            this.SelectLocalizationTextBtn.Size = new System.Drawing.Size(180, 30);
            this.SelectLocalizationTextBtn.TabIndex = 3;
            this.SelectLocalizationTextBtn.Text = "Select localization text...";
            this.SelectLocalizationTextBtn.UseVisualStyleBackColor = true;
            this.SelectLocalizationTextBtn.Click += new System.EventHandler(this.SelectLocalizationTextBtn_Click);
            // 
            // SelectLocalizationTextPathTxtBox
            // 
            this.SelectLocalizationTextPathTxtBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.SelectLocalizationTextPathTxtBox.Location = new System.Drawing.Point(198, 52);
            this.SelectLocalizationTextPathTxtBox.Name = "SelectLocalizationTextPathTxtBox";
            this.SelectLocalizationTextPathTxtBox.ReadOnly = true;
            this.SelectLocalizationTextPathTxtBox.Size = new System.Drawing.Size(572, 22);
            this.SelectLocalizationTextPathTxtBox.TabIndex = 2;
            // 
            // ResultBox
            // 
            this.ResultBox.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ResultBox.Location = new System.Drawing.Point(12, 132);
            this.ResultBox.Multiline = true;
            this.ResultBox.Name = "ResultBox";
            this.ResultBox.ReadOnly = true;
            this.ResultBox.Size = new System.Drawing.Size(758, 409);
            this.ResultBox.TabIndex = 4;
            // 
            // AnalyseBtn
            // 
            this.AnalyseBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.AnalyseBtn.Location = new System.Drawing.Point(12, 89);
            this.AnalyseBtn.Name = "AnalyseBtn";
            this.AnalyseBtn.Size = new System.Drawing.Size(413, 37);
            this.AnalyseBtn.TabIndex = 5;
            this.AnalyseBtn.Text = "Check localization";
            this.AnalyseBtn.UseVisualStyleBackColor = true;
            this.AnalyseBtn.Click += new System.EventHandler(this.AnalyseBtn_Click);
            // 
            // FileSelectDialog
            // 
            this.FileSelectDialog.FileName = "OpenFile";
            this.FileSelectDialog.Filter = "Daedalus script|*.d";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(782, 553);
            this.Controls.Add(this.AnalyseBtn);
            this.Controls.Add(this.ResultBox);
            this.Controls.Add(this.SelectLocalizationTextBtn);
            this.Controls.Add(this.SelectLocalizationTextPathTxtBox);
            this.Controls.Add(this.SelectSourceTextBtn);
            this.Controls.Add(this.SelectSourceTextPathTxtBox);
            this.MinimumSize = new System.Drawing.Size(800, 600);
            this.Name = "MainForm";
            this.Text = "GothicLocalizationChecker";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox SelectSourceTextPathTxtBox;
        private System.Windows.Forms.Button SelectSourceTextBtn;
        private System.Windows.Forms.Button SelectLocalizationTextBtn;
        private System.Windows.Forms.TextBox SelectLocalizationTextPathTxtBox;
        private System.Windows.Forms.TextBox ResultBox;
        private System.Windows.Forms.Button AnalyseBtn;
        private System.Windows.Forms.OpenFileDialog FileSelectDialog;
    }
}

