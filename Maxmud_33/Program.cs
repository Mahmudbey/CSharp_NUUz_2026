using System.Diagnostics;

string video = @"C:\Users\Max\Documents\Asosiy\Media\Attention.mp4";
string rasm = @"C:\Users\Max\Documents\Asosiy\Media\Image\Lab_logo.jpg";

string dastur = @"C:\Users\Max\AppData\Roaming\Telegram Desktop\Telegram_Ofis.exe";

Process.Start(new ProcessStartInfo
{
    FileName = dastur,
    UseShellExecute = true
});
