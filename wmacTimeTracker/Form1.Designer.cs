namespace wmacTimeTracker
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.notifyIcon1 = new System.Windows.Forms.NotifyIcon(this.components);
            this.PromptLabel = new System.Windows.Forms.Label();
            this.EntryTextBox = new System.Windows.Forms.TextBox();
            this.SaveButton = new System.Windows.Forms.Button();
            this.ProjectComboBox = new System.Windows.Forms.ComboBox();
            this.ProjectLabel = new System.Windows.Forms.Label();
            this.ClientLabel = new System.Windows.Forms.Label();
            this.ContactLabel = new System.Windows.Forms.Label();
            this.ClientComboBox = new System.Windows.Forms.ComboBox();
            this.ContactComboBox = new System.Windows.Forms.ComboBox();
            this.ResetTimerButton = new System.Windows.Forms.Button();
            this.BillableCheckBox = new System.Windows.Forms.CheckBox();
            this.OverrideCheckBox = new System.Windows.Forms.CheckBox();
            this.OverRideTimePicker = new System.Windows.Forms.DateTimePicker();
            this.DurationLabel = new System.Windows.Forms.Label();
            this.OverrideDateLabel = new System.Windows.Forms.Label();
            this.DurationTextBox = new System.Windows.Forms.TextBox();
            this.ReportsButton = new System.Windows.Forms.Button();
            this.ManageDataButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // notifyIcon1
            // 
            this.notifyIcon1.BalloonTipIcon = System.Windows.Forms.ToolTipIcon.Info;
            this.notifyIcon1.BalloonTipText = "wmacTimeTracker";
            this.notifyIcon1.BalloonTipTitle = "wmacTimeTracker";
            this.notifyIcon1.Icon = ((System.Drawing.Icon)(resources.GetObject("notifyIcon1.Icon")));
            this.notifyIcon1.Text = "wmacTimeTracker";
            this.notifyIcon1.Visible = true;
            this.notifyIcon1.MouseClick += new System.Windows.Forms.MouseEventHandler(this.NotifyIcon1_MouseClick);
            // 
            // PromptLabel
            // 
            this.PromptLabel.AutoSize = true;
            this.PromptLabel.Location = new System.Drawing.Point(12, 9);
            this.PromptLabel.Name = "PromptLabel";
            this.PromptLabel.Size = new System.Drawing.Size(224, 15);
            this.PromptLabel.TabIndex = 0;
            this.PromptLabel.Text = "Time until reminder: 00:15:00";
            this.PromptLabel.Enter += new System.EventHandler(this.PromptLabel_Enter);
            // 
            // EntryTextBox
            // 
            this.EntryTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.EntryTextBox.Location = new System.Drawing.Point(12, 27);
            this.EntryTextBox.MaxLength = 2147483647;
            this.EntryTextBox.Multiline = true;
            this.EntryTextBox.Name = "EntryTextBox";
            this.EntryTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.EntryTextBox.Size = new System.Drawing.Size(417, 123);
            this.EntryTextBox.TabIndex = 1;
            // 
            // SaveButton
            // 
            this.SaveButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.SaveButton.Location = new System.Drawing.Point(99, 334);
            this.SaveButton.Name = "SaveButton";
            this.SaveButton.Size = new System.Drawing.Size(98, 27);
            this.SaveButton.TabIndex = 6;
            this.SaveButton.Text = "&Save";
            this.SaveButton.UseVisualStyleBackColor = true;
            this.SaveButton.Click += new System.EventHandler(this.SaveButton_Click);
            // 
            // ProjectComboBox
            // 
            this.ProjectComboBox.AllowDrop = true;
            this.ProjectComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ProjectComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.ProjectComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.ProjectComboBox.FormattingEnabled = true;
            this.ProjectComboBox.Location = new System.Drawing.Point(100, 275);
            this.ProjectComboBox.Name = "ProjectComboBox";
            this.ProjectComboBox.Size = new System.Drawing.Size(329, 23);
            this.ProjectComboBox.TabIndex = 4;
            this.ProjectComboBox.SelectedIndexChanged += new System.EventHandler(this.ProjectComboBox_SelectedIndexChanged);
            // 
            // ProjectLabel
            // 
            this.ProjectLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ProjectLabel.AutoSize = true;
            this.ProjectLabel.Location = new System.Drawing.Point(12, 278);
            this.ProjectLabel.Name = "ProjectLabel";
            this.ProjectLabel.Size = new System.Drawing.Size(45, 15);
            this.ProjectLabel.TabIndex = 9;
            this.ProjectLabel.Text = "&Project";
            this.ProjectLabel.Enter += new System.EventHandler(this.ProjectLabel_Enter);
            // 
            // ClientLabel
            // 
            this.ClientLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ClientLabel.AutoSize = true;
            this.ClientLabel.Location = new System.Drawing.Point(12, 217);
            this.ClientLabel.Name = "ClientLabel";
            this.ClientLabel.Size = new System.Drawing.Size(39, 15);
            this.ClientLabel.TabIndex = 8;
            this.ClientLabel.Text = "&Client";
            this.ClientLabel.Enter += new System.EventHandler(this.ClientLabel_Enter);
            // 
            // ContactLabel
            // 
            this.ContactLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ContactLabel.AutoSize = true;
            this.ContactLabel.Location = new System.Drawing.Point(12, 247);
            this.ContactLabel.Name = "ContactLabel";
            this.ContactLabel.Size = new System.Drawing.Size(49, 15);
            this.ContactLabel.TabIndex = 9;
            this.ContactLabel.Text = "Co&ntact";
            this.ContactLabel.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.ContactLabel.Enter += new System.EventHandler(this.ContactLabel_Enter);
            // 
            // ClientComboBox
            // 
            this.ClientComboBox.AllowDrop = true;
            this.ClientComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ClientComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.ClientComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.ClientComboBox.FormattingEnabled = true;
            this.ClientComboBox.Location = new System.Drawing.Point(100, 214);
            this.ClientComboBox.Name = "ClientComboBox";
            this.ClientComboBox.Size = new System.Drawing.Size(329, 23);
            this.ClientComboBox.TabIndex = 2;
            this.ClientComboBox.SelectedIndexChanged += new System.EventHandler(this.ClientComboBox_SelectedIndexChanged);
            // 
            // ContactComboBox
            // 
            this.ContactComboBox.AllowDrop = true;
            this.ContactComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ContactComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.ContactComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.ContactComboBox.FormattingEnabled = true;
            this.ContactComboBox.Location = new System.Drawing.Point(100, 244);
            this.ContactComboBox.Name = "ContactComboBox";
            this.ContactComboBox.Size = new System.Drawing.Size(329, 23);
            this.ContactComboBox.TabIndex = 3;
            this.ContactComboBox.SelectedIndexChanged += new System.EventHandler(this.ContactComboBox_SelectedIndexChanged);
            // 
            // ResetTimerButton
            // 
            this.ResetTimerButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.ResetTimerButton.Location = new System.Drawing.Point(217, 334);
            this.ResetTimerButton.Name = "ResetTimerButton";
            this.ResetTimerButton.Size = new System.Drawing.Size(98, 27);
            this.ResetTimerButton.TabIndex = 7;
            this.ResetTimerButton.Text = "Break/&Lunch";
            this.ResetTimerButton.UseVisualStyleBackColor = true;
            this.ResetTimerButton.Click += new System.EventHandler(this.ResetTimerButton_Click);
            // 
            // BillableCheckBox
            // 
            this.BillableCheckBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.BillableCheckBox.AutoSize = true;
            this.BillableCheckBox.Checked = true;
            this.BillableCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.BillableCheckBox.Location = new System.Drawing.Point(100, 306);
            this.BillableCheckBox.Name = "BillableCheckBox";
            this.BillableCheckBox.Size = new System.Drawing.Size(67, 19);
            this.BillableCheckBox.TabIndex = 5;
            this.BillableCheckBox.Text = "&Billable";
            this.BillableCheckBox.UseVisualStyleBackColor = true;
            // 
            // OverrideCheckBox
            // 
            this.OverrideCheckBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.OverrideCheckBox.AutoSize = true;
            this.OverrideCheckBox.Location = new System.Drawing.Point(100, 158);
            this.OverrideCheckBox.Name = "OverrideCheckBox";
            this.OverrideCheckBox.Size = new System.Drawing.Size(72, 19);
            this.OverrideCheckBox.TabIndex = 8;
            this.OverrideCheckBox.Text = "&Override";
            this.OverrideCheckBox.UseVisualStyleBackColor = true;
            this.OverrideCheckBox.CheckedChanged += new System.EventHandler(this.OverrideCheckBox_CheckedChanged);
            // 
            // OverRideTimePicker
            // 
            this.OverRideTimePicker.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.OverRideTimePicker.Enabled = false;
            this.OverRideTimePicker.Location = new System.Drawing.Point(100, 183);
            this.OverRideTimePicker.Name = "OverRideTimePicker";
            this.OverRideTimePicker.Size = new System.Drawing.Size(176, 21);
            this.OverRideTimePicker.TabIndex = 9;
            // 
            // DurationLabel
            // 
            this.DurationLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.DurationLabel.AutoSize = true;
            this.DurationLabel.Location = new System.Drawing.Point(283, 185);
            this.DurationLabel.Name = "DurationLabel";
            this.DurationLabel.Size = new System.Drawing.Size(54, 15);
            this.DurationLabel.TabIndex = 15;
            this.DurationLabel.Text = "D&uration";
            // 
            // OverrideDateLabel
            // 
            this.OverrideDateLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.OverrideDateLabel.AutoSize = true;
            this.OverrideDateLabel.Location = new System.Drawing.Point(12, 187);
            this.OverrideDateLabel.Name = "OverrideDateLabel";
            this.OverrideDateLabel.Size = new System.Drawing.Size(82, 15);
            this.OverrideDateLabel.TabIndex = 16;
            this.OverrideDateLabel.Text = "Override &Date";
            // 
            // DurationTextBox
            // 
            this.DurationTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.DurationTextBox.Enabled = false;
            this.DurationTextBox.Location = new System.Drawing.Point(343, 182);
            this.DurationTextBox.Name = "DurationTextBox";
            this.DurationTextBox.Size = new System.Drawing.Size(86, 21);
            this.DurationTextBox.TabIndex = 10;
            // 
            // ReportsButton
            // 
            this.ReportsButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.ReportsButton.Location = new System.Drawing.Point(331, 334);
            this.ReportsButton.Name = "ReportsButton";
            this.ReportsButton.Size = new System.Drawing.Size(98, 27);
            this.ReportsButton.TabIndex = 12;
            this.ReportsButton.Text = "&Reports";
            this.ReportsButton.UseVisualStyleBackColor = true;
            this.ReportsButton.Click += new System.EventHandler(this.ReportsButton_Click);
            // 
            // ManageDataButton
            // 
            this.ManageDataButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.ManageDataButton.Location = new System.Drawing.Point(12, 334);
            this.ManageDataButton.Name = "ManageDataButton";
            this.ManageDataButton.Size = new System.Drawing.Size(75, 27);
            this.ManageDataButton.TabIndex = 11;
            this.ManageDataButton.Text = "&Manage";
            this.ManageDataButton.UseVisualStyleBackColor = true;
            this.ManageDataButton.Click += new System.EventHandler(this.ManageDataButton_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(441, 373);
            this.Controls.Add(this.ManageDataButton);
            this.Controls.Add(this.ReportsButton);
            this.Controls.Add(this.DurationTextBox);
            this.Controls.Add(this.OverrideDateLabel);
            this.Controls.Add(this.DurationLabel);
            this.Controls.Add(this.OverRideTimePicker);
            this.Controls.Add(this.OverrideCheckBox);
            this.Controls.Add(this.BillableCheckBox);
            this.Controls.Add(this.ResetTimerButton);
            this.Controls.Add(this.ContactComboBox);
            this.Controls.Add(this.ClientComboBox);
            this.Controls.Add(this.ContactLabel);
            this.Controls.Add(this.ClientLabel);
            this.Controls.Add(this.ProjectLabel);
            this.Controls.Add(this.ProjectComboBox);
            this.Controls.Add(this.SaveButton);
            this.Controls.Add(this.EntryTextBox);
            this.Controls.Add(this.PromptLabel);
            this.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "Form1";
            this.Text = "TimeTracker";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Resize += new System.EventHandler(this.Form1_Resize);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.NotifyIcon notifyIcon1;
        private System.Windows.Forms.Label PromptLabel;
        private System.Windows.Forms.TextBox EntryTextBox;
        private System.Windows.Forms.Button SaveButton;
        private System.Windows.Forms.ComboBox ProjectComboBox;
        private System.Windows.Forms.Label ProjectLabel;
        private System.Windows.Forms.Label ClientLabel;
        private System.Windows.Forms.Label ContactLabel;
        private System.Windows.Forms.ComboBox ClientComboBox;
        private System.Windows.Forms.ComboBox ContactComboBox;
        private System.Windows.Forms.Button ResetTimerButton;
        private System.Windows.Forms.CheckBox BillableCheckBox;
        private System.Windows.Forms.CheckBox OverrideCheckBox;
        private System.Windows.Forms.DateTimePicker OverRideTimePicker;
        private System.Windows.Forms.Label DurationLabel;
        private System.Windows.Forms.Label OverrideDateLabel;
        private System.Windows.Forms.TextBox DurationTextBox;
        private System.Windows.Forms.Button ReportsButton;
        private System.Windows.Forms.Button ManageDataButton;
    }
}