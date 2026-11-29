namespace Terminal
{
    partial class MainForm
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
			this.components = new System.ComponentModel.Container();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
			this._PortBox = new System.Windows.Forms.GroupBox();
			this._PortDisconnect = new System.Windows.Forms.Button();
			this._StopBits = new System.Windows.Forms.ComboBox();
			this._PortConnect = new System.Windows.Forms.Button();
			this._StopBitsDesc = new System.Windows.Forms.Label();
			this._PortsUpdate = new System.Windows.Forms.Button();
			this._Parity = new System.Windows.Forms.ComboBox();
			this._PortName = new System.Windows.Forms.ComboBox();
			this._ParityDesc = new System.Windows.Forms.Label();
			this._DataBits = new System.Windows.Forms.ComboBox();
			this._DataBitsDesc = new System.Windows.Forms.Label();
			this._Baudrate = new System.Windows.Forms.ComboBox();
			this._BaudrateDesc = new System.Windows.Forms.Label();
			this._SettingsBox = new System.Windows.Forms.GroupBox();
			this._ViewAutoScroll = new System.Windows.Forms.CheckBox();
			this._ViewModeHex = new System.Windows.Forms.RadioButton();
			this._ViewModeText = new System.Windows.Forms.RadioButton();
			this._SendBox = new System.Windows.Forms.GroupBox();
			this._SendText = new System.Windows.Forms.TextBox();
			this._SendTextMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
			this._SendTextMenuCopy = new System.Windows.Forms.ToolStripMenuItem();
			this._SendTextMenuCut = new System.Windows.Forms.ToolStripMenuItem();
			this._SendTextMenuPaste = new System.Windows.Forms.ToolStripMenuItem();
			this._SendTextMenuReplace = new System.Windows.Forms.ToolStripMenuItem();
			this._SendTextMenuAutoClear = new System.Windows.Forms.ToolStripMenuItem();
			this._SendTextMenuSaveHistory = new System.Windows.Forms.ToolStripMenuItem();
			this._SendTextMenuAddCrc16 = new System.Windows.Forms.ToolStripMenuItem();
			this._SendButton = new System.Windows.Forms.Button();
			this._SerialPort = new System.IO.Ports.SerialPort(this.components);
			this._EncodingBox = new System.Windows.Forms.GroupBox();
			this._Encoding = new System.Windows.Forms.ComboBox();
			this._TextModePlain = new System.Windows.Forms.RadioButton();
			this._TextModeBadges = new System.Windows.Forms.RadioButton();
			this._TextModeEscape = new System.Windows.Forms.RadioButton();
			this._HexView = new Terminal.HexView();
			this._TextView = new Terminal.TextView();
			this._PortBox.SuspendLayout();
			this._SettingsBox.SuspendLayout();
			this._SendBox.SuspendLayout();
			this._SendTextMenu.SuspendLayout();
			this._EncodingBox.SuspendLayout();
			this.SuspendLayout();
			// 
			// _PortBox
			// 
			this._PortBox.Controls.Add(this._PortDisconnect);
			this._PortBox.Controls.Add(this._StopBits);
			this._PortBox.Controls.Add(this._PortConnect);
			this._PortBox.Controls.Add(this._StopBitsDesc);
			this._PortBox.Controls.Add(this._PortsUpdate);
			this._PortBox.Controls.Add(this._Parity);
			this._PortBox.Controls.Add(this._PortName);
			this._PortBox.Controls.Add(this._ParityDesc);
			this._PortBox.Controls.Add(this._DataBits);
			this._PortBox.Controls.Add(this._DataBitsDesc);
			this._PortBox.Controls.Add(this._Baudrate);
			this._PortBox.Controls.Add(this._BaudrateDesc);
			this._PortBox.Location = new System.Drawing.Point(5, 3);
			this._PortBox.Name = "_PortBox";
			this._PortBox.Size = new System.Drawing.Size(109, 231);
			this._PortBox.TabIndex = 0;
			this._PortBox.TabStop = false;
			this._PortBox.Text = "Port";
			// 
			// _PortDisconnect
			// 
			this._PortDisconnect.Enabled = false;
			this._PortDisconnect.Image = global::Terminal.Properties.Resources.disconnect;
			this._PortDisconnect.Location = new System.Drawing.Point(56, 201);
			this._PortDisconnect.Name = "_PortDisconnect";
			this._PortDisconnect.Size = new System.Drawing.Size(47, 23);
			this._PortDisconnect.TabIndex = 5;
			this._PortDisconnect.UseVisualStyleBackColor = true;
			this._PortDisconnect.Click += new System.EventHandler(this.PortDisconnectClick);
			// 
			// _StopBits
			// 
			this._StopBits.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this._StopBits.FormattingEnabled = true;
			this._StopBits.Items.AddRange(new object[] {
            "None",
            "1 bit",
            "2 bits",
            "1.5 bit"});
			this._StopBits.Location = new System.Drawing.Point(6, 144);
			this._StopBits.Name = "_StopBits";
			this._StopBits.Size = new System.Drawing.Size(96, 21);
			this._StopBits.TabIndex = 7;
			// 
			// _PortConnect
			// 
			this._PortConnect.Image = global::Terminal.Properties.Resources.connect;
			this._PortConnect.Location = new System.Drawing.Point(5, 201);
			this._PortConnect.Name = "_PortConnect";
			this._PortConnect.Size = new System.Drawing.Size(47, 23);
			this._PortConnect.TabIndex = 4;
			this._PortConnect.UseVisualStyleBackColor = true;
			this._PortConnect.Click += new System.EventHandler(this.PortConnectClick);
			// 
			// _StopBitsDesc
			// 
			this._StopBitsDesc.AutoSize = true;
			this._StopBitsDesc.Location = new System.Drawing.Point(3, 130);
			this._StopBitsDesc.Name = "_StopBitsDesc";
			this._StopBitsDesc.Size = new System.Drawing.Size(52, 13);
			this._StopBitsDesc.TabIndex = 6;
			this._StopBitsDesc.Text = "Stop Bits:";
			// 
			// _PortsUpdate
			// 
			this._PortsUpdate.Image = global::Terminal.Properties.Resources.refresh;
			this._PortsUpdate.Location = new System.Drawing.Point(79, 172);
			this._PortsUpdate.Name = "_PortsUpdate";
			this._PortsUpdate.Size = new System.Drawing.Size(24, 23);
			this._PortsUpdate.TabIndex = 2;
			this._PortsUpdate.UseVisualStyleBackColor = true;
			this._PortsUpdate.Click += new System.EventHandler(this.PortsUpdateClick);
			// 
			// _Parity
			// 
			this._Parity.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this._Parity.FormattingEnabled = true;
			this._Parity.Items.AddRange(new object[] {
            "None",
            "Odd",
            "Even",
            "Mark",
            "Space"});
			this._Parity.Location = new System.Drawing.Point(6, 106);
			this._Parity.Name = "_Parity";
			this._Parity.Size = new System.Drawing.Size(96, 21);
			this._Parity.TabIndex = 5;
			// 
			// _PortName
			// 
			this._PortName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this._PortName.FormattingEnabled = true;
			this._PortName.Location = new System.Drawing.Point(6, 173);
			this._PortName.Name = "_PortName";
			this._PortName.Size = new System.Drawing.Size(72, 21);
			this._PortName.TabIndex = 3;
			this._PortName.SelectedIndexChanged += new System.EventHandler(this.PortNameSelectedIndexChanged);
			// 
			// _ParityDesc
			// 
			this._ParityDesc.AutoSize = true;
			this._ParityDesc.Location = new System.Drawing.Point(3, 92);
			this._ParityDesc.Name = "_ParityDesc";
			this._ParityDesc.Size = new System.Drawing.Size(36, 13);
			this._ParityDesc.TabIndex = 4;
			this._ParityDesc.Text = "Parity:";
			// 
			// _DataBits
			// 
			this._DataBits.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this._DataBits.FormattingEnabled = true;
			this._DataBits.Items.AddRange(new object[] {
            "5 bits",
            "6 bits",
            "7 bits",
            "8 bits (byte)"});
			this._DataBits.Location = new System.Drawing.Point(6, 68);
			this._DataBits.Name = "_DataBits";
			this._DataBits.Size = new System.Drawing.Size(96, 21);
			this._DataBits.TabIndex = 3;
			// 
			// _DataBitsDesc
			// 
			this._DataBitsDesc.AutoSize = true;
			this._DataBitsDesc.Location = new System.Drawing.Point(3, 54);
			this._DataBitsDesc.Name = "_DataBitsDesc";
			this._DataBitsDesc.Size = new System.Drawing.Size(53, 13);
			this._DataBitsDesc.TabIndex = 2;
			this._DataBitsDesc.Text = "Data Bits:";
			// 
			// _Baudrate
			// 
			this._Baudrate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this._Baudrate.FormattingEnabled = true;
			this._Baudrate.Location = new System.Drawing.Point(6, 30);
			this._Baudrate.Name = "_Baudrate";
			this._Baudrate.Size = new System.Drawing.Size(96, 21);
			this._Baudrate.TabIndex = 1;
			// 
			// _BaudrateDesc
			// 
			this._BaudrateDesc.AutoSize = true;
			this._BaudrateDesc.Location = new System.Drawing.Point(3, 16);
			this._BaudrateDesc.Name = "_BaudrateDesc";
			this._BaudrateDesc.Size = new System.Drawing.Size(53, 13);
			this._BaudrateDesc.TabIndex = 0;
			this._BaudrateDesc.Text = "Baudrate:";
			// 
			// _SettingsBox
			// 
			this._SettingsBox.Controls.Add(this._ViewAutoScroll);
			this._SettingsBox.Controls.Add(this._ViewModeHex);
			this._SettingsBox.Controls.Add(this._ViewModeText);
			this._SettingsBox.Location = new System.Drawing.Point(5, 235);
			this._SettingsBox.Name = "_SettingsBox";
			this._SettingsBox.Size = new System.Drawing.Size(109, 61);
			this._SettingsBox.TabIndex = 1;
			this._SettingsBox.TabStop = false;
			this._SettingsBox.Text = "Settings";
			// 
			// _ViewAutoScroll
			// 
			this._ViewAutoScroll.AutoSize = true;
			this._ViewAutoScroll.Location = new System.Drawing.Point(6, 39);
			this._ViewAutoScroll.Name = "_ViewAutoScroll";
			this._ViewAutoScroll.Size = new System.Drawing.Size(77, 17);
			this._ViewAutoScroll.TabIndex = 2;
			this._ViewAutoScroll.Text = "Auto Scroll";
			this._ViewAutoScroll.UseVisualStyleBackColor = true;
			this._ViewAutoScroll.CheckedChanged += new System.EventHandler(this.ViewAutoScrollCheckedChanged);
			// 
			// _ViewModeHex
			// 
			this._ViewModeHex.AutoSize = true;
			this._ViewModeHex.Location = new System.Drawing.Point(56, 16);
			this._ViewModeHex.Name = "_ViewModeHex";
			this._ViewModeHex.Size = new System.Drawing.Size(44, 17);
			this._ViewModeHex.TabIndex = 1;
			this._ViewModeHex.TabStop = true;
			this._ViewModeHex.Text = "Hex";
			this._ViewModeHex.UseVisualStyleBackColor = true;
			this._ViewModeHex.CheckedChanged += new System.EventHandler(this.ViewModeCheckedChanged);
			// 
			// _ViewModeText
			// 
			this._ViewModeText.AutoSize = true;
			this._ViewModeText.Location = new System.Drawing.Point(6, 16);
			this._ViewModeText.Name = "_ViewModeText";
			this._ViewModeText.Size = new System.Drawing.Size(46, 17);
			this._ViewModeText.TabIndex = 0;
			this._ViewModeText.TabStop = true;
			this._ViewModeText.Text = "Text";
			this._ViewModeText.UseVisualStyleBackColor = true;
			this._ViewModeText.CheckedChanged += new System.EventHandler(this.ViewModeCheckedChanged);
			// 
			// _SendBox
			// 
			this._SendBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this._SendBox.Controls.Add(this._SendText);
			this._SendBox.Controls.Add(this._SendButton);
			this._SendBox.Location = new System.Drawing.Point(5, 404);
			this._SendBox.Name = "_SendBox";
			this._SendBox.Size = new System.Drawing.Size(551, 42);
			this._SendBox.TabIndex = 3;
			this._SendBox.TabStop = false;
			this._SendBox.Text = "Send";
			// 
			// _SendText
			// 
			this._SendText.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this._SendText.ContextMenuStrip = this._SendTextMenu;
			this._SendText.Location = new System.Drawing.Point(8, 15);
			this._SendText.MaxLength = 32768;
			this._SendText.Name = "_SendText";
			this._SendText.Size = new System.Drawing.Size(476, 20);
			this._SendText.TabIndex = 4;
			this._SendText.TextChanged += new System.EventHandler(this.SendTextTextChanged);
			this._SendText.KeyDown += new System.Windows.Forms.KeyEventHandler(this.SendTextKeyDown);
			this._SendText.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.SendTextKeyPress);
			// 
			// _SendTextMenu
			// 
			this._SendTextMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this._SendTextMenuCopy,
            this._SendTextMenuCut,
            this._SendTextMenuPaste,
            this._SendTextMenuReplace,
            this._SendTextMenuAutoClear,
            this._SendTextMenuSaveHistory,
            this._SendTextMenuAddCrc16});
			this._SendTextMenu.Name = "SendTextContextMenu";
			this._SendTextMenu.Size = new System.Drawing.Size(167, 158);
			this._SendTextMenu.Opening += new System.ComponentModel.CancelEventHandler(this.SendTextMenuOpening);
			// 
			// _SendTextMenuCopy
			// 
			this._SendTextMenuCopy.Image = global::Terminal.Properties.Resources.copy;
			this._SendTextMenuCopy.Name = "_SendTextMenuCopy";
			this._SendTextMenuCopy.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.C)));
			this._SendTextMenuCopy.Size = new System.Drawing.Size(166, 22);
			this._SendTextMenuCopy.Text = "Copy";
			this._SendTextMenuCopy.Click += new System.EventHandler(this.SendTextMenuCopyClick);
			// 
			// _SendTextMenuCut
			// 
			this._SendTextMenuCut.Image = global::Terminal.Properties.Resources.cut;
			this._SendTextMenuCut.Name = "_SendTextMenuCut";
			this._SendTextMenuCut.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.X)));
			this._SendTextMenuCut.Size = new System.Drawing.Size(166, 22);
			this._SendTextMenuCut.Text = "Cut";
			this._SendTextMenuCut.Click += new System.EventHandler(this.SendTextMenuCutClick);
			// 
			// _SendTextMenuPaste
			// 
			this._SendTextMenuPaste.Image = global::Terminal.Properties.Resources.paste;
			this._SendTextMenuPaste.Name = "_SendTextMenuPaste";
			this._SendTextMenuPaste.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.V)));
			this._SendTextMenuPaste.Size = new System.Drawing.Size(166, 22);
			this._SendTextMenuPaste.Text = "Paste";
			this._SendTextMenuPaste.Click += new System.EventHandler(this.SendTextMenuPasteClick);
			// 
			// _SendTextMenuReplace
			// 
			this._SendTextMenuReplace.Name = "_SendTextMenuReplace";
			this._SendTextMenuReplace.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.H)));
			this._SendTextMenuReplace.Size = new System.Drawing.Size(166, 22);
			this._SendTextMenuReplace.Text = "Replace";
			this._SendTextMenuReplace.Click += new System.EventHandler(this.SendTextMenuReplaceClick);
			// 
			// _SendTextMenuAutoClear
			// 
			this._SendTextMenuAutoClear.CheckOnClick = true;
			this._SendTextMenuAutoClear.Name = "_SendTextMenuAutoClear";
			this._SendTextMenuAutoClear.Size = new System.Drawing.Size(166, 22);
			this._SendTextMenuAutoClear.Text = "Auto Clear";
			// 
			// _SendTextMenuSaveHistory
			// 
			this._SendTextMenuSaveHistory.CheckOnClick = true;
			this._SendTextMenuSaveHistory.Name = "_SendTextMenuSaveHistory";
			this._SendTextMenuSaveHistory.Size = new System.Drawing.Size(166, 22);
			this._SendTextMenuSaveHistory.Text = "Save History";
			// 
			// _SendTextMenuAddCrc16
			// 
			this._SendTextMenuAddCrc16.CheckOnClick = true;
			this._SendTextMenuAddCrc16.Name = "_SendTextMenuAddCrc16";
			this._SendTextMenuAddCrc16.Size = new System.Drawing.Size(166, 22);
			this._SendTextMenuAddCrc16.Text = "Add CRC16";
			// 
			// _SendButton
			// 
			this._SendButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this._SendButton.Enabled = false;
			this._SendButton.Location = new System.Drawing.Point(486, 14);
			this._SendButton.Name = "_SendButton";
			this._SendButton.Size = new System.Drawing.Size(60, 22);
			this._SendButton.TabIndex = 2;
			this._SendButton.Text = "Send";
			this._SendButton.UseVisualStyleBackColor = true;
			this._SendButton.Click += new System.EventHandler(this.SendButtonClick);
			// 
			// _SerialPort
			// 
			this._SerialPort.DataReceived += new System.IO.Ports.SerialDataReceivedEventHandler(this.SerialPortDataReceived);
			// 
			// _EncodingBox
			// 
			this._EncodingBox.Controls.Add(this._Encoding);
			this._EncodingBox.Controls.Add(this._TextModePlain);
			this._EncodingBox.Controls.Add(this._TextModeBadges);
			this._EncodingBox.Controls.Add(this._TextModeEscape);
			this._EncodingBox.Location = new System.Drawing.Point(5, 297);
			this._EncodingBox.Name = "_EncodingBox";
			this._EncodingBox.Size = new System.Drawing.Size(109, 105);
			this._EncodingBox.TabIndex = 4;
			this._EncodingBox.TabStop = false;
			this._EncodingBox.Text = "Encoding";
			// 
			// _Encoding
			// 
			this._Encoding.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this._Encoding.FormattingEnabled = true;
			this._Encoding.Location = new System.Drawing.Point(6, 19);
			this._Encoding.Name = "_Encoding";
			this._Encoding.Size = new System.Drawing.Size(96, 21);
			this._Encoding.TabIndex = 4;
			this._Encoding.SelectedIndexChanged += new System.EventHandler(this.EncodingSelectedIndexChanged);
			// 
			// _TextModePlain
			// 
			this._TextModePlain.Location = new System.Drawing.Point(10, 45);
			this._TextModePlain.Name = "_TextModePlain";
			this._TextModePlain.Size = new System.Drawing.Size(70, 18);
			this._TextModePlain.TabIndex = 2;
			this._TextModePlain.Text = "Plain";
			this._TextModePlain.UseVisualStyleBackColor = true;
			this._TextModePlain.CheckedChanged += new System.EventHandler(this.TextModeCheckedChanged);
			// 
			// _TextModeBadges
			// 
			this._TextModeBadges.Location = new System.Drawing.Point(10, 63);
			this._TextModeBadges.Name = "_TextModeBadges";
			this._TextModeBadges.Size = new System.Drawing.Size(70, 18);
			this._TextModeBadges.TabIndex = 2;
			this._TextModeBadges.Text = "Badges";
			this._TextModeBadges.UseVisualStyleBackColor = true;
			this._TextModeBadges.CheckedChanged += new System.EventHandler(this.TextModeCheckedChanged);
			// 
			// _TextModeEscape
			// 
			this._TextModeEscape.Location = new System.Drawing.Point(10, 81);
			this._TextModeEscape.Name = "_TextModeEscape";
			this._TextModeEscape.Size = new System.Drawing.Size(70, 18);
			this._TextModeEscape.TabIndex = 2;
			this._TextModeEscape.Text = "Escape";
			this._TextModeEscape.UseVisualStyleBackColor = true;
			this._TextModeEscape.CheckedChanged += new System.EventHandler(this.TextModeCheckedChanged);
			// 
			// _HexView
			// 
			this._HexView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this._HexView.AutoScroll = false;
			this._HexView.BackColor = System.Drawing.Color.White;
			this._HexView.Columns = 16;
			this._HexView.ColumnsAutoSize = true;
			this._HexView.Encoding = ((System.Text.Encoding)(resources.GetObject("_HexView.Encoding")));
			this._HexView.Font = new System.Drawing.Font("Consolas", 10F);
			this._HexView.Location = new System.Drawing.Point(120, 9);
			this._HexView.Name = "_HexView";
			this._HexView.RxColor = System.Drawing.Color.Green;
			this._HexView.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			this._HexView.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			this._HexView.Size = new System.Drawing.Size(436, 392);
			this._HexView.TabIndex = 1;
			this._HexView.Text = "hexView1";
			this._HexView.TxColor = System.Drawing.Color.Red;
			this._HexView.Visible = false;
			// 
			// _TextView
			// 
			this._TextView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this._TextView.AutoScroll = false;
			this._TextView.BadgeBackColor = System.Drawing.Color.LightGray;
			this._TextView.BadgeForeColor = System.Drawing.Color.White;
			this._TextView.Location = new System.Drawing.Point(120, 9);
			this._TextView.Name = "_TextView";
			this._TextView.RxColor = System.Drawing.Color.Green;
			this._TextView.Size = new System.Drawing.Size(436, 392);
			this._TextView.TabIndex = 0;
			this._TextView.Text = "textView1";
			this._TextView.TxColor = System.Drawing.Color.Red;
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(562, 450);
			this.Controls.Add(this._HexView);
			this.Controls.Add(this._TextView);
			this.Controls.Add(this._EncodingBox);
			this.Controls.Add(this._SendBox);
			this.Controls.Add(this._SettingsBox);
			this.Controls.Add(this._PortBox);
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.MinimumSize = new System.Drawing.Size(578, 489);
			this.Name = "MainForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Terminal";
			this._PortBox.ResumeLayout(false);
			this._PortBox.PerformLayout();
			this._SettingsBox.ResumeLayout(false);
			this._SettingsBox.PerformLayout();
			this._SendBox.ResumeLayout(false);
			this._SendBox.PerformLayout();
			this._SendTextMenu.ResumeLayout(false);
			this._EncodingBox.ResumeLayout(false);
			this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox _PortBox;
        private System.Windows.Forms.GroupBox _SettingsBox;
        private System.Windows.Forms.ComboBox _StopBits;
        private System.Windows.Forms.Label _StopBitsDesc;
        private System.Windows.Forms.ComboBox _Parity;
        private System.Windows.Forms.Label _ParityDesc;
        private System.Windows.Forms.ComboBox _DataBits;
        private System.Windows.Forms.Label _DataBitsDesc;
        private System.Windows.Forms.ComboBox _Baudrate;
        private System.Windows.Forms.Label _BaudrateDesc;
        private System.Windows.Forms.ComboBox _PortName;
        private System.Windows.Forms.Button _PortDisconnect;
        private System.Windows.Forms.Button _PortConnect;
        private System.Windows.Forms.Button _PortsUpdate;
        private System.Windows.Forms.GroupBox _SendBox;
        private System.Windows.Forms.TextBox _SendText;
        private System.Windows.Forms.Button _SendButton;
        private System.IO.Ports.SerialPort _SerialPort;
        private System.Windows.Forms.ContextMenuStrip _SendTextMenu;
        private System.Windows.Forms.ToolStripMenuItem _SendTextMenuCopy;
        private System.Windows.Forms.ToolStripMenuItem _SendTextMenuPaste;
        private System.Windows.Forms.GroupBox _EncodingBox;
        private System.Windows.Forms.ComboBox _Encoding;
        private System.Windows.Forms.RadioButton _TextModePlain;
        private System.Windows.Forms.RadioButton _TextModeBadges;
        private System.Windows.Forms.RadioButton _TextModeEscape;
		private System.Windows.Forms.ToolStripMenuItem _SendTextMenuCut;
		private TextView _TextView;
		private HexView _HexView;
		private System.Windows.Forms.CheckBox _ViewAutoScroll;
		private System.Windows.Forms.RadioButton _ViewModeHex;
		private System.Windows.Forms.RadioButton _ViewModeText;
		private System.Windows.Forms.ToolStripMenuItem _SendTextMenuAutoClear;
		private System.Windows.Forms.ToolStripMenuItem _SendTextMenuSaveHistory;
		private System.Windows.Forms.ToolStripMenuItem _SendTextMenuAddCrc16;
		private System.Windows.Forms.ToolStripMenuItem _SendTextMenuReplace;
	}
}

