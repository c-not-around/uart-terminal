using System.Text;


namespace Terminal
{
	internal class EncodingProvider
	{
		private Encoding _Encoding;
		private string   _Description;
		
		public EncodingProvider(Encoding encoding, string description)
		{
			_Encoding    = encoding;
			_Description = description;
		}
		
		public Encoding Encoding => _Encoding;
		
		public override string ToString() => _Description;
	}
}