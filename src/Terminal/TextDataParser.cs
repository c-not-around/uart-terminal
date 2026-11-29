using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;


namespace Terminal
{
	internal enum TextDisplayMode
	{
		PlainText   = 0,
		Badges      = 1,
		EscapeCodes = 2
	}
	
	internal struct TextSegment
	{
		public string Text;
		public bool   IsBadge;
	}
	
	internal sealed class TextDataParser
	{
		#region Static Fields
		private static readonly string[] _BadgeNames    =
		{
			"NUL", "SOH",  "STX", "ETX", "EOT", "ENQ", "ACK", "BEL",
			"BS",  "―――→", "LF",  "VT",  "FF",  "CR",  "SO",  "SI",
			"DLE", "DC1",  "DC2", "DC3", "DC4", "NAK", "SYN", "ETB",
			"CAN", "EM",   "SUB", "ESC", "FS",  "GS",  "RS",  "US",
			"·"
		};
		private static readonly Regex    _TransmitRegex = new Regex(
			@"\\(x[0-9a-fA-F]{1,2}|[0-9]{1,3}|[rnt\\0])|([^\\]+)|(\\)",
			RegexOptions.Compiled
		);
		#endregion
		
		#region Instance Fields
		private byte[]          _RxTailBuffer = Array.Empty<byte>();
		private Encoding        _Encoding;
		private Decoder         _StrictDecoder;
		private int             _MaxBytesPerChar;
		private readonly char[] _CharBuffer   = new char[2];
		#endregion
		
		#region Static Methods
		private static ushort Crc16(IReadOnlyList<byte> data)
		{
			ushort crc = 0xFFFF;
			
			for (int n = 0; n < data.Count; n++)
			{
				crc ^= (ushort)data[n];
				
				for (int i = 0; i < 8; i++)
				{
					if ((crc & 0x0001) == 0x0001)
					{
						crc = (ushort)((crc >> 1) ^ 0xA001);
					}
					else
					{
						crc >>= 1;
					}
				}
			}
			
			return crc;
		}
		#endregion
		
		#region Ctros
		public TextDataParser(Encoding encoding)
		{
			Encoding = encoding ?? Encoding.UTF8;
		}
		
		public TextDataParser() : this(Encoding.UTF8)
		{
		
		}
		#endregion
		
		#region Properties
		public Encoding Encoding
		{
			get => _Encoding;
			set
			{
				var NewEncoding = value ?? Encoding.UTF8;
				
				if (!Object.ReferenceEquals(_Encoding, NewEncoding))
				{
					_Encoding        = NewEncoding;
					_MaxBytesPerChar = _Encoding.IsSingleByte ? 1 : 4;
					_RxTailBuffer    = Array.Empty<byte>();
					
					var StrictEncoding             = (Encoding)_Encoding.Clone();
					StrictEncoding.DecoderFallback = new DecoderReplacementFallback(string.Empty);
					_StrictDecoder                 = StrictEncoding.GetDecoder();
				}
			}
		}
		
		public TextDisplayMode DisplayMode { get; set; } = TextDisplayMode.PlainText;
		#endregion
		
		#region Methods
		public void Reset()
		{
			_RxTailBuffer = Array.Empty<byte>();
			_StrictDecoder?.Reset();
		}
		
		public List<TextSegment> ParseReceivedBytes(byte[] data)
		{
			var segments = new List<TextSegment>();
			
			if (data == null || data.Length == 0)
			{
				return segments;
			}
			
			byte[] buffer;
			
			if (_RxTailBuffer.Length == 0)
			{
				buffer = data;
			}
			else
			{
				buffer = new byte[_RxTailBuffer.Length + data.Length];
				Buffer.BlockCopy(_RxTailBuffer, 0, buffer, 0, _RxTailBuffer.Length);
				Buffer.BlockCopy(data, 0, buffer, _RxTailBuffer.Length, data.Length);
				_RxTailBuffer = Array.Empty<byte>();
			}
			
			var builder = new StringBuilder(buffer.Length);
			
			void FlushText()
			{
				if (builder.Length > 0)
				{
					segments.Add(new TextSegment { Text = builder.ToString(), IsBadge = false });
					builder.Clear();
				}
			}
			
			int i = 0;
			
			while (i < buffer.Length)
			{
				byte b = buffer[i];
				
				if (DisplayMode != TextDisplayMode.PlainText && (b < 0x21 || b == 0x7F))
				{
					FlushText();
					
					if (DisplayMode == TextDisplayMode.Badges)
					{
						string badge = (b == 0x7F) ? "DEL" : _BadgeNames[b];
						segments.Add(new TextSegment { Text = badge, IsBadge = true });
						
						if (b == 0x0A)
						{
							segments.Add(new TextSegment { Text = "\n", IsBadge = false });
						}
					}
					else if (DisplayMode == TextDisplayMode.EscapeCodes)
					{
						switch (b)
						{
							case 0x00: builder.Append("\\0");        break;
							case 0x09: builder.Append("\\t");        break;
							case 0x0A: builder.Append("\\n\n");      break;
							case 0x0D: builder.Append("\\r");        break;
							default  : builder.Append($"\\x{b:X2}"); break;
						}
					}
					
					i++;
					continue;
				}
				
				if (DisplayMode != TextDisplayMode.PlainText && b == 0x5C)
				{
					builder.Append("\\\\");
					i++;
					continue;
				}
				
				bool decoded  = false;
				bool NeedMore = false;
				
				for (int len = 1; len <= _MaxBytesPerChar; len++)
				{
					if (i + len > buffer.Length)
					{
						NeedMore = true;
						break;
					}
					
					_StrictDecoder.Reset();
					int CharsDecoded = _StrictDecoder.GetChars(buffer, i, len, _CharBuffer, 0, true);
					
					if (CharsDecoded > 0)
					{
						builder.Append(_CharBuffer, 0, CharsDecoded);
						i      += len;
						decoded = true;
						break;
					}
				}
				
				if (NeedMore)
				{
					int remaining = buffer.Length - i;
					_RxTailBuffer = new byte[remaining];
					Buffer.BlockCopy(buffer, i, _RxTailBuffer, 0, remaining);
					break;
				}
				
				if (!decoded)
				{
					if (DisplayMode == TextDisplayMode.PlainText)
					{
						builder.Append('?');
					}
					else if (DisplayMode == TextDisplayMode.Badges)
					{
						FlushText();
						segments.Add(new TextSegment { Text = $"\\x{b:X2}", IsBadge = true });
					}
					else
					{
						builder.Append($"\\x{b:X2}");
					}
					
					i++;
				}
			}
			
			FlushText();
			
			return segments;
		}
		
		public byte[] ParseTransmitText(string text, bool crc = false)
		{
			if (string.IsNullOrEmpty(text))
			{
				return Array.Empty<byte>();
			}
			
			var result = new List<byte>(text.Length + (crc ? 2 : 0));
			
			foreach (Match match in _TransmitRegex.Matches(text))
			{
				if (match.Groups[1].Success)
				{
					string seq = match.Groups[1].Value;
					
					if (seq[0] == 'x')
					{
						byte b = Convert.ToByte(seq.Substring(1), 16);
						result.Add(b);
					}
					else if (char.IsDigit(seq[0]))
					{
						int val = int.Parse(seq);
						
						if (val <= 0xFF)
						{
							result.Add((byte)val);
						}
						else
						{
							result.AddRange(_Encoding.GetBytes("\\" + seq));
						}
					}
					else
					{
						switch (seq[0])
						{
							case 'r':  result.Add((byte)'\r'); break;
							case 'n':  result.Add((byte)'\n'); break;
							case 't':  result.Add((byte)'\t'); break;
							case '0':  result.Add((byte)0x00); break;
							case '\\': result.Add((byte)'\\'); break;
						}
					}
				}
				else if (match.Groups[2].Success)
				{
					result.AddRange(_Encoding.GetBytes(match.Groups[2].Value));
				}
				else if (match.Groups[3].Success)
				{
					result.Add((byte)'\\');
				}
			}
			
			if (crc)
			{
				ushort crc16 = Crc16(result);
				result.Add((byte)(crc16 >> 0));
				result.Add((byte)(crc16 >> 8));
			}
			
			return result.ToArray();
		}
		#endregion
	}
}