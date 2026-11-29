using System.Windows.Forms;


namespace Terminal
{
	internal static class Message
	{
		public static void Info(string text) => MessageBox.Show(text, "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
		public static void Warning(string text) => MessageBox.Show(text, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
		public static void Error(string text) => MessageBox.Show(text, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
	}
}