namespace OfflineRailwayAlertSystem.forms
{
    partial class NavigationForm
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
            this.label1 = new System.Windows.Forms.Label();
            this.lblStartStation = new System.Windows.Forms.Label();
            this.lblProgress = new System.Windows.Forms.Label();
            this.lblNext = new System.Windows.Forms.Label();
            this.lblCurrent = new System.Windows.Forms.Label();
            this.lblPrevious = new System.Windows.Forms.Label();
            this.lblDestination = new System.Windows.Forms.Label();
            this.progressJourney = new System.Windows.Forms.ProgressBar();
            this.lblGPSStatus = new System.Windows.Forms.Label();
            this.lblAlert = new System.Windows.Forms.Label();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnAIAssistant = new System.Windows.Forms.Button();
            this.btnStopJourney = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.panel5 = new System.Windows.Forms.Panel();
            this.panel6 = new System.Windows.Forms.Panel();
            this.panel7 = new System.Windows.Forms.Panel();
            this.panel8 = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel5.SuspendLayout();
            this.panel6.SuspendLayout();
            this.panel7.SuspendLayout();
            this.panel8.SuspendLayout();
            this.SuspendLayout();
            //
            // label1
            //
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Unispace", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Coral;
            this.label1.Location = new System.Drawing.Point(485, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(547, 57);
            this.label1.TabIndex = 0;
            this.label1.Text = "RAILWAY NAVIGATION";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblStartStation
            //
            this.lblStartStation.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblStartStation.BackColor = System.Drawing.Color.Transparent;
            this.lblStartStation.Font = new System.Drawing.Font("Unispace", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStartStation.ForeColor = System.Drawing.Color.Crimson;
            this.lblStartStation.Location = new System.Drawing.Point(13, 25);
            this.lblStartStation.Name = "lblStartStation";
            this.lblStartStation.Size = new System.Drawing.Size(366, 53);
            this.lblStartStation.TabIndex = 1;
            this.lblStartStation.Text = "Starting Station:";
            this.lblStartStation.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblProgress
            //
            this.lblProgress.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblProgress.BackColor = System.Drawing.Color.Transparent;
            this.lblProgress.Font = new System.Drawing.Font("Unispace", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProgress.ForeColor = System.Drawing.Color.Coral;
            this.lblProgress.Location = new System.Drawing.Point(13, 32);
            this.lblProgress.Name = "lblProgress";
            this.lblProgress.Size = new System.Drawing.Size(227, 37);
            this.lblProgress.TabIndex = 3;
            this.lblProgress.Text = "Journey Progress: 0%";
            this.lblProgress.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblProgress.Click += new System.EventHandler(this.label4_Click);
            //
            // lblNext
            //
            this.lblNext.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblNext.BackColor = System.Drawing.Color.Transparent;
            this.lblNext.Font = new System.Drawing.Font("Unispace", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNext.ForeColor = System.Drawing.Color.Crimson;
            this.lblNext.Location = new System.Drawing.Point(26, 26);
            this.lblNext.Name = "lblNext";
            this.lblNext.Size = new System.Drawing.Size(337, 53);
            this.lblNext.TabIndex = 4;
            this.lblNext.Text = "Next Station:";
            this.lblNext.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblNext.Click += new System.EventHandler(this.lblNext_Click);
            //
            // lblCurrent
            //
            this.lblCurrent.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblCurrent.BackColor = System.Drawing.Color.Transparent;
            this.lblCurrent.Font = new System.Drawing.Font("Unispace", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCurrent.ForeColor = System.Drawing.Color.Crimson;
            this.lblCurrent.Location = new System.Drawing.Point(-2, 23);
            this.lblCurrent.Name = "lblCurrent";
            this.lblCurrent.Size = new System.Drawing.Size(793, 57);
            this.lblCurrent.TabIndex = 5;
            this.lblCurrent.Text = "Current Station:";
            this.lblCurrent.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblCurrent.Click += new System.EventHandler(this.lblCurrent_Click);
            //
            // lblPrevious
            //
            this.lblPrevious.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblPrevious.BackColor = System.Drawing.Color.Transparent;
            this.lblPrevious.Font = new System.Drawing.Font("Unispace", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrevious.ForeColor = System.Drawing.Color.Crimson;
            this.lblPrevious.Location = new System.Drawing.Point(16, 26);
            this.lblPrevious.Name = "lblPrevious";
            this.lblPrevious.Size = new System.Drawing.Size(363, 53);
            this.lblPrevious.TabIndex = 6;
            this.lblPrevious.Text = "Previous Station:";
            this.lblPrevious.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblPrevious.Click += new System.EventHandler(this.lblPrevious_Click);
            //
            // lblDestination
            //
            this.lblDestination.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblDestination.BackColor = System.Drawing.Color.Transparent;
            this.lblDestination.Font = new System.Drawing.Font("Unispace", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDestination.ForeColor = System.Drawing.Color.Crimson;
            this.lblDestination.Location = new System.Drawing.Point(26, 25);
            this.lblDestination.Name = "lblDestination";
            this.lblDestination.Size = new System.Drawing.Size(344, 53);
            this.lblDestination.TabIndex = 7;
            this.lblDestination.Text = "Destination:";
            this.lblDestination.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDestination.Click += new System.EventHandler(this.lblDestination_Click);
            //
            // progressJourney
            //
            this.progressJourney.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.progressJourney.BackColor = System.Drawing.Color.RosyBrown;
            this.progressJourney.ForeColor = System.Drawing.SystemColors.Info;
            this.progressJourney.Location = new System.Drawing.Point(246, 32);
            this.progressJourney.Name = "progressJourney";
            this.progressJourney.Size = new System.Drawing.Size(545, 37);
            this.progressJourney.TabIndex = 8;
            //
            // lblGPSStatus
            //
            this.lblGPSStatus.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblGPSStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblGPSStatus.Font = new System.Drawing.Font("Unispace", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGPSStatus.ForeColor = System.Drawing.Color.Coral;
            this.lblGPSStatus.Location = new System.Drawing.Point(16, 32);
            this.lblGPSStatus.Name = "lblGPSStatus";
            this.lblGPSStatus.Size = new System.Drawing.Size(726, 43);
            this.lblGPSStatus.TabIndex = 9;
            this.lblGPSStatus.Text = "GPS: OFFLINE";
            this.lblGPSStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblAlert
            //
            this.lblAlert.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblAlert.BackColor = System.Drawing.Color.Transparent;
            this.lblAlert.Font = new System.Drawing.Font("Unispace", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAlert.ForeColor = System.Drawing.Color.Coral;
            this.lblAlert.Location = new System.Drawing.Point(16, 75);
            this.lblAlert.Name = "lblAlert";
            this.lblAlert.Size = new System.Drawing.Size(606, 43);
            this.lblAlert.TabIndex = 10;
            this.lblAlert.Text = "No alerts";
            this.lblAlert.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // btnBack
            //
            this.btnBack.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnBack.BackColor = System.Drawing.Color.CornflowerBlue;
            this.btnBack.Font = new System.Drawing.Font("Unispace", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBack.Location = new System.Drawing.Point(420, 125);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(135, 64);
            this.btnBack.TabIndex = 11;
            this.btnBack.Text = "BACK";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            //
            // btnAIAssistant
            //
            this.btnAIAssistant.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnAIAssistant.BackColor = System.Drawing.Color.Coral;
            this.btnAIAssistant.Font = new System.Drawing.Font("Unispace", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAIAssistant.Location = new System.Drawing.Point(277, 195);
            this.btnAIAssistant.Name = "btnAIAssistant";
            this.btnAIAssistant.Size = new System.Drawing.Size(278, 64);
            this.btnAIAssistant.TabIndex = 12;
            this.btnAIAssistant.Text = "AI ASSISTANT";
            this.btnAIAssistant.UseVisualStyleBackColor = false;
            this.btnAIAssistant.Click += new System.EventHandler(this.btnAIAssistant_Click);
            //
            // btnStopJourney
            //
            this.btnStopJourney.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnStopJourney.BackColor = System.Drawing.Color.Cyan;
            this.btnStopJourney.Font = new System.Drawing.Font("Unispace", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStopJourney.Location = new System.Drawing.Point(277, 125);
            this.btnStopJourney.Name = "btnStopJourney";
            this.btnStopJourney.Size = new System.Drawing.Size(143, 64);
            this.btnStopJourney.TabIndex = 13;
            this.btnStopJourney.Text = "STOP JOURNEY";
            this.btnStopJourney.UseVisualStyleBackColor = false;
            this.btnStopJourney.Click += new System.EventHandler(this.btnStopJourney_Click);
            //
            // panel1
            //
            this.panel1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panel1.BackgroundImage = global::OfflineRailwayAlertSystem.Properties.Resources.railway_background;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(12, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1395, 100);
            this.panel1.TabIndex = 14;
            //
            // panel2
            //
            this.panel2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panel2.BackgroundImage = global::OfflineRailwayAlertSystem.Properties.Resources.railway_background;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel2.Controls.Add(this.lblCurrent);
            this.panel2.Location = new System.Drawing.Point(363, 140);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(814, 100);
            this.panel2.TabIndex = 15;
            //
            // panel3
            //
            this.panel3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panel3.BackgroundImage = global::OfflineRailwayAlertSystem.Properties.Resources.railway_background;
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel3.Controls.Add(this.lblStartStation);
            this.panel3.Location = new System.Drawing.Point(363, 246);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(422, 100);
            this.panel3.TabIndex = 16;
            //
            // panel4
            //
            this.panel4.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panel4.BackgroundImage = global::OfflineRailwayAlertSystem.Properties.Resources.railway_background;
            this.panel4.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel4.Controls.Add(this.lblDestination);
            this.panel4.Location = new System.Drawing.Point(791, 246);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(386, 100);
            this.panel4.TabIndex = 17;
            //
            // panel5
            //
            this.panel5.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panel5.BackgroundImage = global::OfflineRailwayAlertSystem.Properties.Resources.railway_background;
            this.panel5.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel5.Controls.Add(this.lblPrevious);
            this.panel5.Location = new System.Drawing.Point(363, 351);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(422, 100);
            this.panel5.TabIndex = 17;
            //
            // panel6
            //
            this.panel6.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panel6.BackgroundImage = global::OfflineRailwayAlertSystem.Properties.Resources.railway_background;
            this.panel6.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel6.Controls.Add(this.lblNext);
            this.panel6.Location = new System.Drawing.Point(791, 351);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(386, 100);
            this.panel6.TabIndex = 18;
            //
            // panel7
            //
            this.panel7.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panel7.BackgroundImage = global::OfflineRailwayAlertSystem.Properties.Resources.journey_navigation_background;
            this.panel7.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel7.Controls.Add(this.lblProgress);
            this.panel7.Controls.Add(this.progressJourney);
            this.panel7.Location = new System.Drawing.Point(363, 457);
            this.panel7.Name = "panel7";
            this.panel7.Size = new System.Drawing.Size(814, 100);
            this.panel7.TabIndex = 18;
            //
            // panel8
            //
            this.panel8.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panel8.BackgroundImage = global::OfflineRailwayAlertSystem.Properties.Resources.railway_background;
            this.panel8.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel8.Controls.Add(this.lblGPSStatus);
            this.panel8.Controls.Add(this.lblAlert);
            this.panel8.Controls.Add(this.btnStopJourney);
            this.panel8.Controls.Add(this.btnBack);
            this.panel8.Controls.Add(this.btnAIAssistant);
            this.panel8.Location = new System.Drawing.Point(363, 564);
            this.panel8.Name = "panel8";
            this.panel8.Size = new System.Drawing.Size(814, 276);
            this.panel8.TabIndex = 19;
            this.panel8.Paint += new System.Windows.Forms.PaintEventHandler(this.panel8_Paint);
            //
            // NavigationForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::OfflineRailwayAlertSystem.Properties.Resources.journey_navigation_background;
            this.ClientSize = new System.Drawing.Size(1419, 877);
            this.Controls.Add(this.panel8);
            this.Controls.Add(this.panel7);
            this.Controls.Add(this.panel6);
            this.Controls.Add(this.panel5);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Name = "NavigationForm";
            this.Text = "NavigationForm";
            this.Load += new System.EventHandler(this.NavigationForm_Load);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.panel5.ResumeLayout(false);
            this.panel6.ResumeLayout(false);
            this.panel7.ResumeLayout(false);
            this.panel8.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblStartStation;
        private System.Windows.Forms.Label lblProgress;
        private System.Windows.Forms.Label lblNext;
        private System.Windows.Forms.Label lblCurrent;
        private System.Windows.Forms.Label lblPrevious;
        private System.Windows.Forms.Label lblDestination;
        private System.Windows.Forms.ProgressBar progressJourney;
        private System.Windows.Forms.Label lblGPSStatus;
        private System.Windows.Forms.Label lblAlert;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnAIAssistant;
        private System.Windows.Forms.Button btnStopJourney;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.Panel panel8;
    }
}