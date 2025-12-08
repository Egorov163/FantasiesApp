namespace WinFormsApp.UserModul
{
    partial class UsersForm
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
            UsersDataGridView = new DataGridView();
            AddUserButton = new Button();
            UpdateUserButton = new Button();
            RemoveUserButton = new Button();
            ((System.ComponentModel.ISupportInitialize)UsersDataGridView).BeginInit();
            SuspendLayout();
            // 
            // UsersDataGridView
            // 
            UsersDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            UsersDataGridView.Location = new Point(12, 12);
            UsersDataGridView.MultiSelect = false;
            UsersDataGridView.Name = "UsersDataGridView";
            UsersDataGridView.RowHeadersWidth = 51;
            UsersDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            UsersDataGridView.Size = new Size(776, 373);
            UsersDataGridView.TabIndex = 0;
            UsersDataGridView.CellContentClick += ReadUsersDataGridView_CellContentClick;
            // 
            // AddUserButton
            // 
            AddUserButton.Location = new Point(12, 391);
            AddUserButton.Name = "AddUserButton";
            AddUserButton.Size = new Size(158, 29);
            AddUserButton.TabIndex = 1;
            AddUserButton.Text = "Добавить";
            AddUserButton.UseVisualStyleBackColor = true;
            AddUserButton.Click += this.AddUserButton_Click;
            // 
            // UpdateUserButton
            // 
            UpdateUserButton.Location = new Point(176, 391);
            UpdateUserButton.Name = "UpdateUserButton";
            UpdateUserButton.Size = new Size(158, 29);
            UpdateUserButton.TabIndex = 2;
            UpdateUserButton.Text = "Изменить";
            UpdateUserButton.UseVisualStyleBackColor = true;
            UpdateUserButton.Click += UpdateUserButton_Click;
            // 
            // RemoveUserButton
            // 
            RemoveUserButton.Location = new Point(340, 391);
            RemoveUserButton.Name = "RemoveUserButton";
            RemoveUserButton.Size = new Size(158, 29);
            RemoveUserButton.TabIndex = 3;
            RemoveUserButton.Text = "Удалить";
            RemoveUserButton.UseVisualStyleBackColor = true;
            RemoveUserButton.Click += RemoveUserButton_Click;
            // 
            // UsersForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(RemoveUserButton);
            Controls.Add(UpdateUserButton);
            Controls.Add(AddUserButton);
            Controls.Add(UsersDataGridView);
            Name = "UsersForm";
            Text = "ReadUsersForm";
            Load += ReadUsersForm_Load;
            ((System.ComponentModel.ISupportInitialize)UsersDataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView UsersDataGridView;
        private Button AddUserButton;
        private Button UpdateUserButton;
        private Button RemoveUserButton;
    }
}