using System;
using System.IO.Pipes;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;


namespace Terminal
{
	internal class PipeServer : IDisposable
	{
		#region Fields
		private const    string                  _PipeName = "UartTerminalControlPipe";
		private readonly CancellationTokenSource _Cts      = new CancellationTokenSource();
		private readonly SynchronizationContext  _UiContext;
		private readonly Action<string>          _ClosePortAction;
		private readonly Action<string>          _OpenPortAction;
		#endregion
		
		#region Private
		private void ListenLoop(CancellationToken token)
		{
			var utf8 = new UTF8Encoding(false);
			
			while (!token.IsCancellationRequested)
			{
				try
				{
					using (var server = new NamedPipeServerStream(_PipeName, PipeDirection.InOut, 1, PipeTransmissionMode.Byte, PipeOptions.None))
					{
						using (token.Register(() => { try { server.Close(); } catch { } }))
						{
							server.WaitForConnection();
						}
						
						if (token.IsCancellationRequested)
						{
							break;
						}
						
						byte[] buffer = new byte[1024];
						int    count  = server.Read(buffer, 0, buffer.Length);
						
						if (count > 0)
						{
							string command  = utf8.GetString(buffer, 0, count).Trim();
							string response = ProcessCommand(command.ToUpperInvariant());
							
							byte[] bytes = utf8.GetBytes(response + "\n");
							server.Write(bytes, 0, bytes.Length);
							server.Flush();
							server.WaitForPipeDrain();
						}
					}
				}
				catch (Exception)
				{
					if (!token.IsCancellationRequested)
					{
						Thread.Sleep(200);
					}	
				}
			}
		}
		
		private string ProcessCommand(string command)
		{
			Regex CmdRegex = new Regex(@"^\s*(?<cmd>.*)\s*=(?<par>.*)", RegexOptions.IgnoreCase);
			Match CmdMatch = CmdRegex.Match(command);
			
			if (CmdMatch.Success)
			{
				string Command = CmdMatch.Groups.Count > 1 ? CmdMatch.Groups[1].Value.Trim(' ', '\t').ToUpper() : "";
				string Params  = CmdMatch.Groups.Count > 2 ? CmdMatch.Groups[2].Value.Trim(' ', '\t').ToUpper() : "";
				
				if (!String.IsNullOrEmpty(Command))
				{
					try
					{
						switch (Command)
						{
							case "CLOSE":
							{
								ExecuteOnMainThread(() => _ClosePortAction(Params));
								return "OK";
							}
							
							case "OPEN":
							{
								ExecuteOnMainThread(() => _OpenPortAction(Params));
								return "OK";
							}
							
							default:
							{
								return "UNKNOWN_COMMAND_ERROR";
							}
						}
					}
					catch (Exception ex)
					{
						return $"COMMAND_EXECUTE_ERROR: {ex.Message}";
					}
				}
			}
			
			return $"COMMAND_FORMAT_ERROR: '{command}'";
		}
		
		private void ExecuteOnMainThread(Action action)
		{
			if (_UiContext != null)
			{
				_UiContext.Send(_ => action(), null);
			}
			else
			{
				action();
			}
		}
		#endregion
		
		#region Ctors
		public PipeServer(Action<string> OnClose, Action<string> OnOpen)
		{
			_ClosePortAction = OnClose;
			_OpenPortAction  = OnOpen;
			_UiContext       = SynchronizationContext.Current; 
		}
		#endregion
		
		#region Methods
		public void Start()
		{
			var thread = new Thread(() => ListenLoop(_Cts.Token))
			{
				IsBackground = true,
				Name         = "PipeCommandServerThread"
			};
			
			thread.Start();
		}
		
		public void Dispose()
		{
			_Cts.Cancel();
			_Cts.Dispose();
		}
		#endregion
	}
}