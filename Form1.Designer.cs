namespace MQTTTest1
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
            this.MQTT_SET = new System.Windows.Forms.GroupBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.Connect = new System.Windows.Forms.Button();
            this.topicBox = new System.Windows.Forms.GroupBox();
            this.topic = new System.Windows.Forms.TextBox();
            this.passwordBox = new System.Windows.Forms.GroupBox();
            this.password = new System.Windows.Forms.TextBox();
            this.usernameBox = new System.Windows.Forms.GroupBox();
            this.username = new System.Windows.Forms.TextBox();
            this.deviceIdBox = new System.Windows.Forms.GroupBox();
            this.deviceId = new System.Windows.Forms.TextBox();
            this.ServerAddressBox = new System.Windows.Forms.GroupBox();
            this.serverAddress = new System.Windows.Forms.TextBox();
            this.serverPortBox = new System.Windows.Forms.GroupBox();
            this.serverPort = new System.Windows.Forms.TextBox();
            this.MQTT_SET.SuspendLayout();
            this.topicBox.SuspendLayout();
            this.passwordBox.SuspendLayout();
            this.usernameBox.SuspendLayout();
            this.deviceIdBox.SuspendLayout();
            this.ServerAddressBox.SuspendLayout();
            this.serverPortBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // MQTT_SET
            // 
            this.MQTT_SET.Controls.Add(this.lblStatus);
            this.MQTT_SET.Controls.Add(this.Connect);
            this.MQTT_SET.Controls.Add(this.topicBox);
            this.MQTT_SET.Controls.Add(this.passwordBox);
            this.MQTT_SET.Controls.Add(this.usernameBox);
            this.MQTT_SET.Controls.Add(this.deviceIdBox);
            this.MQTT_SET.Controls.Add(this.ServerAddressBox);
            this.MQTT_SET.Controls.Add(this.serverPortBox);
            this.MQTT_SET.Location = new System.Drawing.Point(0, 0);
            this.MQTT_SET.Name = "MQTT_SET";
            this.MQTT_SET.Size = new System.Drawing.Size(371, 536);
            this.MQTT_SET.TabIndex = 0;
            this.MQTT_SET.TabStop = false;
            this.MQTT_SET.Text = "MQTT配置";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(77, 498);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(0, 17);
            this.lblStatus.TabIndex = 7;
            // 
            // Connect
            // 
            this.Connect.Location = new System.Drawing.Point(253, 484);
            this.Connect.Name = "Connect";
            this.Connect.Size = new System.Drawing.Size(75, 44);
            this.Connect.TabIndex = 6;
            this.Connect.Text = "Connect";
            this.Connect.UseVisualStyleBackColor = true;
            this.Connect.Click += new System.EventHandler(this.button1_Click);
            // 
            // topicBox
            // 
            this.topicBox.Controls.Add(this.topic);
            this.topicBox.Location = new System.Drawing.Point(21, 414);
            this.topicBox.Name = "topicBox";
            this.topicBox.Size = new System.Drawing.Size(331, 59);
            this.topicBox.TabIndex = 5;
            this.topicBox.TabStop = false;
            this.topicBox.Text = "topic";
            // 
            // topic
            // 
            this.topic.Location = new System.Drawing.Point(6, 22);
            this.topic.Name = "topic";
            this.topic.Size = new System.Drawing.Size(322, 23);
            this.topic.TabIndex = 0;
            // 
            // passwordBox
            // 
            this.passwordBox.Controls.Add(this.password);
            this.passwordBox.Location = new System.Drawing.Point(21, 332);
            this.passwordBox.Name = "passwordBox";
            this.passwordBox.Size = new System.Drawing.Size(331, 59);
            this.passwordBox.TabIndex = 4;
            this.passwordBox.TabStop = false;
            this.passwordBox.Text = "password";
            // 
            // password
            // 
            this.password.Location = new System.Drawing.Point(6, 22);
            this.password.Name = "password";
            this.password.Size = new System.Drawing.Size(322, 23);
            this.password.TabIndex = 0;
            // 
            // usernameBox
            // 
            this.usernameBox.Controls.Add(this.username);
            this.usernameBox.Location = new System.Drawing.Point(21, 255);
            this.usernameBox.Name = "usernameBox";
            this.usernameBox.Size = new System.Drawing.Size(331, 59);
            this.usernameBox.TabIndex = 3;
            this.usernameBox.TabStop = false;
            this.usernameBox.Text = "username";
            // 
            // username
            // 
            this.username.Location = new System.Drawing.Point(6, 22);
            this.username.Name = "username";
            this.username.Size = new System.Drawing.Size(322, 23);
            this.username.TabIndex = 0;
            // 
            // deviceIdBox
            // 
            this.deviceIdBox.Controls.Add(this.deviceId);
            this.deviceIdBox.Location = new System.Drawing.Point(21, 176);
            this.deviceIdBox.Name = "deviceIdBox";
            this.deviceIdBox.Size = new System.Drawing.Size(331, 59);
            this.deviceIdBox.TabIndex = 2;
            this.deviceIdBox.TabStop = false;
            this.deviceIdBox.Text = "deviceId";
            // 
            // deviceId
            // 
            this.deviceId.Location = new System.Drawing.Point(6, 22);
            this.deviceId.Name = "deviceId";
            this.deviceId.Size = new System.Drawing.Size(322, 23);
            this.deviceId.TabIndex = 0;
            // 
            // ServerAddressBox
            // 
            this.ServerAddressBox.Controls.Add(this.serverAddress);
            this.ServerAddressBox.Location = new System.Drawing.Point(21, 22);
            this.ServerAddressBox.Name = "ServerAddressBox";
            this.ServerAddressBox.Size = new System.Drawing.Size(331, 59);
            this.ServerAddressBox.TabIndex = 0;
            this.ServerAddressBox.TabStop = false;
            this.ServerAddressBox.Text = "serverAddress";
            // 
            // serverAddress
            // 
            this.serverAddress.Location = new System.Drawing.Point(3, 22);
            this.serverAddress.Name = "serverAddress";
            this.serverAddress.Size = new System.Drawing.Size(322, 23);
            this.serverAddress.TabIndex = 0;
            // 
            // serverPortBox
            // 
            this.serverPortBox.Controls.Add(this.serverPort);
            this.serverPortBox.Location = new System.Drawing.Point(21, 98);
            this.serverPortBox.Name = "serverPortBox";
            this.serverPortBox.Size = new System.Drawing.Size(331, 59);
            this.serverPortBox.TabIndex = 1;
            this.serverPortBox.TabStop = false;
            this.serverPortBox.Text = "serverPort";
            this.serverPortBox.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // serverPort
            // 
            this.serverPort.Location = new System.Drawing.Point(6, 22);
            this.serverPort.Name = "serverPort";
            this.serverPort.Size = new System.Drawing.Size(322, 23);
            this.serverPort.TabIndex = 0;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(799, 540);
            this.Controls.Add(this.MQTT_SET);
            this.Name = "Form1";
            this.Text = "Form1";
            this.MQTT_SET.ResumeLayout(false);
            this.MQTT_SET.PerformLayout();
            this.topicBox.ResumeLayout(false);
            this.topicBox.PerformLayout();
            this.passwordBox.ResumeLayout(false);
            this.passwordBox.PerformLayout();
            this.usernameBox.ResumeLayout(false);
            this.usernameBox.PerformLayout();
            this.deviceIdBox.ResumeLayout(false);
            this.deviceIdBox.PerformLayout();
            this.ServerAddressBox.ResumeLayout(false);
            this.ServerAddressBox.PerformLayout();
            this.serverPortBox.ResumeLayout(false);
            this.serverPortBox.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private GroupBox MQTT_SET;
        private TextBox serverPort;
        private GroupBox ServerAddressBox;
        private GroupBox serverPortBox;
        private TextBox serverAddress;
        private GroupBox passwordBox;
        private TextBox password;
        private GroupBox usernameBox;
        private TextBox username;
        private GroupBox deviceIdBox;
        private TextBox deviceId;
        private Button Connect;
        private GroupBox topicBox;
        private TextBox topic;
        private Label lblStatus;
    }
}