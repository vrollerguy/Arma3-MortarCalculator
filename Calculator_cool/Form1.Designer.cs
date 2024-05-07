namespace Calculator_cool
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
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.Calculate = new System.Windows.Forms.Button();
            this.mortartext = new System.Windows.Forms.TextBox();
            this.goaltext = new System.Windows.Forms.TextBox();
            this.mortarheight = new System.Windows.Forms.TextBox();
            this.goalheight = new System.Windows.Forms.TextBox();
            this.orientir = new System.Windows.Forms.TextBox();
            this.temp = new System.Windows.Forms.TextBox();
            this.phas = new System.Windows.Forms.TextBox();
            this.windangle = new System.Windows.Forms.TextBox();
            this.windspeed = new System.Windows.Forms.TextBox();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(129, 345);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(80, 20);
            this.textBox1.TabIndex = 0;
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(213, 372);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(80, 20);
            this.textBox2.TabIndex = 1;
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(129, 401);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(80, 20);
            this.textBox3.TabIndex = 4;
            // 
            // textBox4
            // 
            this.textBox4.Location = new System.Drawing.Point(51, 372);
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(72, 20);
            this.textBox4.TabIndex = 3;
            // 
            // Calculate
            // 
            this.Calculate.Location = new System.Drawing.Point(313, 415);
            this.Calculate.Name = "Calculate";
            this.Calculate.Size = new System.Drawing.Size(75, 23);
            this.Calculate.TabIndex = 5;
            this.Calculate.Text = "Calculate";
            this.Calculate.UseVisualStyleBackColor = true;
            this.Calculate.Click += new System.EventHandler(this.Calculate_Click);
            // 
            // mortartext
            // 
            this.mortartext.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.mortartext.Location = new System.Drawing.Point(6, 99);
            this.mortartext.Name = "mortartext";
            this.mortartext.Size = new System.Drawing.Size(100, 13);
            this.mortartext.TabIndex = 6;
            this.mortartext.Text = "0630-0505";
            this.mortartext.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.mortartext.TextChanged += new System.EventHandler(this.mortartext_TextChanged);
            // 
            // goaltext
            // 
            this.goaltext.Location = new System.Drawing.Point(273, 99);
            this.goaltext.Name = "goaltext";
            this.goaltext.Size = new System.Drawing.Size(100, 20);
            this.goaltext.TabIndex = 7;
            this.goaltext.Text = "0400-0692";
            this.goaltext.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.goaltext.TextChanged += new System.EventHandler(this.goaltext_TextChanged);
            // 
            // mortarheight
            // 
            this.mortarheight.Location = new System.Drawing.Point(16, 125);
            this.mortarheight.Name = "mortarheight";
            this.mortarheight.Size = new System.Drawing.Size(80, 20);
            this.mortarheight.TabIndex = 8;
            this.mortarheight.Text = "2324";
            this.mortarheight.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // goalheight
            // 
            this.goalheight.Location = new System.Drawing.Point(283, 125);
            this.goalheight.Name = "goalheight";
            this.goalheight.Size = new System.Drawing.Size(80, 20);
            this.goalheight.TabIndex = 9;
            this.goalheight.Text = "2539";
            this.goalheight.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.goalheight.TextChanged += new System.EventHandler(this.goalheight_TextChanged);
            // 
            // orientir
            // 
            this.orientir.Location = new System.Drawing.Point(152, 169);
            this.orientir.Name = "orientir";
            this.orientir.Size = new System.Drawing.Size(80, 20);
            this.orientir.TabIndex = 10;
            this.orientir.Text = "170";
            this.orientir.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // temp
            // 
            this.temp.Location = new System.Drawing.Point(12, 228);
            this.temp.Name = "temp";
            this.temp.Size = new System.Drawing.Size(80, 20);
            this.temp.TabIndex = 11;
            this.temp.Text = "22";
            this.temp.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // phas
            // 
            this.phas.Location = new System.Drawing.Point(12, 287);
            this.phas.Name = "phas";
            this.phas.Size = new System.Drawing.Size(80, 20);
            this.phas.TabIndex = 12;
            this.phas.Text = "1010";
            this.phas.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // windangle
            // 
            this.windangle.Location = new System.Drawing.Point(226, 242);
            this.windangle.Name = "windangle";
            this.windangle.Size = new System.Drawing.Size(80, 20);
            this.windangle.TabIndex = 13;
            this.windangle.Text = "1";
            this.windangle.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // windspeed
            // 
            this.windspeed.Location = new System.Drawing.Point(326, 242);
            this.windspeed.Name = "windspeed";
            this.windspeed.Size = new System.Drawing.Size(80, 20);
            this.windspeed.TabIndex = 14;
            this.windspeed.Text = "1";
            this.windspeed.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(679, 193);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(135, 21);
            this.comboBox1.TabIndex = 15;
            this.comboBox1.Text = "ОФ, Дальнобойный";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1464, 808);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.windspeed);
            this.Controls.Add(this.windangle);
            this.Controls.Add(this.phas);
            this.Controls.Add(this.temp);
            this.Controls.Add(this.orientir);
            this.Controls.Add(this.goalheight);
            this.Controls.Add(this.mortarheight);
            this.Controls.Add(this.goaltext);
            this.Controls.Add(this.mortartext);
            this.Controls.Add(this.Calculate);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.textBox4);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.textBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.Button Calculate;
        private System.Windows.Forms.TextBox mortartext;
        private System.Windows.Forms.TextBox goaltext;
        private System.Windows.Forms.TextBox mortarheight;
        private System.Windows.Forms.TextBox goalheight;
        private System.Windows.Forms.TextBox orientir;
        private System.Windows.Forms.TextBox temp;
        private System.Windows.Forms.TextBox phas;
        private System.Windows.Forms.TextBox windangle;
        private System.Windows.Forms.TextBox windspeed;
        private System.Windows.Forms.ComboBox comboBox1;
    }
}

