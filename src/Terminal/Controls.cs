using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;


namespace Terminal
{
	internal class TextView : Control
	{
		#region Fields
		private RichTextBox      _TextBox;
		private ContextMenuStrip _ContextMenu;
		private bool             _AutoScroll = false;
		#endregion
		
		#region Override
		protected override void OnPaint(PaintEventArgs e)
		{
			base.OnPaint(e);
			e.Graphics.DrawRectangle(Pens.Gray, new Rectangle(0, 0, Width - 1, Height - 1));
		}
		
		protected override void OnSizeChanged(EventArgs e)
		{
			base.OnSizeChanged(e);
			_TextBox.Size = new System.Drawing.Size(Width - 2, Height - 2);
		}
		
		protected override void OnFontChanged(EventArgs e)
		{
			base.OnFontChanged(e);
			_TextBox.Font = this.Font;
		}
		
		protected override void OnTabStopChanged(EventArgs e)
		{
			base.OnTabStopChanged(e);
			_TextBox.TabStop = this.TabStop;
		}
		#endregion
		
		#region Private
		private void SaveText()
		{
			using (var dialog = new SaveFileDialog())
			{
				dialog.Filter      = "Plain text file (*.txt)|*.txt|Log file (*.log)|*.log";
				dialog.FilterIndex = 1;
				dialog.FileName    = DateTime.Now.ToString("yyyy-MM-dd_HH.mm.ss") + ".log";
				
				if (dialog.ShowDialog() == DialogResult.OK)
				{
					File.WriteAllText(dialog.FileName, _TextBox.Text);
				}
			}
		}
		
		private void ContextMenuOpening(object sender, System.ComponentModel.CancelEventArgs e)
		{
			_ContextMenu.Items[0].Enabled = _TextBox.SelectionLength > 0;
			_ContextMenu.Items[1].Enabled = 
			_ContextMenu.Items[2].Enabled = _TextBox.TextLength > 0;
		}
		#endregion
		
		#region Ctors
		public TextView()
		{
			var _MenuCopy  = new ToolStripMenuItem("Copy",  Properties.Resources.copy,  (s, e) => _TextBox.Copy(),  Keys.Control | Keys.C);
			var _MenuSave  = new ToolStripMenuItem("Save",  Properties.Resources.save,  (s, e) => SaveText(),       Keys.Control | Keys.S);
			var _MenuClear = new ToolStripMenuItem("Clear", Properties.Resources.clear, (s, e) => _TextBox.Clear(), Keys.Shift   | Keys.Delete);
			_ContextMenu   = new ContextMenuStrip();
			_ContextMenu.Items.AddRange(new ToolStripItem[]{_MenuCopy, _MenuSave, _MenuClear});
			_ContextMenu.Opening += ContextMenuOpening;
			
			_TextBox                  = new RichTextBox();
			_TextBox.Location         = new System.Drawing.Point(1, 1);
			_TextBox.Size             = new System.Drawing.Size(Width - 2, Height - 2);
			_TextBox.ReadOnly         = true;
			_TextBox.BackColor        = Color.White;
			_TextBox.BorderStyle      = BorderStyle.None;
			_TextBox.ScrollBars       = RichTextBoxScrollBars.ForcedVertical;
			_TextBox.Font             = new System.Drawing.Font("Consolas", 10, FontStyle.Regular, GraphicsUnit.Point);
			_TextBox.DetectUrls       = false;
			_TextBox.ContextMenuStrip = _ContextMenu;
			Controls.Add(_TextBox);
		}
		#endregion
		
		#region Properties
		public bool AutoScroll
		{
			get => _AutoScroll;
			set
			{
				if (_AutoScroll != value)
				{
					_AutoScroll = value;
					
					if (_AutoScroll)
					{
						_TextBox.ScrollToCaret();
					}
				}
			}
		}
		
		public Color RxColor { get; set; } = Color.Green;
		
		public Color TxColor { get; set; } = Color.Red;
		
		public Color BadgeForeColor { get; set; } = Color.White;
		
		public Color BadgeBackColor { get; set; } = Color.LightGray;
		#endregion
		
		#region Methods
		public void ResetSelection()
		{
			_TextBox.SelectionLength = 0;
			_TextBox.SelectionStart  = _TextBox.TextLength;
		}
		
		public void ResetColors()
		{
			_TextBox.SelectionColor     = _TextBox.ForeColor;
			_TextBox.SelectionBackColor = _TextBox.BackColor;
		}
		
		public void AppendTxText(string text)
		{
			ResetSelection();
			
			_TextBox.SelectionColor = TxColor;
			_TextBox.AppendText(text + "\r\n");
			
			ResetColors();
			
			if (_AutoScroll)
			{
				_TextBox.ScrollToCaret();
			}
		}
		
		public void AppendRxText(List<TextSegment> segments)
		{
			if (segments.Count == 0)
			{
				return;
			}
			
			ResetSelection();
			
			foreach (var segment in segments)
			{
				if (segment.IsBadge)
				{
					_TextBox.SelectionColor     = BadgeForeColor;
					_TextBox.SelectionBackColor = BadgeBackColor;
				}
				else
				{
					_TextBox.SelectionColor     = RxColor;
					_TextBox.SelectionBackColor = _TextBox.BackColor;
				}
				
				_TextBox.AppendText(segment.Text);
			}
			
			ResetColors();
			
			if (_AutoScroll)
			{
				_TextBox.ScrollToCaret();
			}
		}
		#endregion
	}
	
	internal enum ByteDirection
	{
		Received,
		Transmitted
	}
	
	internal struct HexByte
	{
		public byte          Value;
		public ByteDirection Direction;
	
		public HexByte(byte value, ByteDirection direction)
		{
			Value     = value;
			Direction = direction;
		}
	}
	
	internal class HexView : Control
	{
		#region Fields
		private readonly List<HexByte>    _Data = new List<HexByte>();
		private readonly VScrollBar       _Scroll;
		private readonly ContextMenuStrip _ContextMenu;
		private readonly StringFormat     _StringFormat;
		
		private Color      _RxColor            = Color.Green;
		private Color      _TxColor            = Color.Red;
		private SolidBrush _RxBrush            = new SolidBrush(Color.Green);
		private SolidBrush _TxBrush            = new SolidBrush(Color.Red);
		private Color      _SelectionBackColor = SystemColors.Highlight;
		private Color      _SelectionTextColor = SystemColors.HighlightText;
		private SolidBrush _SelectionBackBrush = new SolidBrush(SystemColors.Highlight);
		private SolidBrush _SelectionTextBrush = new SolidBrush(SystemColors.HighlightText);
		private Size       _CharSize;
		private int        _Columns            = 8;
		private int        _ColumnsManual      = 8;
		private int        _VisibleRows;
		private int        _Offset;
		private int        _TotalLines;
		private int        _LineColWidth;
		private int        _HexColWidth;
		private int        _DataStartX;
		private int        _AsciiStartX;
		private bool       _AutoSize           = false;
		private bool       _AutoScroll         = false;
		private int        _SelAnchor          = -1;
		private int        _SelCaret           = -1;
		private bool       _IsSelecting        = false;
		private Encoding   _Encoding           = Encoding.UTF8;
		private byte[]     _OneByteBuffer      = new byte[1];
		#endregion
		
		#region Override
		protected override void OnFontChanged(EventArgs e)
		{
			base.OnFontChanged(e);
			
			MeasureCharacter();
			UpdateLayout();
			UpdateScroll(false);
			Invalidate();
		}
		
		protected override void OnSizeChanged(EventArgs e)
		{
			base.OnSizeChanged(e);
			
			if (_Scroll != null)
			{
				_Scroll.Location = new Point(Width - _Scroll.Width - 1, 1);
				_Scroll.Height   = Math.Max(1, Height - 2);
			}
			
			UpdateLayout();
			UpdateScroll(false);
		}
		
		protected override void OnMouseWheel(MouseEventArgs e)
		{
			base.OnMouseWheel(e);
			
			if (!_Scroll.Enabled)
			{
				return;
			}
			
			int MaxOffset = Math.Max(0, _TotalLines - _VisibleRows);
			
			if (e.Delta > 0 && _Offset > 0)
			{
				_Scroll.Value = --_Offset;
				Invalidate();
			}
			else if (e.Delta < 0 && _Offset < MaxOffset)
			{
				_Scroll.Value = ++_Offset;
				Invalidate();
			}
		}
		
		protected override void OnPaint(PaintEventArgs e)
		{
			base.OnPaint(e);
			
			var g  = e.Graphics;
			int cw = Width - _Scroll.Width;
			
			g.FillRectangle(Brushes.White, 1, 1, cw - 2, Height - 2);
			g.DrawRectangle(Pens.Gray, 0, 0, Width - 1, Height - 1);
			
			g.DrawLine(Pens.LightGray, _LineColWidth, 4, _LineColWidth, Height - 5);
			g.DrawLine(Pens.LightGray, _LineColWidth + _HexColWidth, 4, _LineColWidth + _HexColWidth, Height - 5);
			
			if (_Data.Count == 0)
			{
				return;
			}
			
			int RowsToDraw = Math.Min(_VisibleRows, _TotalLines - _Offset);
			int DataIndex  = _Offset * _Columns;
			int y          = 3;
			
			for (int row = 0; row < RowsToDraw; row++)
			{
				string OffsetText = (DataIndex).ToString("X8");
				g.DrawString(OffsetText, Font, Brushes.Gray, 5, y, _StringFormat);
				
				int start = SelectionStart;
				int end   = SelectionEnd;
				
				for (int col = 0; col < _Columns; col++)
				{
					if (DataIndex >= _Data.Count)
					{
						break;
					}
					
					bool IsSelected = HasSelection && (DataIndex >= start && DataIndex <= end);
					bool HasNextSel = HasSelection && (DataIndex + 1 <= end) && (col + 1 < _Columns) && (DataIndex + 1 < _Data.Count);
					
					HexByte item  = _Data[DataIndex++];
					Brush   brush = IsSelected ? _SelectionTextBrush : (item.Direction == ByteDirection.Received ? _RxBrush : _TxBrush);
					int     x     = col * _CharSize.Width;
					
					if (IsSelected)
					{
						int HexBoxWidth = HasNextSel ? _CharSize.Width * 3 : _CharSize.Width * 2;
						
						g.FillRectangle(_SelectionBackBrush, _DataStartX + 3 * x, y, HexBoxWidth, _CharSize.Height);
						g.FillRectangle(_SelectionBackBrush, _AsciiStartX + x, y, _CharSize.Width, _CharSize.Height);
					}
					
					g.DrawString(item.Value.ToString("X2"), Font, brush, _DataStartX + 3 * x, y, _StringFormat);
					g.DrawString(ByteToPrintableChar(item.Value), Font, brush, _AsciiStartX + x, y, _StringFormat);
				}
				
				y += _CharSize.Height;
			}
		}
		
		protected override void OnMouseDown(MouseEventArgs e)
		{
			base.OnMouseDown(e);
			
			Focus();
			
			if (e.Button != MouseButtons.Left)
			{
				return;
			}
			
			int index = GetByteIndexAt(e.Location, false);
			
			if (index >= 0)
			{
				if ((ModifierKeys & Keys.Shift) == Keys.Shift && _SelAnchor >= 0)
				{
					_SelCaret = index;
				}
				else
				{
					_SelAnchor = index;
					_SelCaret  = index;
				}
				
				_IsSelecting = true;
				
				Invalidate();
			}
			else if (HasSelection)
			{
				_SelAnchor = -1;
				_SelCaret  = -1;
				
				Invalidate();
			}
		}
		
		protected override void OnMouseMove(MouseEventArgs e)
		{
			base.OnMouseMove(e);
			
			if (_IsSelecting && e.Button == MouseButtons.Left)
			{
				int index = GetByteIndexAt(e.Location, true);
				
				if (index >= 0 && index != _SelCaret)
				{
					_SelCaret = index;
					EnsureVisible(_SelCaret);
					Invalidate();
				}
			}
		}
		
		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			
			if (e.Button == MouseButtons.Left)
			{
				_IsSelecting = false;
			}
		}
		
		protected override bool IsInputKey(Keys key)
		{
			switch (key & Keys.KeyCode)
			{
				case Keys.Left:
				case Keys.Right:
				case Keys.Up:
				case Keys.Down:
				case Keys.Home:
				case Keys.End:
				case Keys.PageUp:
				case Keys.PageDown: return true;
				default:            return base.IsInputKey(key);
			}
		}
		
		protected override void OnKeyDown(KeyEventArgs e)
		{
			base.OnKeyDown(e);
			
			if (_Data.Count == 0)
			{
				return;
			}
			
			if (e.Control && e.KeyCode == Keys.A)
			{
				_SelAnchor = 0;
				_SelCaret  = _Data.Count - 1;
				
				Invalidate();
				
				e.Handled  = true;
				return;
			}
			
			int  current = (_SelCaret >= 0) ? _SelCaret : 0;
			int  next    = current;
			bool moved   = true;
			
			switch (e.KeyCode)
			{
				case Keys.Left:     next  = Math.Max(0, current - 1); break;
				case Keys.Right:    next  = Math.Min(_Data.Count - 1, current + 1); break;
				case Keys.Up:       next  = Math.Max(0, current - _Columns); break;
				case Keys.Down:     next  = Math.Min(_Data.Count - 1, current + _Columns); break;
				case Keys.PageUp:   next  = Math.Max(0, current - _Columns * _VisibleRows); break;
				case Keys.PageDown: next  = Math.Min(_Data.Count - 1, current + _Columns * _VisibleRows); break;
				case Keys.Home:     next  = e.Control ? 0 : (current / _Columns) * _Columns; break;
				case Keys.End:      next  = e.Control ? _Data.Count - 1 : Math.Min(_Data.Count - 1, (current / _Columns + 1) * _Columns - 1); break;
				default:            moved = false; break;
			}
			
			if (moved)
			{
				if (_SelAnchor < 0 || !e.Shift)
				{
					_SelAnchor = next;
				}
				_SelCaret = next;
				
				EnsureVisible(_SelCaret);
				Invalidate();
				
				e.Handled = true;
			}
		}
		
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				_RxBrush.Dispose();
				_TxBrush.Dispose();
				_StringFormat.Dispose();
			}
			
			base.Dispose(disposing);
		}
		#endregion
		
		#region Private
		private void MeasureCharacter()
		{
			using (Graphics g = CreateGraphics())
			{
				SizeF sz  = g.MeasureString("A", Font, 100, _StringFormat);
				_CharSize = new Size((int)Math.Ceiling(sz.Width), (int)Math.Ceiling(sz.Height));
			}
		}
		
		private void UpdateLayout()
		{
			if (_CharSize.Width <= 0 || _CharSize.Height <= 0)
			{
				return;
			}
			
			if (_AutoSize)
			{
				int AvailableWidth = ClientSize.Width - ((_CharSize.Width * 8 + 4 + 6) + 6 + _Scroll.Width);
				_Columns = Math.Max(1, AvailableWidth / ((3 + 1) * _CharSize.Width));
			}
			else
			{
				_Columns = _ColumnsManual;
			}
			
			_VisibleRows  = Math.Max(1, (Height - 6) / _CharSize.Height);
			_LineColWidth = _CharSize.Width * 8 + 4;
			_HexColWidth  = _Columns * _CharSize.Width * 3 + 2;
			
			_DataStartX  = _LineColWidth + 6;
			_AsciiStartX = _LineColWidth + _HexColWidth + 6;
		}
		
		private void UpdateScroll(bool ScrollToEnd)
		{
			_TotalLines = (_Data.Count + _Columns - 1) / _Columns;
			
			if (_TotalLines > _VisibleRows)
			{
				int MaxOffset       = _TotalLines - _VisibleRows;
				_Scroll.Enabled     = true;
				_Scroll.Minimum     = 0;
				_Scroll.LargeChange = _VisibleRows;
				_Scroll.Maximum     = MaxOffset + _Scroll.LargeChange - 1;
				
				if (ScrollToEnd || _Offset > MaxOffset)
				{
					_Offset = MaxOffset;
				}
				_Scroll.Value = _Offset;
			}
			else
			{
				_Offset         = 0;
				_Scroll.Enabled = false;
			}
		}
		
		private void OnScrolling(object sender, ScrollEventArgs e)
		{
			if (_Offset != e.NewValue)
			{
				_Offset = e.NewValue;
				Invalidate();
			}
		}
		
		private string ByteToPrintableChar(byte b)
		{
			if (b < 32 || b == 127)
			{
				return ".";
			}
			
			_OneByteBuffer[0] = b;
			char ch = _Encoding.GetChars(_OneByteBuffer)[0];
			return char.IsControl(ch) ? "." : ch.ToString();
		}
		
		private byte[] GetDump()
		{
			byte[] dump = new byte[SelectionLength];
			
			for (int i = 0, j = SelectionStart; i < dump.Length; i++, j++)
			{
				dump[i] = _Data[j].Value;
			}
			
			return dump;
		}
		
		private string FormatDumpAsText()
		{
			var sb = new StringBuilder();
			
			for (int i = 0; i < _Data.Count; i += _Columns)
			{
				sb.Append(i.ToString("X8")).Append(" | ");
				
				for (int j = 0; j < _Columns; j++)
				{
					if ((i + j) < _Data.Count)
					{
						sb.Append(_Data[i + j].Value.ToString("X2")).Append(' ');
					}
					else
					{
						sb.Append("   ");
					}
				}
				
				sb.Append("| ");
				
				for (int j = 0; j < _Columns && (i + j) < _Data.Count; j++)
				{
					sb.Append(ByteToPrintableChar(_Data[i+j].Value));
				}
				
				sb.AppendLine();
			}
			
			return sb.ToString();
		}
		
		private void CopyRaw()
		{
			if (_Data.Count == 0)
			{
				return;
			}
			
			var dump   = GetDump();
			var data   = new DataObject();
			var buffer = Encoding.ASCII.GetString(dump, 0, dump.Length);
			var stream = new MemoryStream(dump, 0, dump.Length, false, true);
			
			data.SetData(typeof(string), buffer);
			data.SetData("BinaryData", stream);
			
			Clipboard.SetDataObject(data, true);
		}
		
		private void CopyHex()
		{
			if (_Data.Count == 0)
			{
				return;
			}
			
			if (SelectionLength == _Data.Count || SelectionLength == 0)
			{
				Clipboard.SetText(FormatDumpAsText());
			}
			else
			{
				var sb = new StringBuilder();
				
				for (int i = SelectionStart; i <= SelectionEnd; i++)
				{
					if (i > SelectionStart)
					{
						sb.Append(' ');
					}
					
					sb.Append(_Data[i].Value.ToString("X2"));
				}
				
				Clipboard.SetText(sb.ToString());
			}
		}
		
		private void SaveData()
		{
			using (var dialog = new SaveFileDialog())
			{
				dialog.Filter   = "Plain text file (*.txt)|*.txt|Log file (*.log)|*.log|Binary file (*.bin)|*.bin";
				dialog.FileName = DateTime.Now.ToString("yyyy-MM-dd_HH.mm.ss") + "_hex.log";
				
				if (dialog.ShowDialog() == DialogResult.OK)
				{
					if (dialog.FilterIndex == 3)
					{
						File.WriteAllBytes(dialog.FileName, GetDump());
					}
					else
					{
						File.WriteAllText(dialog.FileName, FormatDumpAsText());
					}
				}
			}
		}
		
		private bool HasSelection => _SelAnchor >= 0 && _SelCaret >= 0 && _Data.Count > 0;
		
		private int SelectionStart => Math.Min(_SelAnchor, _SelCaret);
		
		private int SelectionEnd => Math.Max(_SelAnchor, _SelCaret);
		
		private int SelectionLength => SelectionEnd - SelectionStart + 1;
		
		private int GetByteIndexAt(Point pt, bool clamp)
		{
			if (_Data.Count == 0)
			{
				return -1;
			}
			
			int row = (pt.Y - 3) / _CharSize.Height;
			
			if (!clamp && (row < 0 || row >= _VisibleRows))
			{
				return -1;
			}
			
			row = Math.Max(0, Math.Min(_VisibleRows - 1, row));
			
			int column     = -1;
			int HexWidth   = _Columns * 3 * _CharSize.Width;
			int AsciiWidth = _Columns * 1 * _CharSize.Width;
			
			if (pt.X >= _DataStartX && pt.X < (_DataStartX + HexWidth))
			{
				column = (pt.X - _DataStartX) / (3 * _CharSize.Width);
			}
			else if (pt.X >= _AsciiStartX && pt.X < (_AsciiStartX + AsciiWidth))
			{
				column = (pt.X - _AsciiStartX) / _CharSize.Width;
			}
			else if (clamp)
			{
				if (pt.X < _DataStartX)
				{
					column = 0;
				}
				else if (pt.X >= (_AsciiStartX + AsciiWidth))
				{
					column = _Columns - 1;
				}
				else if (pt.X >= (_DataStartX + HexWidth) && pt.X < _AsciiStartX)
				{
					column = (pt.X - (_DataStartX + HexWidth) < (_AsciiStartX - _DataStartX - HexWidth) / 2) ? _Columns - 1 : 0;
				}
			}
			
			if (column < 0 || column >= _Columns)
			{
				return -1;
			}
			
			int index = (_Offset + row) * _Columns + column;
			
			if (index >= _Data.Count)
			{
				return clamp ? _Data.Count - 1 : -1;
			}
			
			return index;
		}
		
		private void EnsureVisible(int index)
		{
			if (!_Scroll.Enabled || index < 0)
			{
				return;
			}
			
			int row = index / _Columns;
			
			if (row < _Offset)
			{
				_Offset       = row;
				_Scroll.Value = _Offset;
			}
			else if (row >= (_Offset + _VisibleRows))
			{
				_Offset       = Math.Min(_TotalLines - _VisibleRows, row - _VisibleRows + 1);
				_Scroll.Value = _Offset;
			}
		}
		
		private void ContextMenuOpening(object sender, System.ComponentModel.CancelEventArgs e)
		{
			_ContextMenu.Items[0].Enabled =
			_ContextMenu.Items[1].Enabled = HasSelection;
			_ContextMenu.Items[2].Enabled =
			_ContextMenu.Items[3].Enabled = _Data.Count > 0;
		}
		#endregion
		
		#region Ctors
		public HexView()
		{
			SetStyle
			(
				ControlStyles.AllPaintingInWmPaint |
				ControlStyles.OptimizedDoubleBuffer |
				ControlStyles.UserPaint |
				ControlStyles.ResizeRedraw, true
			);
			
			_StringFormat = new StringFormat(StringFormat.GenericTypographic)
			{
				FormatFlags = StringFormatFlags.MeasureTrailingSpaces
			};
			
			var _MenuCopyRaw = new ToolStripMenuItem("Copy Raw", Properties.Resources.copy,  (s, e) => CopyRaw(),  Keys.Control | Keys.C);
			var _MenuCopyHex = new ToolStripMenuItem("Copy Hex", Properties.Resources.copy,  (s, e) => CopyHex(),  Keys.Control | Keys.Shift | Keys.C);
			var _MenuSave    = new ToolStripMenuItem("Save",     Properties.Resources.save,  (s, e) => SaveData(), Keys.Control | Keys.S);
			var _MenuClear   = new ToolStripMenuItem("Clear",    Properties.Resources.clear, (s, e) => Clear(),    Keys.Shift   | Keys.Delete);
			_ContextMenu     = new ContextMenuStrip();
			_ContextMenu.Items.AddRange(new ToolStripItem[]{_MenuCopyRaw, _MenuCopyHex, _MenuSave, _MenuClear});
			_ContextMenu.Opening += ContextMenuOpening;
			ContextMenuStrip = _ContextMenu;
			
			_Scroll          = new VScrollBar();
			_Scroll.Width    = 17;
			_Scroll.Location = new Point(Math.Max(1, ClientSize.Width - _Scroll.Width - 1), 1);
			_Scroll.Height   = Math.Max(1, ClientSize.Height - 2);
			_Scroll.Enabled  = false;
			_Scroll.Scroll  += OnScrolling;
			Controls.Add(_Scroll);
			
			BackColor = Color.White;
			Font      = new Font("Consolas", 10, FontStyle.Regular, GraphicsUnit.Point);
			
			MeasureCharacter();
			UpdateLayout();
		}
		#endregion
		
		#region Properties
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Encoding Encoding
		{
			get => _Encoding;
			set
			{
				_Encoding = value ?? Encoding.UTF8;
				Invalidate();
			}
		}
		
		public bool ColumnsAutoSize
		{
			get => _AutoSize;
			set
			{
				if (_AutoSize != value)
				{
					_AutoSize = value;
					
					UpdateLayout();
					UpdateScroll(false);
					Invalidate();
				}
			}
		}
		
		public int Columns
		{
			get => _ColumnsManual;
			set
			{
				if (value > 0 && value != _ColumnsManual)
				{
					_ColumnsManual = value;
					
					if (!_AutoSize)
					{
						UpdateLayout();
						UpdateScroll(false);
						Invalidate();
					}
				}
			}
		}
		
		public bool AutoScroll
		{
			get => _AutoScroll;
			set
			{
				if (_AutoScroll != value)
				{
					_AutoScroll = value;
					
					if (_AutoScroll && _Scroll.Enabled)
					{
						UpdateScroll(true);
						Invalidate();
					}
				}
			}
		}
		
		public Color RxColor
		{
			get => _RxColor;
			set
			{
				if (_RxColor != value)
				{
					_RxColor = value;
					
					_RxBrush.Dispose();
					_RxBrush = new SolidBrush(_RxColor);
				}
			}
		}
		
		public Color TxColor
		{
			get => _TxColor;
			set
			{
				if (_TxColor != value)
				{
					_TxColor = value;
					
					_TxBrush.Dispose();
					_TxBrush = new SolidBrush(_TxColor);
				}
			}
		}
		
		public Color SelectionBackColor
		{
			get => _SelectionBackColor;
			set
			{
				if (value != _SelectionBackColor)
				{
					_SelectionBackColor = value;
					
					_SelectionBackBrush.Dispose();
					_SelectionBackBrush = new SolidBrush(_SelectionBackColor);
				}
			}
		}
		
		public Color SelectionForeColor
		{
			get => _SelectionTextColor;
			set
			{
				if (value != _SelectionTextColor)
				{
					_SelectionTextColor = value;
					
					_SelectionTextBrush.Dispose();
					_SelectionTextBrush = new SolidBrush(_SelectionTextColor);
				}
			}
		}
		#endregion
		
		#region Methods
		public void AppendBytes(byte[] bytes, ByteDirection direction)
		{
			if (bytes == null || bytes.Length == 0)
			{
				return;
			}
			
			for (int i = 0; i < bytes.Length; i++)
			{
				_Data.Add(new HexByte(bytes[i], direction));
			}
			
			UpdateScroll(_AutoScroll);
			Invalidate();
		}
		
		public void AppendTxBytes(byte[] bytes) => AppendBytes(bytes, ByteDirection.Transmitted);
		
		public void AppendRxBytes(byte[] bytes) => AppendBytes(bytes, ByteDirection.Received);
		
		public void Clear()
		{
			_Data.Clear();
			_Offset         = 0;
			_TotalLines     = 0;
			_Scroll.Enabled = false;
			_SelAnchor      = -1; 
			_SelCaret       = -1; 
			_IsSelecting    = false;
			
			Invalidate();
		}
		#endregion
	}
}