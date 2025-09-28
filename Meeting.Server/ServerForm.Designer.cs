namespace Meeting.Server
{
    partial class ServerForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.rchEvents = new System.Windows.Forms.RichTextBox();
            this.btnStartStop = new System.Windows.Forms.Button();
            this.txtPort = new System.Windows.Forms.TextBox();
            this.labelPort = new System.Windows.Forms.Label();
            this.panelTop = new System.Windows.Forms.Panel();
            this.labelTitle = new System.Windows.Forms.Label();
            this.txtServerMessage = new System.Windows.Forms.TextBox();
            this.btnSendServerMessage = new System.Windows.Forms.Button();
            this.lstUsers = new System.Windows.Forms.ListBox();
            this.chkShowUserList = new System.Windows.Forms.CheckBox();
            this.panelTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // rchEvents
            // 
            this.rchEvents.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.rchEvents.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(30)))));
            this.rchEvents.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rchEvents.DetectUrls = false;
            this.rchEvents.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.rchEvents.ForeColor = System.Drawing.Color.LightGray;
            this.rchEvents.Location = new System.Drawing.Point(190, 110);
            this.rchEvents.Name = "rchEvents";
            this.rchEvents.ReadOnly = true;
            this.rchEvents.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.rchEvents.Size = new System.Drawing.Size(430, 290);
            this.rchEvents.TabIndex = 0;
            this.rchEvents.Text = "";
            // 
            // btnStartStop
            // 
            this.btnStartStop.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnStartStop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnStartStop.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStartStop.FlatAppearance.BorderSize = 0;
            this.btnStartStop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStartStop.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnStartStop.ForeColor = System.Drawing.Color.White;
            this.btnStartStop.Location = new System.Drawing.Point(400, 56);
            this.btnStartStop.Name = "btnStartStop";
            this.btnStartStop.Size = new System.Drawing.Size(218, 38);
            this.btnStartStop.TabIndex = 1;
            this.btnStartStop.Text = "تشغيل الخادم";
            this.btnStartStop.UseVisualStyleBackColor = false;
            this.btnStartStop.Click += new System.EventHandler(this.btnStartStop_Click);
            // 
            // txtPort
            // 
            this.txtPort.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(45)))));
            this.txtPort.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPort.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPort.ForeColor = System.Drawing.Color.White;
            this.txtPort.Location = new System.Drawing.Point(100, 62);
            this.txtPort.Name = "txtPort";
            this.txtPort.Size = new System.Drawing.Size(120, 34);
            this.txtPort.TabIndex = 2;
            this.txtPort.Text = "8080";
            this.txtPort.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // labelPort
            // 
            this.labelPort.AutoSize = true;
            this.labelPort.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.labelPort.ForeColor = System.Drawing.Color.Silver;
            this.labelPort.Location = new System.Drawing.Point(12, 65);
            this.labelPort.Name = "labelPort";
            this.labelPort.Size = new System.Drawing.Size(102, 28);
            this.labelPort.TabIndex = 3;
            this.labelPort.Text = "رقم المنفذ:";
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
            this.panelTop.Controls.Add(this.labelTitle);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(630, 45);
            this.panelTop.TabIndex = 4;
            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.labelTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.labelTitle.Location = new System.Drawing.Point(12, 9);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(315, 38);
            this.labelTitle.TabIndex = 4;
            this.labelTitle.Text = "💎 خادم الاجتماعات الفخم";
            // 
            // txtServerMessage
            // 
            this.txtServerMessage.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtServerMessage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(45)))));
            this.txtServerMessage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtServerMessage.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtServerMessage.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.txtServerMessage.Location = new System.Drawing.Point(190, 412);
            this.txtServerMessage.Multiline = true;
            this.txtServerMessage.Name = "txtServerMessage";
            this.txtServerMessage.Size = new System.Drawing.Size(332, 38);
            this.txtServerMessage.TabIndex = 5;
            this.txtServerMessage.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtServerMessage_KeyDown);
            // 
            // btnSendServerMessage
            // 
            this.btnSendServerMessage.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSendServerMessage.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnSendServerMessage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSendServerMessage.FlatAppearance.BorderSize = 0;
            this.btnSendServerMessage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSendServerMessage.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnSendServerMessage.ForeColor = System.Drawing.Color.White;
            this.btnSendServerMessage.Location = new System.Drawing.Point(528, 412);
            this.btnSendServerMessage.Name = "btnSendServerMessage";
            this.btnSendServerMessage.Size = new System.Drawing.Size(90, 38);
            this.btnSendServerMessage.TabIndex = 6;
            this.btnSendServerMessage.Text = "إرسال خادم";
            this.btnSendServerMessage.UseVisualStyleBackColor = false;
            this.btnSendServerMessage.Click += new System.EventHandler(this.btnSendServerMessage_Click);
            // 
            // lstUsers
            // 
            this.lstUsers.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.lstUsers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(30)))));
            this.lstUsers.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstUsers.ForeColor = System.Drawing.Color.LightPink;
            this.lstUsers.FormattingEnabled = true;
            this.lstUsers.ItemHeight = 25;
            this.lstUsers.Location = new System.Drawing.Point(12, 110);
            this.lstUsers.Name = "lstUsers";
            this.lstUsers.Size = new System.Drawing.Size(170, 275);
            this.lstUsers.TabIndex = 7;
            // 
            // chkShowUserList
            // 
            this.chkShowUserList.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.chkShowUserList.AutoSize = true;
            this.chkShowUserList.Checked = true;
            this.chkShowUserList.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkShowUserList.ForeColor = System.Drawing.Color.LightGray;
            this.chkShowUserList.Location = new System.Drawing.Point(12, 413);
            this.chkShowUserList.Name = "chkShowUserList";
            this.chkShowUserList.Size = new System.Drawing.Size(193, 29);
            this.chkShowUserList.TabIndex = 8;
            this.chkShowUserList.Text = "عرض القائمة للعملاء";
            this.chkShowUserList.UseVisualStyleBackColor = true;
            this.chkShowUserList.CheckedChanged += new System.EventHandler(this.chkShowUserList_CheckedChanged);
            // 
            // ServerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.ClientSize = new System.Drawing.Size(630, 462);
            this.Controls.Add(this.chkShowUserList);
            this.Controls.Add(this.lstUsers);
            this.Controls.Add(this.btnSendServerMessage);
            this.Controls.Add(this.txtServerMessage);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.labelPort);
            this.Controls.Add(this.txtPort);
            this.Controls.Add(this.btnStartStop);
            this.Controls.Add(this.rchEvents);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.MinimumSize = new System.Drawing.Size(600, 450);
            this.Name = "ServerForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Text = "Meeting Server - [Fakham]";
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RichTextBox rchEvents;
        private System.Windows.Forms.Button btnStartStop;
        private System.Windows.Forms.TextBox txtPort;
        private System.Windows.Forms.Label labelPort;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.TextBox txtServerMessage;
        private System.Windows.Forms.Button btnSendServerMessage;
        private System.Windows.Forms.ListBox lstUsers;
        private System.Windows.Forms.CheckBox chkShowUserList;
    }
}