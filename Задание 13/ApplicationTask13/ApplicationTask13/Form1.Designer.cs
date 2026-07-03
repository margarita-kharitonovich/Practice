namespace ApplicationTask13
{
    partial class Form1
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
            this.IsComplete = new System.Windows.Forms.Button();
            this.End = new System.Windows.Forms.Button();
            this.Callback = new System.Windows.Forms.Button();
            this.lblResult = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // IsComplete
            // 
            this.IsComplete.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.IsComplete.Location = new System.Drawing.Point(133, 99);
            this.IsComplete.Name = "IsComplete";
            this.IsComplete.Size = new System.Drawing.Size(146, 38);
            this.IsComplete.TabIndex = 0;
            this.IsComplete.Text = "IsComplete";
            this.IsComplete.UseVisualStyleBackColor = true;
            this.IsComplete.Click += new System.EventHandler(this.IsComplete_Click);
            // 
            // End
            // 
            this.End.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.End.Location = new System.Drawing.Point(133, 155);
            this.End.Name = "End";
            this.End.Size = new System.Drawing.Size(146, 38);
            this.End.TabIndex = 1;
            this.End.Text = "End";
            this.End.UseVisualStyleBackColor = true;
            this.End.Click += new System.EventHandler(this.End_Click);
            // 
            // Callback
            // 
            this.Callback.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.Callback.Location = new System.Drawing.Point(133, 218);
            this.Callback.Name = "Callback";
            this.Callback.Size = new System.Drawing.Size(146, 38);
            this.Callback.TabIndex = 2;
            this.Callback.Text = "Callback";
            this.Callback.UseVisualStyleBackColor = true;
            this.Callback.Click += new System.EventHandler(this.Callback_Click);
            // 
            // lblResult
            // 
            this.lblResult.AutoSize = true;
            this.lblResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblResult.Location = new System.Drawing.Point(377, 200);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(111, 25);
            this.lblResult.TabIndex = 3;
            this.lblResult.Text = "Результат";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.Callback);
            this.Controls.Add(this.End);
            this.Controls.Add(this.IsComplete);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button IsComplete;
        private System.Windows.Forms.Button End;
        private System.Windows.Forms.Button Callback;
        private System.Windows.Forms.Label lblResult;
    }
}

