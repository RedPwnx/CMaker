
namespace CMaker5.UI
{
    partial class Dashboard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Dashboard));
            this.guna2BorderlessForm1 = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.header = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2Button1 = new Guna.UI2.WinForms.Guna2Button();
            this.loginTitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.optionsGroup = new System.Windows.Forms.GroupBox();
            this.ROOTKITLabel = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.HIDDENLabel = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.STARTUPLabel = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.WDEXLabel = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.ROOTKITSwitch = new Guna.UI2.WinForms.Guna2ToggleSwitch();
            this.HIDDENSwitch = new Guna.UI2.WinForms.Guna2ToggleSwitch();
            this.STARTUPSwitch = new Guna.UI2.WinForms.Guna2ToggleSwitch();
            this.WDEXSwitch = new Guna.UI2.WinForms.Guna2ToggleSwitch();
            this.dropPathLabel = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.dropPathCombo = new Guna.UI2.WinForms.Guna2ComboBox();
            this.loadingProg = new Guna.UI2.WinForms.Guna2WinProgressIndicator();
            this.guna2DragControl1 = new Guna.UI2.WinForms.Guna2DragControl(this.components);
            this.guna2HtmlLabel1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2Button3 = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Button2 = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Button4 = new Guna.UI2.WinForms.Guna2Button();
            this.startBut = new Guna.UI2.WinForms.Guna2Button();
            this.addFilesBut = new Guna.UI2.WinForms.Guna2Button();
            this.header.SuspendLayout();
            this.optionsGroup.SuspendLayout();
            this.SuspendLayout();
            // 
            // guna2BorderlessForm1
            // 
            this.guna2BorderlessForm1.AnimateWindow = true;
            this.guna2BorderlessForm1.ContainerControl = this;
            this.guna2BorderlessForm1.DockIndicatorTransparencyValue = 0.6D;
            this.guna2BorderlessForm1.DragForm = false;
            this.guna2BorderlessForm1.ResizeForm = false;
            this.guna2BorderlessForm1.TransparentWhileDrag = true;
            // 
            // header
            // 
            this.header.BackColor = System.Drawing.Color.Transparent;
            this.header.BorderColor = System.Drawing.Color.White;
            this.header.BorderRadius = 10;
            this.header.Controls.Add(this.guna2Button1);
            this.header.Controls.Add(this.loginTitle);
            this.header.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.header.Location = new System.Drawing.Point(0, 0);
            this.header.Name = "header";
            this.header.Size = new System.Drawing.Size(370, 29);
            this.header.TabIndex = 3;
            // 
            // guna2Button1
            // 
            this.guna2Button1.Animated = true;
            this.guna2Button1.BackColor = System.Drawing.Color.Transparent;
            this.guna2Button1.BorderColor = System.Drawing.Color.White;
            this.guna2Button1.BorderRadius = 1;
            this.guna2Button1.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button1.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button1.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button1.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button1.FillColor = System.Drawing.Color.Empty;
            this.guna2Button1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.guna2Button1.ForeColor = System.Drawing.Color.White;
            this.guna2Button1.Image = global::CMaker5.Properties.Resources.exit;
            this.guna2Button1.Location = new System.Drawing.Point(342, 1);
            this.guna2Button1.Name = "guna2Button1";
            this.guna2Button1.Size = new System.Drawing.Size(25, 25);
            this.guna2Button1.TabIndex = 20;
            this.guna2Button1.Click += new System.EventHandler(this.guna2Button1_Click);
            // 
            // loginTitle
            // 
            this.loginTitle.BackColor = System.Drawing.Color.Transparent;
            this.loginTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.loginTitle.ForeColor = System.Drawing.Color.Silver;
            this.loginTitle.IsSelectionEnabled = false;
            this.loginTitle.Location = new System.Drawing.Point(3, 3);
            this.loginTitle.Name = "loginTitle";
            this.loginTitle.Size = new System.Drawing.Size(56, 22);
            this.loginTitle.TabIndex = 0;
            this.loginTitle.Text = "CMaker";
            // 
            // optionsGroup
            // 
            this.optionsGroup.Controls.Add(this.ROOTKITLabel);
            this.optionsGroup.Controls.Add(this.HIDDENLabel);
            this.optionsGroup.Controls.Add(this.STARTUPLabel);
            this.optionsGroup.Controls.Add(this.WDEXLabel);
            this.optionsGroup.Controls.Add(this.ROOTKITSwitch);
            this.optionsGroup.Controls.Add(this.HIDDENSwitch);
            this.optionsGroup.Controls.Add(this.STARTUPSwitch);
            this.optionsGroup.Controls.Add(this.WDEXSwitch);
            this.optionsGroup.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.optionsGroup.Location = new System.Drawing.Point(106, 30);
            this.optionsGroup.Name = "optionsGroup";
            this.optionsGroup.Size = new System.Drawing.Size(260, 97);
            this.optionsGroup.TabIndex = 9;
            this.optionsGroup.TabStop = false;
            this.optionsGroup.Text = "Options";
            // 
            // ROOTKITLabel
            // 
            this.ROOTKITLabel.BackColor = System.Drawing.Color.Transparent;
            this.ROOTKITLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.ROOTKITLabel.ForeColor = System.Drawing.Color.Silver;
            this.ROOTKITLabel.IsSelectionEnabled = false;
            this.ROOTKITLabel.Location = new System.Drawing.Point(49, 51);
            this.ROOTKITLabel.Name = "ROOTKITLabel";
            this.ROOTKITLabel.Size = new System.Drawing.Size(55, 17);
            this.ROOTKITLabel.TabIndex = 12;
            this.ROOTKITLabel.Text = "ROOTKIT";
            // 
            // HIDDENLabel
            // 
            this.HIDDENLabel.BackColor = System.Drawing.Color.Transparent;
            this.HIDDENLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.HIDDENLabel.ForeColor = System.Drawing.Color.Silver;
            this.HIDDENLabel.IsSelectionEnabled = false;
            this.HIDDENLabel.Location = new System.Drawing.Point(164, 54);
            this.HIDDENLabel.Name = "HIDDENLabel";
            this.HIDDENLabel.Size = new System.Drawing.Size(89, 17);
            this.HIDDENLabel.TabIndex = 12;
            this.HIDDENLabel.Text = "SUPER HIDDEN";
            // 
            // STARTUPLabel
            // 
            this.STARTUPLabel.BackColor = System.Drawing.Color.Transparent;
            this.STARTUPLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.STARTUPLabel.ForeColor = System.Drawing.Color.Silver;
            this.STARTUPLabel.IsSelectionEnabled = false;
            this.STARTUPLabel.Location = new System.Drawing.Point(164, 26);
            this.STARTUPLabel.Name = "STARTUPLabel";
            this.STARTUPLabel.Size = new System.Drawing.Size(56, 17);
            this.STARTUPLabel.TabIndex = 12;
            this.STARTUPLabel.Text = "STARTUP";
            // 
            // WDEXLabel
            // 
            this.WDEXLabel.BackColor = System.Drawing.Color.Transparent;
            this.WDEXLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.WDEXLabel.ForeColor = System.Drawing.Color.Silver;
            this.WDEXLabel.IsSelectionEnabled = false;
            this.WDEXLabel.Location = new System.Drawing.Point(49, 25);
            this.WDEXLabel.Name = "WDEXLabel";
            this.WDEXLabel.Size = new System.Drawing.Size(38, 17);
            this.WDEXLabel.TabIndex = 12;
            this.WDEXLabel.Text = "WDEX";
            // 
            // ROOTKITSwitch
            // 
            this.ROOTKITSwitch.Animated = true;
            this.ROOTKITSwitch.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.ROOTKITSwitch.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.ROOTKITSwitch.CheckedState.InnerBorderColor = System.Drawing.Color.White;
            this.ROOTKITSwitch.CheckedState.InnerColor = System.Drawing.Color.White;
            this.ROOTKITSwitch.Location = new System.Drawing.Point(6, 49);
            this.ROOTKITSwitch.Name = "ROOTKITSwitch";
            this.ROOTKITSwitch.Size = new System.Drawing.Size(38, 21);
            this.ROOTKITSwitch.TabIndex = 0;
            this.ROOTKITSwitch.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.ROOTKITSwitch.UncheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.ROOTKITSwitch.UncheckedState.InnerBorderColor = System.Drawing.Color.White;
            this.ROOTKITSwitch.UncheckedState.InnerColor = System.Drawing.Color.White;
            // 
            // HIDDENSwitch
            // 
            this.HIDDENSwitch.Animated = true;
            this.HIDDENSwitch.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.HIDDENSwitch.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.HIDDENSwitch.CheckedState.InnerBorderColor = System.Drawing.Color.White;
            this.HIDDENSwitch.CheckedState.InnerColor = System.Drawing.Color.White;
            this.HIDDENSwitch.Location = new System.Drawing.Point(120, 51);
            this.HIDDENSwitch.Name = "HIDDENSwitch";
            this.HIDDENSwitch.Size = new System.Drawing.Size(38, 21);
            this.HIDDENSwitch.TabIndex = 0;
            this.HIDDENSwitch.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.HIDDENSwitch.UncheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.HIDDENSwitch.UncheckedState.InnerBorderColor = System.Drawing.Color.White;
            this.HIDDENSwitch.UncheckedState.InnerColor = System.Drawing.Color.White;
            // 
            // STARTUPSwitch
            // 
            this.STARTUPSwitch.Animated = true;
            this.STARTUPSwitch.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.STARTUPSwitch.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.STARTUPSwitch.CheckedState.InnerBorderColor = System.Drawing.Color.White;
            this.STARTUPSwitch.CheckedState.InnerColor = System.Drawing.Color.White;
            this.STARTUPSwitch.Location = new System.Drawing.Point(120, 23);
            this.STARTUPSwitch.Name = "STARTUPSwitch";
            this.STARTUPSwitch.Size = new System.Drawing.Size(38, 21);
            this.STARTUPSwitch.TabIndex = 0;
            this.STARTUPSwitch.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.STARTUPSwitch.UncheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.STARTUPSwitch.UncheckedState.InnerBorderColor = System.Drawing.Color.White;
            this.STARTUPSwitch.UncheckedState.InnerColor = System.Drawing.Color.White;
            // 
            // WDEXSwitch
            // 
            this.WDEXSwitch.Animated = true;
            this.WDEXSwitch.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.WDEXSwitch.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.WDEXSwitch.CheckedState.InnerBorderColor = System.Drawing.Color.White;
            this.WDEXSwitch.CheckedState.InnerColor = System.Drawing.Color.White;
            this.WDEXSwitch.Location = new System.Drawing.Point(6, 22);
            this.WDEXSwitch.Name = "WDEXSwitch";
            this.WDEXSwitch.Size = new System.Drawing.Size(38, 21);
            this.WDEXSwitch.TabIndex = 0;
            this.WDEXSwitch.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.WDEXSwitch.UncheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.WDEXSwitch.UncheckedState.InnerBorderColor = System.Drawing.Color.White;
            this.WDEXSwitch.UncheckedState.InnerColor = System.Drawing.Color.White;
            // 
            // dropPathLabel
            // 
            this.dropPathLabel.BackColor = System.Drawing.Color.Transparent;
            this.dropPathLabel.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.dropPathLabel.ForeColor = System.Drawing.Color.Silver;
            this.dropPathLabel.IsSelectionEnabled = false;
            this.dropPathLabel.Location = new System.Drawing.Point(6, 138);
            this.dropPathLabel.Name = "dropPathLabel";
            this.dropPathLabel.Size = new System.Drawing.Size(56, 15);
            this.dropPathLabel.TabIndex = 11;
            this.dropPathLabel.Text = "Drop Path";
            // 
            // dropPathCombo
            // 
            this.dropPathCombo.BackColor = System.Drawing.Color.Transparent;
            this.dropPathCombo.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.dropPathCombo.BorderThickness = 0;
            this.dropPathCombo.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.dropPathCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.dropPathCombo.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.dropPathCombo.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.dropPathCombo.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.dropPathCombo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dropPathCombo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.dropPathCombo.ItemHeight = 30;
            this.dropPathCombo.Items.AddRange(new object[] {
            "AppData",
            "HomeDriver",
            "HomePath",
            "LocalAppdata",
            "Public",
            "Temp",
            "Tmp",
            "Userprofile"});
            this.dropPathCombo.Location = new System.Drawing.Point(6, 159);
            this.dropPathCombo.Name = "dropPathCombo";
            this.dropPathCombo.Size = new System.Drawing.Size(150, 36);
            this.dropPathCombo.StartIndex = 0;
            this.dropPathCombo.TabIndex = 12;
            // 
            // loadingProg
            // 
            this.loadingProg.AutoStart = true;
            this.loadingProg.Location = new System.Drawing.Point(23, 50);
            this.loadingProg.Name = "loadingProg";
            this.loadingProg.ProgressColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.loadingProg.Size = new System.Drawing.Size(61, 65);
            this.loadingProg.TabIndex = 13;
            this.loadingProg.Visible = false;
            // 
            // guna2DragControl1
            // 
            this.guna2DragControl1.DockIndicatorTransparencyValue = 0.6D;
            this.guna2DragControl1.DragStartTransparencyValue = 1D;
            this.guna2DragControl1.TargetControl = this.header;
            this.guna2DragControl1.TransparentWhileDrag = false;
            // 
            // guna2HtmlLabel1
            // 
            this.guna2HtmlLabel1.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel1.ForeColor = System.Drawing.Color.Silver;
            this.guna2HtmlLabel1.IsSelectionEnabled = false;
            this.guna2HtmlLabel1.Location = new System.Drawing.Point(249, 187);
            this.guna2HtmlLabel1.Name = "guna2HtmlLabel1";
            this.guna2HtmlLabel1.Size = new System.Drawing.Size(102, 17);
            this.guna2HtmlLabel1.TabIndex = 16;
            this.guna2HtmlLabel1.Text = "Author: RedPwnX";
            // 
            // guna2Button3
            // 
            this.guna2Button3.Animated = true;
            this.guna2Button3.BackColor = System.Drawing.Color.Transparent;
            this.guna2Button3.BorderColor = System.Drawing.Color.White;
            this.guna2Button3.BorderRadius = 1;
            this.guna2Button3.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button3.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button3.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button3.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button3.FillColor = System.Drawing.Color.Empty;
            this.guna2Button3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.guna2Button3.ForeColor = System.Drawing.Color.White;
            this.guna2Button3.Image = global::CMaker5.Properties.Resources.telegram;
            this.guna2Button3.Location = new System.Drawing.Point(249, 159);
            this.guna2Button3.Name = "guna2Button3";
            this.guna2Button3.Size = new System.Drawing.Size(30, 30);
            this.guna2Button3.TabIndex = 20;
            this.guna2Button3.Click += new System.EventHandler(this.guna2Button3_Click_1);
            // 
            // guna2Button2
            // 
            this.guna2Button2.Animated = true;
            this.guna2Button2.BackColor = System.Drawing.Color.Transparent;
            this.guna2Button2.BorderColor = System.Drawing.Color.White;
            this.guna2Button2.BorderRadius = 1;
            this.guna2Button2.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button2.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button2.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button2.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button2.FillColor = System.Drawing.Color.Empty;
            this.guna2Button2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.guna2Button2.ForeColor = System.Drawing.Color.White;
            this.guna2Button2.Image = global::CMaker5.Properties.Resources.github;
            this.guna2Button2.Location = new System.Drawing.Point(285, 159);
            this.guna2Button2.Name = "guna2Button2";
            this.guna2Button2.Size = new System.Drawing.Size(30, 30);
            this.guna2Button2.TabIndex = 18;
            this.guna2Button2.Click += new System.EventHandler(this.guna2Button2_Click);
            // 
            // guna2Button4
            // 
            this.guna2Button4.Animated = true;
            this.guna2Button4.BackColor = System.Drawing.Color.Transparent;
            this.guna2Button4.BorderColor = System.Drawing.Color.White;
            this.guna2Button4.BorderRadius = 1;
            this.guna2Button4.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button4.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button4.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button4.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button4.FillColor = System.Drawing.Color.Empty;
            this.guna2Button4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.guna2Button4.ForeColor = System.Drawing.Color.White;
            this.guna2Button4.Image = global::CMaker5.Properties.Resources.discord;
            this.guna2Button4.Location = new System.Drawing.Point(321, 159);
            this.guna2Button4.Name = "guna2Button4";
            this.guna2Button4.Size = new System.Drawing.Size(30, 30);
            this.guna2Button4.TabIndex = 19;
            this.guna2Button4.Click += new System.EventHandler(this.guna2Button4_Click);
            // 
            // startBut
            // 
            this.startBut.Animated = true;
            this.startBut.BorderColor = System.Drawing.Color.White;
            this.startBut.BorderRadius = 1;
            this.startBut.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.startBut.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.startBut.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.startBut.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.startBut.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.startBut.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.startBut.ForeColor = System.Drawing.Color.White;
            this.startBut.Image = global::CMaker5.Properties.Resources.start;
            this.startBut.Location = new System.Drawing.Point(3, 89);
            this.startBut.Name = "startBut";
            this.startBut.Size = new System.Drawing.Size(96, 38);
            this.startBut.TabIndex = 8;
            this.startBut.Text = "Build";
            this.startBut.Click += new System.EventHandler(this.startBut_Click);
            // 
            // addFilesBut
            // 
            this.addFilesBut.Animated = true;
            this.addFilesBut.BorderColor = System.Drawing.Color.White;
            this.addFilesBut.BorderRadius = 1;
            this.addFilesBut.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.addFilesBut.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.addFilesBut.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.addFilesBut.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.addFilesBut.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.addFilesBut.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.addFilesBut.ForeColor = System.Drawing.Color.White;
            this.addFilesBut.Image = global::CMaker5.Properties.Resources.upload;
            this.addFilesBut.Location = new System.Drawing.Point(3, 35);
            this.addFilesBut.Name = "addFilesBut";
            this.addFilesBut.Size = new System.Drawing.Size(96, 38);
            this.addFilesBut.TabIndex = 8;
            this.addFilesBut.Text = "Add Files";
            this.addFilesBut.Click += new System.EventHandler(this.addFilesBut_Click);
            // 
            // Dashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.ClientSize = new System.Drawing.Size(370, 206);
            this.Controls.Add(this.guna2Button3);
            this.Controls.Add(this.guna2Button2);
            this.Controls.Add(this.guna2Button4);
            this.Controls.Add(this.guna2HtmlLabel1);
            this.Controls.Add(this.loadingProg);
            this.Controls.Add(this.dropPathCombo);
            this.Controls.Add(this.dropPathLabel);
            this.Controls.Add(this.optionsGroup);
            this.Controls.Add(this.startBut);
            this.Controls.Add(this.addFilesBut);
            this.Controls.Add(this.header);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Dashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Dashboard";
            this.header.ResumeLayout(false);
            this.header.PerformLayout();
            this.optionsGroup.ResumeLayout(false);
            this.optionsGroup.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2BorderlessForm guna2BorderlessForm1;
        private Guna.UI2.WinForms.Guna2Panel header;
        private Guna.UI2.WinForms.Guna2HtmlLabel loginTitle;
        private Guna.UI2.WinForms.Guna2Button startBut;
        private Guna.UI2.WinForms.Guna2Button addFilesBut;
        private System.Windows.Forms.GroupBox optionsGroup;
        private Guna.UI2.WinForms.Guna2HtmlLabel dropPathLabel;
        private Guna.UI2.WinForms.Guna2ComboBox dropPathCombo;
        private Guna.UI2.WinForms.Guna2HtmlLabel ROOTKITLabel;
        private Guna.UI2.WinForms.Guna2HtmlLabel STARTUPLabel;
        private Guna.UI2.WinForms.Guna2HtmlLabel WDEXLabel;
        private Guna.UI2.WinForms.Guna2ToggleSwitch ROOTKITSwitch;
        private Guna.UI2.WinForms.Guna2ToggleSwitch STARTUPSwitch;
        private Guna.UI2.WinForms.Guna2ToggleSwitch WDEXSwitch;
        private Guna.UI2.WinForms.Guna2HtmlLabel HIDDENLabel;
        private Guna.UI2.WinForms.Guna2ToggleSwitch HIDDENSwitch;
        private Guna.UI2.WinForms.Guna2WinProgressIndicator loadingProg;
        private Guna.UI2.WinForms.Guna2DragControl guna2DragControl1;
        private Guna.UI2.WinForms.Guna2Button guna2Button2;
        private Guna.UI2.WinForms.Guna2Button guna2Button4;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel1;
        private Guna.UI2.WinForms.Guna2Button guna2Button1;
        private Guna.UI2.WinForms.Guna2Button guna2Button3;
    }
}