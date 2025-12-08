namespace WinFormsApp
{
    partial class MainForm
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
            components = new System.ComponentModel.Container();
            contextMenuStrip1 = new ContextMenuStrip(components);
            contextMenuStrip2 = new ContextMenuStrip(components);
            UsersToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1 = new MenuStrip();
            ModulsToolStripMenuItem = new ToolStripMenuItem();
            UsersToolStripMenuItem1 = new ToolStripMenuItem();
            AddUserToolStripMenuItem = new ToolStripMenuItem();
            RemoveUserToolStripMenuItem = new ToolStripMenuItem();
            ReadUsersToolStripMenuItem = new ToolStripMenuItem();
            contextMenuStrip2.SuspendLayout();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // contextMenuStrip2
            // 
            contextMenuStrip2.ImageScalingSize = new Size(20, 20);
            contextMenuStrip2.Items.AddRange(new ToolStripItem[] { UsersToolStripMenuItem });
            contextMenuStrip2.Name = "contextMenuStrip2";
            contextMenuStrip2.Size = new Size(178, 28);
            // 
            // UsersToolStripMenuItem
            // 
            UsersToolStripMenuItem.Name = "UsersToolStripMenuItem";
            UsersToolStripMenuItem.Size = new Size(177, 24);
            UsersToolStripMenuItem.Text = "Пользователи";
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { ModulsToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 2;
            menuStrip1.Text = "menuStrip1";
            // 
            // ModulsToolStripMenuItem
            // 
            ModulsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { UsersToolStripMenuItem1 });
            ModulsToolStripMenuItem.Name = "ModulsToolStripMenuItem";
            ModulsToolStripMenuItem.Size = new Size(77, 24);
            ModulsToolStripMenuItem.Text = "Модули";
            ModulsToolStripMenuItem.Click += ModulsToolStripMenuItem_Click;
            // 
            // UsersToolStripMenuItem1
            // 
            UsersToolStripMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { AddUserToolStripMenuItem, RemoveUserToolStripMenuItem, ReadUsersToolStripMenuItem });
            UsersToolStripMenuItem1.Name = "UsersToolStripMenuItem1";
            UsersToolStripMenuItem1.Size = new Size(224, 26);
            UsersToolStripMenuItem1.Text = "Пользователи";
            // 
            // AddUserToolStripMenuItem
            // 
            AddUserToolStripMenuItem.Name = "AddUserToolStripMenuItem";
            AddUserToolStripMenuItem.Size = new Size(224, 26);
            AddUserToolStripMenuItem.Text = "Добавить";
            AddUserToolStripMenuItem.Click += AddUserToolStripMenuItem_Click;
            // 
            // RemoveUserToolStripMenuItem
            // 
            RemoveUserToolStripMenuItem.Name = "RemoveUserToolStripMenuItem";
            RemoveUserToolStripMenuItem.Size = new Size(224, 26);
            RemoveUserToolStripMenuItem.Text = "Удалить";
            RemoveUserToolStripMenuItem.Click += RemoveUserToolStripMenuItem_Click;
            // 
            // ReadUsersToolStripMenuItem
            // 
            ReadUsersToolStripMenuItem.Name = "ReadUsersToolStripMenuItem";
            ReadUsersToolStripMenuItem.Size = new Size(224, 26);
            ReadUsersToolStripMenuItem.Text = "Просмотреть";
            ReadUsersToolStripMenuItem.Click += ReadUsersToolStripMenuItem_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "MainForm";
            Text = "MainForm";
            Load += MainForm_Load;
            contextMenuStrip2.ResumeLayout(false);
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ContextMenuStrip contextMenuStrip1;
        private ContextMenuStrip contextMenuStrip2;
        private ToolStripMenuItem UsersToolStripMenuItem;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem ModulsToolStripMenuItem;
        private ToolStripMenuItem UsersToolStripMenuItem1;
        private ToolStripMenuItem AddUserToolStripMenuItem;
        private ToolStripMenuItem RemoveUserToolStripMenuItem;
        private ToolStripMenuItem ReadUsersToolStripMenuItem;
    }
}