foreach (DriveInfo d in DriveInfo.GetDrives())
{
    Console.WriteLine("Drive: " + d.Name);
    Console.WriteLine(d.IsReady);
    Console.WriteLine(d.Name);
    Console.WriteLine(d.DriveType);
    Console.WriteLine(d.VolumeLabel);
    Console.WriteLine(  (d.AvailableFreeSpace));
    Console.WriteLine(ToMB(d.TotalFreeSpace));    
    Console.WriteLine(ToMB(d.TotalSize));
}

int ToMB(long bytes)
{
    return (int)(bytes / (1024 * 1024));
}