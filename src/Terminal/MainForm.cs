using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Text;
using System.Windows.Forms;


namespace Terminal
{
	public partial class MainForm : Form
	{
		#region Fields
		private AppConfig       _Config;
		private TextDataParser  _TextDataParser;
		private PipeServer      _PipeCommandServer;
		private bool            _CommandCloseExecuted = false;
		private List<string>    _SendHistory;
		private int             _HistoryIndex         = -1;
		private string          _SendHistoryTemp      = String.Empty;
		private bool            _SendHistoryLock      = false;
		#endregion
		
		#region Override
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			
			_Encoding.Items.Add(new EncodingProvider(Encoding.Default,           "ANSI"));
			_Encoding.Items.Add(new EncodingProvider(Encoding.ASCII,             "ASCII"));
			_Encoding.Items.Add(new EncodingProvider(Encoding.UTF8,              "UTF-8"));
			_Encoding.Items.Add(new EncodingProvider(Encoding.GetEncoding(1251), "CP-1251"));
			
			_TextModePlain.Tag  = Terminal.TextDisplayMode.PlainText;
			_TextModeBadges.Tag = Terminal.TextDisplayMode.Badges;
			_TextModeEscape.Tag = Terminal.TextDisplayMode.EscapeCodes;
			
			LoadSettings();
			
			foreach (var baud in _Config.GetIntegerArray("Buadrates"))
			{
				_Baudrate.Items.Add(baud);
			}
			
			_Baudrate.SelectedIndex = _Config.GetInteger("BaudRateIndex").Clamp(0, _Baudrate.Items.Count - 1);
			_DataBits.SelectedIndex = _Config.GetInteger("DataBitsIndex").Clamp(0, _DataBits.Items.Count - 1);
			_Parity.SelectedIndex   = _Config.GetInteger("ParityIndex")  .Clamp(0, _Parity.Items.Count - 1);
			_StopBits.SelectedIndex = _Config.GetInteger("StopBitsIndex").Clamp(0, _StopBits.Items.Count - 1);
			_ViewModeHex.Checked    = _Config.GetInteger("ViewMode")     .Clamp(0, 1) == 1;
			_ViewModeText.Checked   = !_ViewModeHex.Checked;
			_ViewAutoScroll.Checked = _Config.GetBoolean("ViewAutoScroll");
			_Encoding.SelectedIndex = _Config.GetInteger("ViewEncoding") .Clamp(0, _Encoding.Items.Count - 1);
			
			switch (_Config.GetInteger("ViewTextMode").Clamp(0, 2))
			{
				case 2:  _TextModeEscape.Checked = true; break;
				case 1:  _TextModeBadges.Checked = true; break;
				default: _TextModePlain.Checked  = true; break;
			}
			
			_TextView.RxColor           = SettingsGetColor("ViewRxColor",   Color.Green);
			_TextView.TxColor           = SettingsGetColor("ViewTxColor",   Color.Red);
			_TextView.BadgeBackColor    = SettingsGetColor("ViewBadgeBack", Color.LightGray);
			_TextView.BadgeForeColor    = SettingsGetColor("ViewBadgeFore", Color.White);
			_HexView.RxColor            = _TextView.RxColor;
			_HexView.TxColor            = _TextView.TxColor;
			_HexView.SelectionBackColor = SettingsGetColor("ViewHexSelBack", Color.Blue);
			_HexView.SelectionForeColor = SettingsGetColor("ViewHexSelFore", Color.Black);
			
			_SendTextMenuAutoClear.Checked   = _Config.GetBoolean("SendAutoClear");
			_SendTextMenuSaveHistory.Checked = _Config.GetBoolean("SendSaveHistory");
			
			LoadSendHistory();
			
			PortListUpdate(_Config.GetString("LastComPort"));
			
			_PipeCommandServer.Start();
		}
		
		protected override void OnFormClosing(FormClosingEventArgs e)
		{
			_PipeCommandServer.Dispose();
			
			if (_SerialPort.IsOpen)
			{
				_SerialPort.Close();
			}
			_SerialPort.Dispose();
			
			_Config["BaudRateIndex"]   = _Baudrate.SelectedIndex;
			_Config["DataBitsIndex"]   = _DataBits.SelectedIndex;
			_Config["ParityIndex"]     = _Parity.SelectedIndex;
			_Config["StopBitsIndex"]   = _StopBits.SelectedIndex;
			_Config["LastComPort"]     = _PortName.SelectedItem?.ToString();
			_Config["ViewEncoding"]    = _Encoding.SelectedIndex;
			_Config["ViewMode"]        = _ViewModeHex.Checked ? 1 : 0;
			_Config["ViewAutoScroll"]  = _ViewAutoScroll.Checked;
			_Config["ViewTextMode"]    = _TextModeEscape.Checked ? 2 : (_TextModeBadges.Checked ? 1 : 0);
			_Config["SendAutoClear"]   = _SendTextMenuAutoClear.Checked;
			_Config["SendSaveHistory"] = _SendTextMenuSaveHistory.Checked;
			
			try
			{
				_Config.Save(SettingsFilePath("settings.txt"));
			}
			catch
			{
				Message.Warning($"Settings file write error.");
			}
			
			base.OnFormClosing(e);
		}
		#endregion
		
		#region Ctors
		public MainForm()
		{
			InitializeComponent();
            
            _PortDisconnect.Image    = Properties.Resources.disconnect;
            _PortConnect.Image       = Properties.Resources.connect;
            _PortsUpdate.Image       = Properties.Resources.refresh;
            _SendTextMenuCopy.Image  = Properties.Resources.copy;
            _SendTextMenuCut.Image   = Properties.Resources.cut;
            _SendTextMenuPaste.Image = Properties.Resources.paste;
            Icon                     = Properties.Resources.icon;
            
            _TextDataParser    = new TextDataParser();
			_PipeCommandServer = new PipeServer(PipeServerCommandClose, PipeServerCommandOpen);
		}
		#endregion
		
		#region Routines
		private string SettingsFilePath(string name) => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, name);
		
		private void LoadSettings()
		{
			_Config = new AppConfig();
			_Config.AddVariable("Buadrates",       AppConfigVariableType.IntegerArray, new int[]{9600, 19200, 38400, 57600, 115200});
			_Config.AddVariable("BaudRateIndex",   AppConfigVariableType.Integer, 0);
			_Config.AddVariable("DataBitsIndex",   AppConfigVariableType.Integer, 3);
			_Config.AddVariable("ParityIndex",     AppConfigVariableType.Integer, 0);
			_Config.AddVariable("StopBitsIndex",   AppConfigVariableType.Integer, 1);
			_Config.AddVariable("LastComPort",     AppConfigVariableType.String, "");
			_Config.AddVariable("ViewEncoding",    AppConfigVariableType.Integer, 2);
			_Config.AddVariable("ViewMode",        AppConfigVariableType.Integer, 0);
			_Config.AddVariable("ViewAutoScroll",  AppConfigVariableType.Boolean, true);
			_Config.AddVariable("ViewTextMode",    AppConfigVariableType.Integer, 0);
			_Config.AddVariable("ViewRxColor",     AppConfigVariableType.IntegerArray, new int[]{0,   128, 0});
			_Config.AddVariable("ViewTxColor",     AppConfigVariableType.IntegerArray, new int[]{255, 0,   0});
			_Config.AddVariable("ViewHexSelBack",  AppConfigVariableType.IntegerArray, new int[]{232, 232, 255});
			_Config.AddVariable("ViewHexSelFore",  AppConfigVariableType.IntegerArray, new int[]{0,   0,   0});
			_Config.AddVariable("ViewBadgeBack",   AppConfigVariableType.IntegerArray, new int[]{211, 211, 211});
			_Config.AddVariable("ViewBadgeFore",   AppConfigVariableType.IntegerArray, new int[]{255, 255, 255});
			_Config.AddVariable("SendAutoClear",   AppConfigVariableType.Boolean, false);
			_Config.AddVariable("SendSaveHistory", AppConfigVariableType.Boolean, true);
			
			try
			{
				_Config.Open(SettingsFilePath("settings.txt"));
			}
			catch
			{
				Message.Warning($"Settings file open error. Default settings are used.");
			}
		}
		
		private void LoadSendHistory()
		{
			if (_SendTextMenuSaveHistory.Checked)
			{
				string filename = SettingsFilePath("send-history.txt");
				
				try
				{
					var lines     = File.ReadAllLines(filename);
					_SendHistory  = new List<string>(lines);
					_HistoryIndex = _SendHistory.Count;
					
					return;
				}
				catch (Exception ex)
				{
					//Message.Warning($"File '{filename}' read error: {ex.Message}");
				}
			}
			
			_SendHistory = new List<string>();
		}
		
		private Color SettingsGetColor(string name, Color def)
		{
			var image = _Config.GetIntegerArray(name);
			
			if (image == null || image.Length != 3)
			{
				return def;
			}
			
			try
			{
				return Color.FromArgb(Convert.ToByte(image[0]), Convert.ToByte(image[1]), Convert.ToByte(image[2]));
			}
			catch
			{
				return def;
			}
		}
		
		private void PortListUpdate(string SelectPort)
		{
			_PortConnect.Enabled = false;
			
			_PortName.Items.Clear();
			
			var ports = SerialPort.GetPortNames();
			
			if (ports.Length > 0)
			{
				int index = 0;
				
				foreach (var port in ports)
				{
					int n = _PortName.Items.Add(port);
					
					if (port == SelectPort)
					{
						index = n;
					}
				}
				
				_PortName.SelectedIndex = index;
			}
		}
		
		private void PortSettingsManageAbility(bool IsOpen)
		{
			_Baudrate.Enabled       =
			_DataBits.Enabled       =
			_Parity.Enabled         =
			_StopBits.Enabled       =
			_PortName.Enabled       =
			_PortsUpdate.Enabled    =
			_PortConnect.Enabled    = !IsOpen;
			_PortDisconnect.Enabled = 
			_SendButton.Enabled     = IsOpen;
		}
		
		private void PortConnect()
		{
			_PortConnect.Enabled = false;
			
			try
			{
				_SerialPort.PortName = _PortName.SelectedItem.ToString();
				_SerialPort.BaudRate = Convert.ToInt32(_Baudrate.SelectedItem);
				_SerialPort.DataBits = _DataBits.SelectedIndex + 5;
				_SerialPort.Parity   = (Parity)_Parity.SelectedIndex;
				
				_SerialPort.Open();
			}
			catch (Exception ex)
			{
				Message.Error($"Port {_SerialPort.PortName} open error: {ex.Message}");
			}
			
			if (_SerialPort.IsOpen)
			{
				PortSettingsManageAbility(true);
			}
			else
			{
				_PortConnect.Enabled = true;
			}
			
			_CommandCloseExecuted = false;
		}
		
		private void PortDisconnect()
		{
			try
			{
				_SerialPort.Close();
			}
			catch (Exception ex)
			{
				Message.Error($"Port {_SerialPort.PortName} close error: {ex.Message}");
				return;
			}
			
			PortSettingsManageAbility(false);
			
			_CommandCloseExecuted = false;
		}
		
		private void TransmitText()
		{
			string text = _SendText.Text;
			
			if (String.IsNullOrEmpty(text))
			{
				return;
			}
			
			byte[] bytes = _TextDataParser.ParseTransmitText(text, _SendTextMenuAddCrc16.Checked);
			
			if (bytes == null || bytes.Length == 0)
			{
				return;
			}
			
			_SerialPort.Write(bytes, 0, bytes.Length);
			
			_HexView.AppendTxBytes(bytes);
			_TextView.AppendTxText(text);
			
			_SendHistory.Add(text);
			_HistoryIndex = _SendHistory.Count - 1;
			if (_SendTextMenuSaveHistory.Checked)
			{
				text = text.Replace("\r", "\\r").Replace("\n", "\\n") + "\r\n";
				
				string filename = SettingsFilePath("send-history.txt");
				try
				{
					File.AppendAllText(filename, text);
				}
				catch (Exception ex)
				{
					//Message.Error($"File '{filename}' write error: {ex.Message}");
				}
			}
			
			if (_SendTextMenuAutoClear.Checked)
			{
				_SendHistoryLock = true;
				_SendText.Clear();
				_HistoryIndex++;
			}
			
			SendHistoryCacheReset(false);
		}
		
		private void SendHistoryCacheReset(bool SetIndex = true)
		{
			if (_SendHistoryLock)
			{
				_SendHistoryLock = false;
				return;
			}
			
			if (SetIndex)
			{
				_HistoryIndex = _SendHistory.Count;
			}
			
			_SendHistoryTemp = String.Empty;
		}
		#endregion
		
		#region Handlers
		private void PortNameSelectedIndexChanged(object sender, EventArgs e)
		{
			_PortConnect.Enabled  = true;
			_CommandCloseExecuted = false;
		}
		
		private void PortsUpdateClick(object sender, EventArgs e) => PortListUpdate(_PortName.SelectedItem?.ToString());
		
		private void PortConnectClick(object sender, EventArgs e) => PortConnect();
		
		private void PortDisconnectClick(object sender, EventArgs e) => PortDisconnect();
		
		private void ViewModeCheckedChanged(object sender, EventArgs e)
		{
			_TextView.Visible = _ViewModeText.Checked;
			_HexView.Visible  = _ViewModeHex.Checked;
		}
		
		private void ViewAutoScrollCheckedChanged(object sender, EventArgs e)
		{
			_HexView.AutoScroll  =
			_TextView.AutoScroll = _ViewAutoScroll.Checked;
		}
		
		private void EncodingSelectedIndexChanged(object sender, EventArgs e)
		{
			var encoding             = (_Encoding.SelectedItem as EncodingProvider).Encoding;
			_TextDataParser.Encoding = encoding;
			_HexView.Encoding        = encoding;
		}
		
		private void TextModeCheckedChanged(object sender, EventArgs e)
		{
			var TextMode = sender as RadioButton;
			_TextDataParser.DisplayMode = (TextDisplayMode)TextMode.Tag;
		}
		
		private void SendTextKeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == '\r')
			{
				if (_SendButton.Enabled)
				{
					TransmitText();
				}
				
				e.Handled = true;
			}
		}
		
		private void SendTextKeyDown(object sender, KeyEventArgs e)
		{
			if (_HistoryIndex == -1)
			{
				return;
			}
			
			bool TempCached = !String.IsNullOrEmpty(_SendHistoryTemp);
			int  LastIndex  = _SendHistory.Count + (TempCached ? 1 : 0);
			
			if (e.KeyCode == Keys.Up)
			{
				if (--_HistoryIndex < 0)
				{
					_HistoryIndex = LastIndex - 1;
				}
			}
			else if (e.KeyCode == Keys.Down)
			{
				if (++_HistoryIndex >= LastIndex)
				{
					_HistoryIndex = 0;
				}
			}
			else
			{
				return;
			}
			
			if (!TempCached)
			{
				_SendHistoryTemp = _SendText.Text;
			}
			
			_SendHistoryLock = true;
			
			_SendText.Text            = TempCached && _HistoryIndex == _SendHistory.Count ? _SendHistoryTemp : _SendHistory[_HistoryIndex];
			_SendText.SelectionLength = 0;
			_SendText.SelectionStart  = _SendText.TextLength;
			
			e.Handled = true;
		}
		
		private void SendTextTextChanged(object sender, EventArgs e) => SendHistoryCacheReset();
		
		private void SendTextMenuOpening(object sender, System.ComponentModel.CancelEventArgs e)
		{
			_SendTextMenuCopy.Enabled    = 
			_SendTextMenuCut.Enabled     = _SendText.SelectionLength != 0;
			_SendTextMenuPaste.Enabled   =
			_SendTextMenuReplace.Enabled = Clipboard.ContainsText();
		}
		
		private void SendTextMenuCopyClick(object sender, EventArgs e) => _SendText.Copy();
		
		private void SendTextMenuCutClick(object sender, EventArgs e) => _SendText.Cut();
		
		private void SendTextMenuPasteClick(object sender, EventArgs e) => _SendText.Paste();
		
		private void SendTextMenuReplaceClick(object sender, EventArgs e) => _SendText.Text = Clipboard.GetText();
		
		private void SendButtonClick(object sender, EventArgs e) => TransmitText();
		
		private void SerialPortDataReceived(object sender, SerialDataReceivedEventArgs e)
		{
			int count = _SerialPort.BytesToRead;
			
			if (count <= 0)
			{
				return;
			}
			
			byte[] buffer = new byte[count];
			int    bytes  = _SerialPort.Read(buffer, 0, count);
			
			if (bytes < buffer.Length)
			{
				Array.Resize(ref buffer, bytes);
			}
			
			BeginInvoke((MethodInvoker)delegate
			{
				_HexView.AppendRxBytes(buffer);
				
				var segments = _TextDataParser.ParseReceivedBytes(buffer);
				_TextView.AppendRxText(segments);
			});
		}
		
		private void PipeServerCommandClose(string port)
		{
			if (_SerialPort.IsOpen && port == _PortName.SelectedItem?.ToString())
			{
				PortDisconnect();
				_CommandCloseExecuted = true;
			}
		}
		
		private void PipeServerCommandOpen(string port)
		{
			if (_CommandCloseExecuted && !_SerialPort.IsOpen && port == _PortName.SelectedItem?.ToString())
			{
				PortConnect();
			}
		}
		#endregion
	}
}