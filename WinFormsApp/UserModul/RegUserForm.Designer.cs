namespace WinFormsApp.UserModul
{
    partial class RegUserForm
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
            RegNameLabel = new Label();
            RegPasswordLabel = new Label();
            RegNameTextBox = new TextBox();
            RegPasswordTextBox = new TextBox();
            RegUserButton = new Button();
            SuspendLayout();
            // 
            // RegNameLabel
            // 
            RegNameLabel.AutoSize = true;
            RegNameLabel.Location = new Point(12, 9);
            RegNameLabel.Name = "RegNameLabel";
            RegNameLabel.Size = new Size(39, 20);
            RegNameLabel.TabIndex = 0;
            RegNameLabel.Text = "Имя";
            // 
            // RegPasswordLabel
            // 
            RegPasswordLabel.AutoSize = true;
            RegPasswordLabel.Location = new Point(12, 42);
            RegPasswordLabel.Name = "RegPasswordLabel";
            RegPasswordLabel.Size = new Size(62, 20);
            RegPasswordLabel.TabIndex = 1;
            RegPasswordLabel.Text = "Пароль";
            // 
            // RegNameTextBox
            // 
            RegNameTextBox.Location = new Point(94, 6);
            RegNameTextBox.Name = "RegNameTextBox";
            RegNameTextBox.Size = new Size(215, 27);
            RegNameTextBox.TabIndex = 2;
            // 
            // RegPasswordTextBox
            // 
            RegPasswordTextBox.Location = new Point(94, 39);
            RegPasswordTextBox.Name = "RegPasswordTextBox";
            RegPasswordTextBox.Size = new Size(215, 27);
            RegPasswordTextBox.TabIndex = 3;
            RegPasswordTextBox.UseSystemPasswordChar = true;
            // 
            // RegUserButton
            // 
            RegUserButton.Location = new Point(12, 72);
            RegUserButton.Name = "RegUserButton";
            RegUserButton.Size = new Size(145, 29);
            RegUserButton.TabIndex = 4;
            RegUserButton.Text = "Добавить";
            RegUserButton.UseVisualStyleBackColor = true;
            RegUserButton.Click += RegUserButton_Click;
            // 
            // RegUserForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(RegUserButton);
            Controls.Add(RegPasswordTextBox);
            Controls.Add(RegNameTextBox);
            Controls.Add(RegPasswordLabel);
            Controls.Add(RegNameLabel);
            Name = "RegUserForm";
            Text = "AddUserForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label RegNameLabel;
        private Label RegPasswordLabel;
        private TextBox RegNameTextBox;
        private TextBox RegPasswordTextBox;
        private Button RegUserButton;
    }
}