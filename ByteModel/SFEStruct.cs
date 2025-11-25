using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SFE_Explorer.ByteModel
{
    public static class SFEStruct
    {
        public static int SECTOR_SIZE = 512;

        public static int FILE_SECTORS_LOCATION = 100; // File starts at sector 100
        public static long FileOffset = FILE_SECTORS_LOCATION * SECTOR_SIZE; // File Offset in bytes
        public static int TRASH_SECTORS_LOCATION = 5000; // Trash starts at sector 5000
        public static long TrashOffset = TRASH_SECTORS_LOCATION * SECTOR_SIZE; // Trash Offset in bytes
        public static int DATA_SECTORS_LOCATION = 10000; // Data starts at sector 10000
        public static long DataOffset = DATA_SECTORS_LOCATION * SECTOR_SIZE; // Data Offset in bytes

        // Signature and Version
        public static byte[] SIGNATURE = new byte[] { 0x3A,0xB7,0x19,0x4E };

        // Create SFE Header, we need totalsectors and usedsectors
        public static byte[] CreateSFEHeader(long totalSectors = 0, long freeSectors = 0)
        {
            byte[] header = SIGNATURE; // Signature - 4 bytes
            header = header.Concat(ToBigEndian(totalSectors)).ToArray(); // Total Sectors - 8 bytes
            header = header.Concat(ToBigEndian(freeSectors)).ToArray(); // Total Sectors - 8 bytes TODO: Calculate free sectors
            header = header.Concat(ToBigEndian(TrashOffset)).ToArray(); // Trash Pointer - 8 bytes
            header = header.Concat(ToBigEndian(FileOffset)).ToArray(); // File Pointer - 8 bytes
            header = header.Concat(ToBigEndian(DataOffset)).ToArray(); // Data Pointer - 8 bytes
            header = header.Concat(Pad(header.Length)).ToArray(); // Pad to 512 bytes
            return header;
        }
        public static bool IsSFEHeader(byte[] sector)
        {
            if (sector.Length < 4) return false;
            for (int i = 0; i < SIGNATURE.Length; i++)
            {
                if (sector[i] != SIGNATURE[i]) return false;
            }
            return true;
        }
        public static byte[] ToBigEndian(long value)
        {
            byte[] temp = BitConverter.GetBytes(value);
            if (BitConverter.IsLittleEndian)
                Array.Reverse(temp);
            return temp;
        }
        public static byte[] Pad(int length)
        {
            int pad = SECTOR_SIZE - length;
            byte[] fill = Enumerable.Repeat((byte)0xFF, pad).ToArray();
            return fill;
        }
    }
}