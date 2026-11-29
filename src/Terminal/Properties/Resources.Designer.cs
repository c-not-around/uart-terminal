namespace Terminal.Properties
{
	using System.Drawing;
	using System.IO;
	using System.Reflection;
	
	internal class Resources
	{
		private static Stream GetStream(string fileName)
		{
			return Assembly.GetExecutingAssembly().GetManifestResourceStream("Terminal.Resources." + fileName);
		}
		
		internal static Icon icon => new Icon(GetStream("icon.ico"));
		internal static Bitmap paste => new Bitmap(GetStream("paste.png"));
		internal static Bitmap copy => new Bitmap(GetStream("copy.png"));
		internal static Bitmap cut => new Bitmap(GetStream("cut.png"));
		internal static Bitmap clear => new Bitmap(GetStream("clear.png"));
		internal static Bitmap save => new Bitmap(GetStream("save.png"));
		internal static Bitmap refresh => new Bitmap(GetStream("refresh.png"));
		internal static Bitmap connect => new Bitmap(GetStream("connect.png"));
		internal static Bitmap disconnect => new Bitmap(GetStream("disconnect.png"));
	}
}