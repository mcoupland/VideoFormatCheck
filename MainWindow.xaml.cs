using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;

using Path = System.IO.Path;

namespace VideoFormatCheck
{
	/// <summary>
	/// Interaction logic for MainWindow.xaml
	/// </summary>
	public partial class MainWindow : Window
	{
		public MainWindow()
		{
			InitializeComponent();

			MediaInfo.MediaInfo mi = new MediaInfo.MediaInfo();
			foreach(string file in Directory.EnumerateFiles(@"G:\Videos\Old Movies", "*", SearchOption.AllDirectories))
			{
				mi.Open(file);
				string format = mi.Get(MediaInfo.StreamKind.General, 0, "Format");
				string videoCodec = mi.Get(MediaInfo.StreamKind.Video, 0, "Format");
				mi.Close();
				string normalizedFile = $"{NormalizeToPascalCase(Path.GetFileNameWithoutExtension(file))}{Path.GetExtension(file)}";
				Debug.WriteLine($"File: {normalizedFile}\t\tFormat: {format}\t\tCodec: {videoCodec}");
			}
		}

		public string NormalizeToPascalCase(string input)
		{
			string cleaned = Regex.Replace(input, @"[^a-zA-Z0-9 ]+", " ");
			cleaned = Regex.Replace(cleaned, @"\s+", " ").Trim();
			TextInfo textInfo = CultureInfo.InvariantCulture.TextInfo;

			return string.Join(" ",
				cleaned
			   .Split(' ', (char)StringSplitOptions.RemoveEmptyEntries)
			   .Select(word => textInfo.ToTitleCase(word.ToLower()))
			);
		}
	}
}
