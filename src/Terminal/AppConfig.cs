using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;


namespace Terminal
{
	internal enum AppConfigVariableType
	{
		Boolean,
		Integer,
		Double,
		String,
		IntegerArray
	}
	
	internal class AppConfigVariableInfo
	{
		#region Fields
		private string                _Name;
		private AppConfigVariableType _Type;
		private object                _Default;
		#endregion
		
		#region Ctors
		public AppConfigVariableInfo(string name, AppConfigVariableType type, object def)
		{
			_Name    = name;
			_Type    = type;
			_Default = def;
		}
		#endregion
		
		#region Properties
		public string Name => _Name;
		
		public AppConfigVariableType Type => _Type;
		
		public object Default => _Default;
		#endregion
	}
	
	internal class AppConfig
	{
		#region Fields
		private List<AppConfigVariableInfo> _Valiables;
		private Dictionary<string,object>   _Values;
		#endregion
		
		#region Private
		private string[] StripComments(string[] lines)
		{
			var  cleaned        = new List<string>(lines.Length);
			bool InBlockComment = false;
			
			foreach (string line in lines)
			{
				var  sb       = new StringBuilder(line.Length);
				bool InQuotes = false;
				int  i        = 0;
				
				while (i < line.Length)
				{
					if (InBlockComment)
					{
						if ((i+1) < line.Length && line[i] == '*' && line[i+1] == '/')
						{
							InBlockComment = false;
							i             += 2;
						}
						else
						{
							i++;
						}
					}
					else if (InQuotes)
					{
						if (line[i] == '\\' && (i+1) < line.Length)
						{
							sb.Append(line[i]);
							sb.Append(line[i+1]);
							i += 2;
						}
						else if (line[i] == '"')
						{
							InQuotes = false;
							sb.Append(line[i]);
							i++;
						}
						else
						{
							sb.Append(line[i]);
							i++;
						}
					}
					else
					{
						if (line[i] == '"')
						{
							InQuotes = true;
							sb.Append(line[i]);
							i++;
						}
						else if ((i+1) < line.Length && line[i] == '/' && line[i+1] == '*')
						{
							InBlockComment = true;
							i             += 2;
						}
						else if ((i+1) < line.Length && line[i] == '/' && line[i+1] == '/' && (i == 0 || line[i-1] != ':'))
						{
							break;
						}
						else
						{
							sb.Append(line[i]);
							i++;
						}
					}
				}
				
				cleaned.Add(sb.ToString());
			}
			
			return cleaned.ToArray();
		}
		
		private bool TryParseInteger(string image, ref int value)
		{
			if (String.IsNullOrWhiteSpace(image))
			{
				return false;
			}
			
			image = image.Trim().ToLower();
			
			if (Int32.TryParse(image, NumberStyles.Integer, null, out value))
			{
				return true;
			}
			
			if (image.StartsWith("0x"))
			{
				image = image.Substring(2);
			}
			else if (image.StartsWith("$"))
			{
				image = image.Substring(1);
			}
			else if (image.EndsWith("h"))
			{
				image = image.TrimEnd('h');
			}
			
			return Int32.TryParse(image, NumberStyles.HexNumber, null, out value);
		}
		
		private bool TryParseDouble(string image, ref double value)
		{
			if (String.IsNullOrWhiteSpace(image))
			{
				return false;
			}
			
			image = image.Trim().Replace(',', '.');
			
			return Double.TryParse(image, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
		}
		
		private static bool AreValuesEqual(object a, object b, AppConfigVariableType type)
		{
			if (Object.ReferenceEquals(a, b))
			{
				return true;
			}
			
			if (a == null || b == null)
			{
				return false;
			}
			
			if (type == AppConfigVariableType.IntegerArray && a is int[] A && b is int[] B)
			{
				return A.SequenceEqual(B);
			}
			
			if (type == AppConfigVariableType.Double && a is double da && b is double db)
			{
				if (Double.IsNaN(da) && Double.IsNaN(db))
				{
					return true;
				}
				
				return da.Equals(db);
			}
			
			return a.Equals(b);
		}
		#endregion
		
		#region Ctors
		public AppConfig()
		{
			_Valiables = new List<AppConfigVariableInfo>();
			_Values    = new Dictionary<string,object>();
		}
		
		private AppConfig(IEnumerable<AppConfigVariableInfo> variables, string filename) : this()
		{
			_Valiables.AddRange(variables);
			Parse(File.ReadAllLines(filename));
		}
		#endregion
		
		#region Operators
		public static bool operator ==(AppConfig left, AppConfig right)
		{
			if (Object.ReferenceEquals(left, right))
			{
				return true;
			}
			
			if (Object.ReferenceEquals(left, null) || Object.ReferenceEquals(right, null))
			{
				return false;
			}
			
			return left.Equals(right);
		}
		
		public static bool operator !=(AppConfig left, AppConfig right) => !(left == right);
		#endregion
		
		#region Properties
		public int Count => _Valiables.Count;
		
		public AppConfigVariableInfo this[int n] => _Valiables[n];
		
		public object this[string name]
		{
			get => GetVariableValue(name);
			set => SetVariableValue(name, value);
		}
		#endregion
		
		#region Methods
		public bool AddVariable(AppConfigVariableInfo info)
		{
			if (_Valiables.Exists(v => v.Name == info.Name))
			{
				return false;
			}
			
			_Valiables.Add(info);
			
			return true;
		}
		
		public bool AddVariable(string name, AppConfigVariableType type, object value) => AddVariable(new AppConfigVariableInfo(name, type, value));
		
		public void Parse(string[] lines)
		{
			_Values.Clear();
			
			lines = StripComments(lines);
			
			foreach (var variable in _Valiables)
			{
				var EscName  = Regex.Escape(variable.Name);
				var VarRegex = new Regex($@"^\s*{EscName}\s*=(?<val>.*)", RegexOptions.IgnoreCase);
				var VarType  = variable.Type;
				
				foreach (var line in lines)
				{
					var VarMatch = VarRegex.Match(line);
					
					if (VarMatch.Success)
					{
						string ValueImage = VarMatch.Groups.Count > 1 ? VarMatch.Groups[1].Value.Trim(' ', '\t') : "";
						
						if (VarType != AppConfigVariableType.String)
						{
							ValueImage = ValueImage.ToLower();
						}
						
						switch (VarType)
						{
							case AppConfigVariableType.Boolean:
							{
								if (ValueImage == "true")
								{
									_Values.Add(variable.Name, true);
								}
								else if (ValueImage == "false")
								{
									_Values.Add(variable.Name, false);
								}
							} break;
							
							case AppConfigVariableType.Integer:
							{
								int value = -1;
								if (TryParseInteger(ValueImage, ref value))
								{
									_Values.Add(variable.Name, value);
								}
							} break;
							
							case AppConfigVariableType.Double:
							{
								double value = Double.NaN;
								if (TryParseDouble(ValueImage, ref value))
								{
									_Values.Add(variable.Name, value);
								}
							} break;
							
							case AppConfigVariableType.String:
							{
								if (ValueImage.Length >= 2 && ValueImage.StartsWith("\"") && ValueImage.EndsWith("\""))
								{
									ValueImage = ValueImage.Substring(1, ValueImage.Length - 2).Replace("\\\"", "\"").Replace("\\\\", "\\");
								}
								else if (ValueImage == null)
								{
									ValueImage = "";
								}
								
								_Values.Add(variable.Name, ValueImage);
							} break;
							
							case AppConfigVariableType.IntegerArray:
							{
								string[] images = ValueImage.Split(',');
								
								if (images != null && images.Length > 0)
								{
									List<int> values = new List<int>();
									
									for (int i = 0; i < images.Length; i++)
									{
										int value = -1;
										if (TryParseInteger(images[i], ref value))
										{
											values.Add(value);
										}
									}
									
									int[] ints = values.ToArray();
									
									if (ints != null)
									{
										_Values.Add(variable.Name, ints);
									}
								}
							} break;
						}
						
						break;
					}
				}
				
				if (!_Values.ContainsKey(variable.Name))
				{
					_Values.Add(variable.Name, variable.Default);
				}
				
				VarRegex = null;
			}
		}
		
		public void Open(string filename) => Parse(File.ReadAllLines(filename));
		
		public List<string> Serialize()
		{
			List<string> lines = new List<string>(_Valiables.Count);
			
			foreach (var variable in _Valiables)
			{
				object value = _Values.ContainsKey(variable.Name) ? _Values[variable.Name] : variable.Default;
				string image = "";
				
				if (value != null)
				{
					switch (variable.Type)
					{
						case AppConfigVariableType.Boolean:
						{
							image = ((bool)value) ? "true" : "false";
						} break;
						
						case AppConfigVariableType.Integer:
						{
							image = ((int)value).ToString(CultureInfo.InvariantCulture);
						} break;
						
						case AppConfigVariableType.Double:
						{
							image = ((double)value).ToString(CultureInfo.InvariantCulture);
						} break;
						
						case AppConfigVariableType.String:
						{
							string str = (string)value;
							bool NeedsQuotes = str.Contains("//") ||
											   str.Contains("/*") ||
											   str.Contains("\"") ||
											   (str.Length > 0 && (Char.IsWhiteSpace(str[0]) || Char.IsWhiteSpace(str[str.Length-1])));
							
							image = NeedsQuotes ? "\"" + str.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"" : str;
						} break;
						
						case AppConfigVariableType.IntegerArray:
						{
							image = string.Join(",", (int[])value);
						} break;
					}
				}
				
				lines.Add($"{variable.Name}={image}");
			}
			
			return lines;
		}
		
		public void Save(string filename)
		{
			if (File.Exists(filename))
			{
				AppConfig config = null;
				
				try
				{
					config = new AppConfig(_Valiables, filename);
				}
				catch 
				{
					
				}
				
				if (config != null && config == this)
				{
					return;
				}
			}
			
			File.WriteAllLines(filename, Serialize());
		}
		
		public object GetVariableValue(string name)
		{
			if (_Values.ContainsKey(name))
			{
				return _Values[name];
			}
			
			var info = _Valiables.Find(v => v.Name == name);
			return info?.Default;
		}
		
		public void SetVariableValue(string name, object value)
		{
			var info = _Valiables.Find(v => v.Name == name);
			
			if (info == null)
			{
				throw new KeyNotFoundException($"Variable '{name}' not registred.");
			}
			
			bool IsValid = false; 
			switch (info.Type)
			{
				case AppConfigVariableType.Boolean:	     IsValid = value is bool; break;
				case AppConfigVariableType.Integer:	     IsValid = value is int; break;
				case AppConfigVariableType.Double:	     IsValid = value is double || value is int; break;
				case AppConfigVariableType.String:	     IsValid = value is string || value == null; break;
				case AppConfigVariableType.IntegerArray: IsValid = value is int[]; break;
			}
			
			if (!IsValid)
			{
				throw new ArgumentException($"Incorrect value type for variable '{name}'. Expected {info.Type}.");
			}
			
			_Values[name] = value is int i && info.Type == AppConfigVariableType.Double ? (double)i : value;
		}
		
		public bool GetBoolean(string name) => GetVariableValue(name) is bool val ? val : false;
		
		public int GetInteger(string name) => GetVariableValue(name) is int val ? val : -1;
		
		public double GetDouble(string name) => GetVariableValue(name) is double val ? val : Double.NaN;
		
		public string GetString(string name) => GetVariableValue(name) as string;
		
		public int[] GetIntegerArray(string name) => GetVariableValue(name) as int[];
		
		public bool Equals(AppConfig other)
		{
			if (Object.ReferenceEquals(other, null))
			{
				return false;
			}
			
			if (Object.ReferenceEquals(this, other))
			{
				return true;
			}
			
			if (_Valiables.Count != other._Valiables.Count)
			{
				return false;
			}
			
			foreach (var variable in _Valiables)
			{
				var OtherVar = other._Valiables.Find(v => v.Name == variable.Name);
				if (OtherVar == null || OtherVar.Type != variable.Type)
				{
					return false;
				}
				
				object ValA = GetVariableValue(variable.Name);
				object ValB = other.GetVariableValue(variable.Name);
				
				if (!AreValuesEqual(ValA, ValB, variable.Type))
				{
					return false;
				}
			}
			
			return true;
		}
		
		public override bool Equals(object obj) => Equals(obj as AppConfig);
		
		public override int GetHashCode()
		{
			unchecked
			{
				int hash = 17;
				
				foreach (var variable in _Valiables)
				{
					hash       = hash * 23 + variable.Name.GetHashCode();
					object val = GetVariableValue(variable.Name);
					
					if (val is int[] arr)
					{
						foreach (int item in arr)
						{
							hash = hash * 23 + item.GetHashCode();
						}
					}
					else if (val != null)
					{
						hash = hash * 23 + val.GetHashCode();
					}
				}
				
				return hash;
			}
		}
		#endregion
	}
}