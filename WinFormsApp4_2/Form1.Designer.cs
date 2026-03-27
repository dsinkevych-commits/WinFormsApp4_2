namespace WinFormsApp4_2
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
            checkedListBox1 = new CheckedListBox();
            listBox1 = new ListBox();
            buttonSelect = new Button();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // checkedListBox1
            // 
            checkedListBox1.FormattingEnabled = true;
            checkedListBox1.Items.AddRange(new object[] { "Основи програмування (C#)", "Бази даних (SQL)", "Веб-технології (HTML/CSS/JS)", "Комп'ютерні мережі", "Кібербезпека", "Штучний інтелект", "Розробка ігор", "Тестування програмного забезпечення" });
            checkedListBox1.Location = new Point(15, 11);
            checkedListBox1.Name = "checkedListBox1";
            checkedListBox1.Size = new Size(264, 166);
            checkedListBox1.TabIndex = 0;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(12, 186);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(209, 139);
            listBox1.TabIndex = 1;
            // 
            // buttonSelect
            // 
            buttonSelect.Location = new Point(15, 363);
            buttonSelect.Name = "buttonSelect";
            buttonSelect.Size = new Size(170, 23);
            buttonSelect.TabIndex = 2;
            buttonSelect.Text = "Вибрати дисципліни";
            buttonSelect.UseVisualStyleBackColor = true;
            buttonSelect.Click += buttonSelect_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(285, 57);
            label1.Name = "label1";
            label1.Size = new Size(123, 15);
            label1.TabIndex = 3;
            label1.Text = "Доступні дисципліни";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(227, 217);
            label2.Name = "label2";
            label2.Size = new Size(118, 15);
            label2.TabIndex = 4;
            label2.Text = "Вибрані дисципліни";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(buttonSelect);
            Controls.Add(listBox1);
            Controls.Add(checkedListBox1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckedListBox checkedListBox1;
        private ListBox listBox1;
        private Button buttonSelect;
        private Label label1;
        private Label label2;
    }
}
