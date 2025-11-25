using SFE_Explorer.ByteModel;
using SFE_Explorer.Utils;
using System;
using System.Collections.Generic;
using System.Text;

namespace SFE_Explorer
{
    // Use this static class always
    public static class WDisk
    {
        public static FileStream fs = null;
        public static string fsPath = string.Empty;
        public static long TotalSectors = 0;
        public static void Initialize(string fspath = "TestDisk/test.vhd")
        {
            if (fs != null)
                throw new Exception("FileStream already initialized!!, use Reinitialize Instead");
            fs = new FileStream(fspath, FileMode.Open, FileAccess.ReadWrite);
            TotalSectors = DiskHelper.GetDynamicVhdTotalSectors(WDisk.fsPath);
            fsPath = fspath;
        }
        public static void Reinitialize(string fspath)
        {
            if (fs != null)
            {
                fs.Flush();
                fs.Close();
                fs.Dispose();
            }
            fs = new FileStream(fspath, FileMode.Open, FileAccess.ReadWrite);
            TotalSectors = DiskHelper.GetDynamicVhdTotalSectors(WDisk.fsPath);
            fsPath = fspath;
        }
        public static void Write(long from, byte[] buffer)
        {
            if(fs == null)
                throw new Exception("FileStream is not initialized!!");
            fs.Position = from;
            fs.Write(buffer, 0, buffer.Length);
        }
        public static void Read(long from, ref byte[] buffer)
        {
            if (fs == null)
                throw new Exception("FileStream is not initialized!!");
            if (from < 0)
                from = 0; // just to be safe
            fs.Position = from;
            fs.ReadExactly(buffer);
        }
        public static void WriteFromSector(long sector, byte[] buffer)
        {
            fs.Position = sector * SFEStruct.SECTOR_SIZE;
            fs.Write(buffer, 0, buffer.Length);
        }
        public static void ReadFromSector(long sector, ref byte[] buffer)
        {
            fs.Position = sector * SFEStruct.SECTOR_SIZE;
            fs.ReadExactly(buffer);
        }
    }
}
