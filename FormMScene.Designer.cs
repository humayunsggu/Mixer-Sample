namespace MMixer_ControlTest
{
    partial class FormMScene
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
            this.comboItems = new System.Windows.Forms.ComboBox();
            this.buttonSet = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.numericMsec = new System.Windows.Forms.NumericUpDown();
            this.textBoxXML = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.comboAttr = new System.Windows.Forms.ComboBox();
            this.buttonInvoke = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.textBoxAddXML = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.comboParents = new System.Windows.Forms.ComboBox();
            this.textBoxNewID = new System.Windows.Forms.TextBox();
            this.labelAdd = new System.Windows.Forms.Label();
            this.buttonAdd = new System.Windows.Forms.Button();
            this.labelUpdate = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.numericMsecInvoke = new System.Windows.Forms.NumericUpDown();
            this.label8 = new System.Windows.Forms.Label();
            this.buttonRemove = new System.Windows.Forms.Button();
            this.checkBoxHiLight = new System.Windows.Forms.CheckBox();
            this.mScenesControl = new MMixer_ControlTest.MScenesControl();
            ((System.ComponentModel.ISupportInitialize)(this.numericMsec)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericMsecInvoke)).BeginInit();
            this.SuspendLayout();
            // 
            // comboItems
            // 
            this.comboItems.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.comboItems.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboItems.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.comboItems.FormattingEnabled = true;
            this.comboItems.Location = new System.Drawing.Point(112, 245);
            this.comboItems.Name = "comboItems";
            this.comboItems.Size = new System.Drawing.Size(312, 23);
            this.comboItems.TabIndex = 0;
            this.comboItems.SelectedIndexChanged += new System.EventHandler(this.comboItems_SelectedIndexChanged);
            // 
            // buttonSet
            // 
            this.buttonSet.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonSet.Location = new System.Drawing.Point(579, 245);
            this.buttonSet.Name = "buttonSet";
            this.buttonSet.Size = new System.Drawing.Size(112, 23);
            this.buttonSet.TabIndex = 2;
            this.buttonSet.Text = "SceneSet(...)";
            this.buttonSet.UseVisualStyleBackColor = true;
            this.buttonSet.Click += new System.EventHandler(this.buttonUpdate_Click);
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(811, 250);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(19, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "for";
            // 
            // numericMsec
            // 
            this.numericMsec.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.numericMsec.Location = new System.Drawing.Point(834, 247);
            this.numericMsec.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numericMsec.Name = "numericMsec";
            this.numericMsec.Size = new System.Drawing.Size(53, 20);
            this.numericMsec.TabIndex = 4;
            // 
            // textBoxXML
            // 
            this.textBoxXML.AcceptsReturn = true;
            this.textBoxXML.AcceptsTab = true;
            this.textBoxXML.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxXML.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxXML.Location = new System.Drawing.Point(12, 274);
            this.textBoxXML.Multiline = true;
            this.textBoxXML.Name = "textBoxXML";
            this.textBoxXML.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.textBoxXML.Size = new System.Drawing.Size(911, 332);
            this.textBoxXML.TabIndex = 5;
            this.textBoxXML.TabStop = false;
            this.textBoxXML.WordWrap = false;
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(895, 251);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(32, 13);
            this.label3.TabIndex = 6;
            this.label3.Text = "msec";
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label4.Location = new System.Drawing.Point(421, 249);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(54, 13);
            this.label4.TabIndex = 8;
            this.label4.Text = "Attribute:";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // comboAttr
            // 
            this.comboAttr.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.comboAttr.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.comboAttr.FormattingEnabled = true;
            this.comboAttr.Location = new System.Drawing.Point(481, 245);
            this.comboAttr.Name = "comboAttr";
            this.comboAttr.Size = new System.Drawing.Size(92, 23);
            this.comboAttr.TabIndex = 7;
            this.comboAttr.SelectedIndexChanged += new System.EventHandler(this.comboAttr_SelectedIndexChanged);
            // 
            // buttonInvoke
            // 
            this.buttonInvoke.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonInvoke.Location = new System.Drawing.Point(697, 55);
            this.buttonInvoke.Name = "buttonInvoke";
            this.buttonInvoke.Size = new System.Drawing.Size(112, 23);
            this.buttonInvoke.TabIndex = 9;
            this.buttonInvoke.Text = "SceneInvoke(...)";
            this.buttonInvoke.UseVisualStyleBackColor = true;
            this.buttonInvoke.Click += new System.EventHandler(this.buttonInvoke_Click);
            // 
            // label5
            // 
            this.label5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label5.Location = new System.Drawing.Point(397, 59);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(71, 13);
            this.label5.TabIndex = 16;
            this.label5.Text = "New Item ID:";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // textBoxAddXML
            // 
            this.textBoxAddXML.AcceptsReturn = true;
            this.textBoxAddXML.AcceptsTab = true;
            this.textBoxAddXML.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxAddXML.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxAddXML.Location = new System.Drawing.Point(12, 85);
            this.textBoxAddXML.Multiline = true;
            this.textBoxAddXML.Name = "textBoxAddXML";
            this.textBoxAddXML.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.textBoxAddXML.Size = new System.Drawing.Size(911, 133);
            this.textBoxAddXML.TabIndex = 14;
            this.textBoxAddXML.TabStop = false;
            this.textBoxAddXML.WordWrap = false;
            // 
            // label6
            // 
            this.label6.Location = new System.Drawing.Point(12, 58);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(56, 13);
            this.label6.TabIndex = 13;
            this.label6.Text = "Parent ID:";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // comboParents
            // 
            this.comboParents.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.comboParents.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboParents.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.comboParents.FormattingEnabled = true;
            this.comboParents.Location = new System.Drawing.Point(69, 54);
            this.comboParents.Name = "comboParents";
            this.comboParents.Size = new System.Drawing.Size(322, 23);
            this.comboParents.TabIndex = 12;
            this.comboParents.SelectedIndexChanged += new System.EventHandler(this.comboParents_SelectedIndexChanged);
            // 
            // textBoxNewID
            // 
            this.textBoxNewID.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxNewID.Location = new System.Drawing.Point(468, 56);
            this.textBoxNewID.Name = "textBoxNewID";
            this.textBoxNewID.Size = new System.Drawing.Size(102, 20);
            this.textBoxNewID.TabIndex = 17;
            // 
            // labelAdd
            // 
            this.labelAdd.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.labelAdd.BackColor = System.Drawing.Color.WhiteSmoke;
            this.labelAdd.Location = new System.Drawing.Point(12, 37);
            this.labelAdd.Name = "labelAdd";
            this.labelAdd.Size = new System.Drawing.Size(911, 15);
            this.labelAdd.TabIndex = 18;
            this.labelAdd.Text = "Add new item";
            this.labelAdd.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // buttonAdd
            // 
            this.buttonAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonAdd.Location = new System.Drawing.Point(579, 55);
            this.buttonAdd.Name = "buttonAdd";
            this.buttonAdd.Size = new System.Drawing.Size(112, 23);
            this.buttonAdd.TabIndex = 19;
            this.buttonAdd.Text = "SceneAdd(...)";
            this.buttonAdd.UseVisualStyleBackColor = true;
            this.buttonAdd.Click += new System.EventHandler(this.buttonAdd_Click);
            // 
            // labelUpdate
            // 
            this.labelUpdate.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.labelUpdate.BackColor = System.Drawing.Color.WhiteSmoke;
            this.labelUpdate.Location = new System.Drawing.Point(12, 225);
            this.labelUpdate.Name = "labelUpdate";
            this.labelUpdate.Size = new System.Drawing.Size(911, 15);
            this.labelUpdate.TabIndex = 20;
            this.labelUpdate.Text = "Update / Edit scene";
            this.labelUpdate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label7
            // 
            this.label7.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(895, 63);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(32, 13);
            this.label7.TabIndex = 23;
            this.label7.Text = "msec";
            // 
            // numericMsecInvoke
            // 
            this.numericMsecInvoke.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.numericMsecInvoke.Location = new System.Drawing.Point(834, 59);
            this.numericMsecInvoke.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numericMsecInvoke.Name = "numericMsecInvoke";
            this.numericMsecInvoke.Size = new System.Drawing.Size(53, 20);
            this.numericMsecInvoke.TabIndex = 22;
            // 
            // label8
            // 
            this.label8.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(811, 62);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(19, 13);
            this.label8.TabIndex = 21;
            this.label8.Text = "for";
            // 
            // buttonRemove
            // 
            this.buttonRemove.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonRemove.Location = new System.Drawing.Point(697, 245);
            this.buttonRemove.Name = "buttonRemove";
            this.buttonRemove.Size = new System.Drawing.Size(112, 23);
            this.buttonRemove.TabIndex = 24;
            this.buttonRemove.Text = "SceneRemove(...)";
            this.buttonRemove.UseVisualStyleBackColor = true;
            this.buttonRemove.Click += new System.EventHandler(this.buttonRemove_Click);
            // 
            // checkBoxHiLight
            // 
            this.checkBoxHiLight.AutoSize = true;
            this.checkBoxHiLight.Location = new System.Drawing.Point(46, 249);
            this.checkBoxHiLight.Name = "checkBoxHiLight";
            this.checkBoxHiLight.Size = new System.Drawing.Size(60, 17);
            this.checkBoxHiLight.TabIndex = 26;
            this.checkBoxHiLight.Text = "Item ID";
            this.checkBoxHiLight.UseVisualStyleBackColor = true;
            this.checkBoxHiLight.CheckedChanged += new System.EventHandler(this.checkBoxHiLight_CheckedChanged);
            // 
            // mScenesControl
            // 
            this.mScenesControl.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.mScenesControl.Location = new System.Drawing.Point(12, 4);
            this.mScenesControl.Name = "mScenesControl";
            this.mScenesControl.Size = new System.Drawing.Size(915, 30);
            this.mScenesControl.TabIndex = 25;
            // 
            // FormMScene
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(931, 613);
            this.Controls.Add(this.checkBoxHiLight);
            this.Controls.Add(this.mScenesControl);
            this.Controls.Add(this.buttonRemove);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.numericMsecInvoke);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.labelUpdate);
            this.Controls.Add(this.buttonAdd);
            this.Controls.Add(this.labelAdd);
            this.Controls.Add(this.textBoxNewID);
            this.Controls.Add(this.textBoxAddXML);
            this.Controls.Add(this.buttonInvoke);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.comboParents);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.comboAttr);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.textBoxXML);
            this.Controls.Add(this.numericMsec);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.buttonSet);
            this.Controls.Add(this.comboItems);
            this.MinimumSize = new System.Drawing.Size(830, 500);
            this.Name = "FormMScene";
            this.Text = "MScene - configure MComposer";
            this.Load += new System.EventHandler(this.FormConfig_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormMScene_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.numericMsec)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericMsecInvoke)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox comboItems;
        private System.Windows.Forms.Button buttonSet;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown numericMsec;
        private System.Windows.Forms.TextBox textBoxXML;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox comboAttr;
        private System.Windows.Forms.Button buttonInvoke;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBoxAddXML;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox comboParents;
        private System.Windows.Forms.TextBox textBoxNewID;
        private System.Windows.Forms.Label labelAdd;
        private System.Windows.Forms.Button buttonAdd;
        private System.Windows.Forms.Label labelUpdate;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.NumericUpDown numericMsecInvoke;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button buttonRemove;
        private MScenesControl mScenesControl;
        private System.Windows.Forms.CheckBox checkBoxHiLight;
    }
}