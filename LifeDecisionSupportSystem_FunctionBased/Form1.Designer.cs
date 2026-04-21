namespace LifeDecisionSupportSystem_FunctionBased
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
            this.txtBudget = new System.Windows.Forms.TextBox();
            this.txtCost = new System.Windows.Forms.TextBox();
            this.cmbUrgency = new System.Windows.Forms.ComboBox();
            this.cmbImportance = new System.Windows.Forms.ComboBox();
            this.cmbRisk = new System.Windows.Forms.ComboBox();
            this.btnEvaluate = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.lblDisplay = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblBudget = new System.Windows.Forms.Label();
            this.lblCost = new System.Windows.Forms.Label();
            this.lblUrgency = new System.Windows.Forms.Label();
            this.lblImportance = new System.Windows.Forms.Label();
            this.lblRisk = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtBudget
            // 
            this.txtBudget.Location = new System.Drawing.Point(202, 133);
            this.txtBudget.Name = "txtBudget";
            this.txtBudget.Size = new System.Drawing.Size(159, 22);
            this.txtBudget.TabIndex = 0;
            // 
            // txtCost
            // 
            this.txtCost.Location = new System.Drawing.Point(202, 175);
            this.txtCost.Name = "txtCost";
            this.txtCost.Size = new System.Drawing.Size(159, 22);
            this.txtCost.TabIndex = 1;
            // 
            // cmbUrgency
            // 
            this.cmbUrgency.FormattingEnabled = true;
            this.cmbUrgency.Items.AddRange(new object[] {
            "Low",
            "Medium",
            "High"});
            this.cmbUrgency.Location = new System.Drawing.Point(202, 222);
            this.cmbUrgency.Name = "cmbUrgency";
            this.cmbUrgency.Size = new System.Drawing.Size(159, 24);
            this.cmbUrgency.TabIndex = 2;
            // 
            // cmbImportance
            // 
            this.cmbImportance.FormattingEnabled = true;
            this.cmbImportance.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10"});
            this.cmbImportance.Location = new System.Drawing.Point(202, 269);
            this.cmbImportance.Name = "cmbImportance";
            this.cmbImportance.Size = new System.Drawing.Size(159, 24);
            this.cmbImportance.TabIndex = 3;
            // 
            // cmbRisk
            // 
            this.cmbRisk.FormattingEnabled = true;
            this.cmbRisk.Items.AddRange(new object[] {
            "Low",
            "Medium",
            "High"});
            this.cmbRisk.Location = new System.Drawing.Point(202, 313);
            this.cmbRisk.Name = "cmbRisk";
            this.cmbRisk.Size = new System.Drawing.Size(159, 24);
            this.cmbRisk.TabIndex = 4;
            // 
            // btnEvaluate
            // 
            this.btnEvaluate.Font = new System.Drawing.Font("Cascadia Mono", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEvaluate.Location = new System.Drawing.Point(120, 367);
            this.btnEvaluate.Name = "btnEvaluate";
            this.btnEvaluate.Size = new System.Drawing.Size(117, 48);
            this.btnEvaluate.TabIndex = 5;
            this.btnEvaluate.Text = "EVALUATE";
            this.btnEvaluate.UseVisualStyleBackColor = true;
            this.btnEvaluate.Click += new System.EventHandler(this.btnEvaluate_Click);
            // 
            // btnReset
            // 
            this.btnReset.Font = new System.Drawing.Font("Cascadia Mono", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReset.Location = new System.Drawing.Point(243, 367);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(117, 48);
            this.btnReset.TabIndex = 6;
            this.btnReset.Text = "RESET";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // lblDisplay
            // 
            this.lblDisplay.AutoSize = true;
            this.lblDisplay.Font = new System.Drawing.Font("Cascadia Mono", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDisplay.Location = new System.Drawing.Point(412, 127);
            this.lblDisplay.Name = "lblDisplay";
            this.lblDisplay.Size = new System.Drawing.Size(84, 27);
            this.lblDisplay.TabIndex = 7;
            this.lblDisplay.Text = "RESULT";
            this.lblDisplay.Click += new System.EventHandler(this.label1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Cascadia Mono", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(84, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(666, 52);
            this.label1.TabIndex = 8;
            this.label1.Text = "LIFE DECISION SUPPORT SYSTEM";
            this.label1.Click += new System.EventHandler(this.label1_Click_1);
            // 
            // lblBudget
            // 
            this.lblBudget.AutoSize = true;
            this.lblBudget.Font = new System.Drawing.Font("Cascadia Mono", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBudget.Location = new System.Drawing.Point(100, 128);
            this.lblBudget.Name = "lblBudget";
            this.lblBudget.Size = new System.Drawing.Size(96, 27);
            this.lblBudget.TabIndex = 9;
            this.lblBudget.Text = "Budget:";
            this.lblBudget.Click += new System.EventHandler(this.label2_Click);
            // 
            // lblCost
            // 
            this.lblCost.AutoSize = true;
            this.lblCost.Font = new System.Drawing.Font("Cascadia Mono", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCost.Location = new System.Drawing.Point(124, 171);
            this.lblCost.Name = "lblCost";
            this.lblCost.Size = new System.Drawing.Size(72, 27);
            this.lblCost.TabIndex = 10;
            this.lblCost.Text = "Cost:";
            // 
            // lblUrgency
            // 
            this.lblUrgency.AutoSize = true;
            this.lblUrgency.Font = new System.Drawing.Font("Cascadia Mono", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUrgency.Location = new System.Drawing.Point(88, 216);
            this.lblUrgency.Name = "lblUrgency";
            this.lblUrgency.Size = new System.Drawing.Size(108, 27);
            this.lblUrgency.TabIndex = 11;
            this.lblUrgency.Text = "Urgency:";
            // 
            // lblImportance
            // 
            this.lblImportance.AutoSize = true;
            this.lblImportance.Font = new System.Drawing.Font("Cascadia Mono", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblImportance.Location = new System.Drawing.Point(52, 263);
            this.lblImportance.Name = "lblImportance";
            this.lblImportance.Size = new System.Drawing.Size(144, 27);
            this.lblImportance.TabIndex = 12;
            this.lblImportance.Text = "Importance:";
            // 
            // lblRisk
            // 
            this.lblRisk.AutoSize = true;
            this.lblRisk.Font = new System.Drawing.Font("Cascadia Mono", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRisk.Location = new System.Drawing.Point(124, 309);
            this.lblRisk.Name = "lblRisk";
            this.lblRisk.Size = new System.Drawing.Size(72, 27);
            this.lblRisk.TabIndex = 13;
            this.lblRisk.Text = "Risk:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(850, 483);
            this.Controls.Add(this.lblRisk);
            this.Controls.Add(this.lblImportance);
            this.Controls.Add(this.lblUrgency);
            this.Controls.Add(this.lblCost);
            this.Controls.Add(this.lblBudget);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblDisplay);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnEvaluate);
            this.Controls.Add(this.cmbRisk);
            this.Controls.Add(this.cmbImportance);
            this.Controls.Add(this.cmbUrgency);
            this.Controls.Add(this.txtCost);
            this.Controls.Add(this.txtBudget);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtBudget;
        private System.Windows.Forms.TextBox txtCost;
        private System.Windows.Forms.ComboBox cmbUrgency;
        private System.Windows.Forms.ComboBox cmbImportance;
        private System.Windows.Forms.ComboBox cmbRisk;
        private System.Windows.Forms.Button btnEvaluate;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Label lblDisplay;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblBudget;
        private System.Windows.Forms.Label lblCost;
        private System.Windows.Forms.Label lblUrgency;
        private System.Windows.Forms.Label lblImportance;
        private System.Windows.Forms.Label lblRisk;
    }
}

