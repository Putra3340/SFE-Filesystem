using Microsoft.Win32.SafeHandles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace SFE_Explorer.Utils
{
    public static class DiskHelper
    {
        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        static extern SafeFileHandle CreateFile(
            string lpFileName,
            uint dwDesiredAccess,
            uint dwShareMode,
            IntPtr lpSecurityAttributes,
            uint dwCreationDisposition,
            uint dwFlagsAndAttributes,
            IntPtr hTemplateFile);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool DeviceIoControl(
            SafeFileHandle hDevice,
            uint dwIoControlCode,
            IntPtr lpInBuffer,
            int nInBufferSize,
            out DISK_GEOMETRY lpOutBuffer,
            int nOutBufferSize,
            out int lpBytesReturned,
            IntPtr lpOverlapped);

        [StructLayout(LayoutKind.Sequential)]
        struct DISK_GEOMETRY
        {
            public long Cylinders;
            public MEDIA_TYPE MediaType;
            public int TracksPerCylinder;
            public int SectorsPerTrack;
            public int BytesPerSector;
            public long DiskSize => Cylinders * TracksPerCylinder * SectorsPerTrack * BytesPerSector;
        }

        enum MEDIA_TYPE : int
        {
            Unknown, F5_1Pt2_512, F3_1Pt44_512, F3_2Pt88_512, F3_20Pt8_512,
            F3_720_512, F5_360_512, F5_320_512, F5_320_1024, F5_180_512,
            F5_160_512, RemovableMedia, FixedMedia
        }

        const uint GENERIC_READ = 0x80000000;
        const uint OPEN_EXISTING = 3;
        const uint FILE_SHARE_READ = 1;
        const uint FILE_SHARE_WRITE = 2;
        const uint IOCTL_DISK_GET_DRIVE_GEOMETRY = 0x00070000;

        public static long GetDiskSize(string devicePath)
        {
            using (SafeFileHandle handle = CreateFile(devicePath, GENERIC_READ, FILE_SHARE_READ | FILE_SHARE_WRITE,
                IntPtr.Zero, OPEN_EXISTING, 0, IntPtr.Zero))
            {
                if (handle.IsInvalid)
                    throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());
                DISK_GEOMETRY geometry;
                int bytesReturned;
                bool result = DeviceIoControl(handle, IOCTL_DISK_GET_DRIVE_GEOMETRY, IntPtr.Zero, 0,
                    out geometry, Marshal.SizeOf(typeof(DISK_GEOMETRY)), out bytesReturned, IntPtr.Zero);
                if (!result)
                    throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());
                return geometry.DiskSize;
            }
        }
        public static long GetDynamicVhdTotalSectors(string path)
        {
            var fs = WDisk.fs;
            const int FooterSize = 512;

                // Read footer (always the last 512 bytes)
                fs.Seek(-FooterSize, SeekOrigin.End);

                byte[] footer = new byte[FooterSize];
                fs.ReadExactly(footer);

                long currentSize = ReadBigEndianInt64(footer, 0x28); // CurrentSize offset

                return currentSize / 512;
        }

        private static long ReadBigEndianInt64(byte[] buf, int offset)
        {
            byte[] temp = new byte[8];
            Buffer.BlockCopy(buf, offset, temp, 0, 8);

            if (BitConverter.IsLittleEndian)
                Array.Reverse(temp);

            return BitConverter.ToInt64(temp, 0);
        }

    }
}
