namespace mnogpotockandasync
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
            this.uplimit = new System.Windows.Forms.TextBox();
            this.duwnlimit = new System.Windows.Forms.TextBox();
            this.startButton = new System.Windows.Forms.Button();
            this.resultbox = new System.Windows.Forms.TextBox();
            this.startfib = new System.Windows.Forms.Button();
            this.startbuttonstop = new System.Windows.Forms.Button();
            this.startfibstop = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.resetpr = new System.Windows.Forms.Button();
            this.resetfib = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // uplimit
            // 
            this.uplimit.Location = new System.Drawing.Point(13, 13);
            this.uplimit.Name = "uplimit";
            this.uplimit.Size = new System.Drawing.Size(100, 20);
            this.uplimit.TabIndex = 0;
            // 
            // duwnlimit
            // 
            this.duwnlimit.Location = new System.Drawing.Point(13, 40);
            this.duwnlimit.Name = "duwnlimit";
            this.duwnlimit.Size = new System.Drawing.Size(100, 20);
            this.duwnlimit.TabIndex = 1;
            // 
            // startButton
            // 
            this.startButton.Location = new System.Drawing.Point(120, 9);
            this.startButton.Name = "startButton";
            this.startButton.Size = new System.Drawing.Size(75, 23);
            this.startButton.TabIndex = 2;
            this.startButton.Text = "start";
            this.startButton.UseVisualStyleBackColor = true;
            this.startButton.Click += new System.EventHandler(this.startButton_Click);
            // 
            // resultbox
            // 
            this.resultbox.Location = new System.Drawing.Point(13, 67);
            this.resultbox.Name = "resultbox";
            this.resultbox.Size = new System.Drawing.Size(100, 20);
            this.resultbox.TabIndex = 3;
            // 
            // startfib
            // 
            this.startfib.Location = new System.Drawing.Point(120, 36);
            this.startfib.Name = "startfib";
            this.startfib.Size = new System.Drawing.Size(75, 23);
            this.startfib.TabIndex = 4;
            this.startfib.Text = "фибоначи";
            this.startfib.UseVisualStyleBackColor = true;
            this.startfib.Click += new System.EventHandler(this.startfib_Click);
            // 
            // startbuttonstop
            // 
            this.startbuttonstop.Location = new System.Drawing.Point(215, 9);
            this.startbuttonstop.Name = "startbuttonstop";
            this.startbuttonstop.Size = new System.Drawing.Size(75, 23);
            this.startbuttonstop.TabIndex = 5;
            this.startbuttonstop.Text = "стоп поток 1";
            this.startbuttonstop.UseVisualStyleBackColor = true;
            this.startbuttonstop.Click += new System.EventHandler(this.startbuttonstop_Click);
            // 
            // startfibstop
            // 
            this.startfibstop.Location = new System.Drawing.Point(215, 36);
            this.startfibstop.Name = "startfibstop";
            this.startfibstop.Size = new System.Drawing.Size(75, 23);
            this.startfibstop.TabIndex = 6;
            this.startfibstop.Text = "стоп число фиб";
            this.startfibstop.UseVisualStyleBackColor = true;
            this.startfibstop.Click += new System.EventHandler(this.startfibstop_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(297, 9);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 7;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(297, 36);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 8;
            this.button2.Text = "button2";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // resetpr
            // 
            this.resetpr.Location = new System.Drawing.Point(379, 9);
            this.resetpr.Name = "resetpr";
            this.resetpr.Size = new System.Drawing.Size(75, 23);
            this.resetpr.TabIndex = 9;
            this.resetpr.Text = "ресет";
            this.resetpr.UseVisualStyleBackColor = true;
            this.resetpr.Click += new System.EventHandler(this.resetpr_Click);
            // 
            // resetfib
            // 
            this.resetfib.Location = new System.Drawing.Point(379, 36);
            this.resetfib.Name = "resetfib";
            this.resetfib.Size = new System.Drawing.Size(75, 23);
            this.resetfib.TabIndex = 10;
            this.resetfib.Text = "ресет";
            this.resetfib.UseVisualStyleBackColor = true;
            this.resetfib.Click += new System.EventHandler(this.resetfib_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.resetfib);
            this.Controls.Add(this.resetpr);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.startfibstop);
            this.Controls.Add(this.startbuttonstop);
            this.Controls.Add(this.startfib);
            this.Controls.Add(this.resultbox);
            this.Controls.Add(this.startButton);
            this.Controls.Add(this.duwnlimit);
            this.Controls.Add(this.uplimit);
            this.Name = "Form1";
            this.Text = "не";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox uplimit;
        private System.Windows.Forms.TextBox duwnlimit;
        private System.Windows.Forms.Button startButton;
        private System.Windows.Forms.TextBox resultbox;
        private System.Windows.Forms.Button startfib;
        private System.Windows.Forms.Button startbuttonstop;
        private System.Windows.Forms.Button startfibstop;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button resetpr;
        private System.Windows.Forms.Button resetfib;
    }
}

