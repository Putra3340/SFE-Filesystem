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
        public static long FileOffset = SECTOR_SIZE * 1000;  // File/folder starts at sector 1000
        public static long TrashOffset = SECTOR_SIZE * 5000;  // Trash starts at sector 5000 (idk if this right calculation)
        public static long DataOffset = SECTOR_SIZE * 10000;  // File data starts at sector 10000

        // Signature and Version
        public static byte[] SIGNATURE = new byte[] { 0x3A,0xB7,0x19,0x4E };

        // Create SFE Header, we need totalsectors and usedsectors
        public static byte[] CreateSFEHeader(long totalSectors = 0, long freeSectors = 0)
        {
            byte[] header = SIGNATURE; // Signature - 4 bytes
            header = header.Concat(BitConverter.GetBytes((long)totalSectors)).ToArray(); // Total Sectors - 8 bytes
            header = header.Concat(BitConverter.GetBytes((long)freeSectors)).ToArray(); // Total Sectors - 8 bytes
            header = header.Concat(BitConverter.GetBytes((long)TrashOffset)).ToArray(); // Trash Pointer - 8 bytes
            header = header.Concat(BitConverter.GetBytes((long)FileOffset)).ToArray(); // File Pointer - 8 bytes
            header = header.Concat(BitConverter.GetBytes((long)DataOffset)).ToArray(); // Data Pointer - 8 bytes
            header = header.Concat(new byte[SECTOR_SIZE - header.Length]).ToArray(); // Pad to 512 bytes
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
    }
}