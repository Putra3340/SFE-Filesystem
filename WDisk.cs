using SFE_Explorer.ByteModel;
using SFE_Explorer.Utils;
using System;
using System.Collections.Generic;
using System.Diagnostics;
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
                from = 0;

            // If beyond file size → return zeros
            if (from >= fs.Length)
            {
                Array.Clear(buffer, 0, buffer.Length);
                return;
            }

            fs.Position = from;

            int read = fs.Read(buffer, 0, buffer.Length);

            // If only partial data exists → zero-pad
            if (read < buffer.Length)
                Array.Clear(buffer, read, buffer.Length - read);
        }

        public static void WriteFromSector(long sector, byte[] buffer)
        {
            fs.Position = sector * SFEStruct.SECTOR_SIZE;
            fs.Write(buffer, 0, buffer.Length);
        }
        public static void ReadFromSector(long sector, ref byte[] buffer)
        {
            long offset = sector * SFEStruct.SECTOR_SIZE;

            // If reading beyond current file length → zero-fill
            if (offset >= fs.Length)
            {
                Array.Clear(buffer, 0, buffer.Length);
                return;
            }

            fs.Position = offset;

            int read = fs.Read(buffer, 0, buffer.Length);

            // If partial read, fill the remaining bytes with zero
            if (read < buffer.Length)
                Array.Clear(buffer, read, buffer.Length - read);
        }
        public static void CreateNewFile(string filename, byte[] data,bool isFolder = false) // with data
        {
            if (fs == null)
                throw new Exception("FileStream is not initialized!!");

            // We check the file sectors first
            byte[] buffer = new byte[32];
            long sectortowrite = SFEStruct.FILE_SECTORS_LOCATION;
            long dataend = 0;

            // Find free data sector
            while (true)
            {
                ReadFromSector(sectortowrite, ref buffer);

                if (buffer[0] != 0)
                {
                    dataend = SFEStruct.ReadDataEnd(buffer);
                    Debug.WriteLine($"Sector {sectortowrite} has files allocated, last data end is {dataend:X8}");
                    sectortowrite++;
                }
                else
                {
                    break; // free sector found
                }
            }

            // Compute actual end offset
            long dataendabsolute = dataend + data.Length;

            // Write the file's raw data
            Write(dataend, data);

            // Write the file entry
            WriteFromSector(
                sectortowrite,
                SFEStruct.CreateFileEntry(filename, dataend, dataendabsolute, isFolder)
            );

            Debug.WriteLine($"File Successfully Created on {sectortowrite} Sectors, and data is start {dataend}");
        }
    }
}
