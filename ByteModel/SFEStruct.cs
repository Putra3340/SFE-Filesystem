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
        public static int PAGE_SIZE = 4096;
        public static int BLOCK_SIZE = 65536;
        public static long MAX_LBA = 0xFFFFFFFF; // 2TB limit for LBA addressing
        public static int MAX_PBA = 0x3FFFFF;   // 4M blocks limit for PBA addressing
        // SFE Header Offsets
        public static int OFFSET_SIGNATURE = 0x00;      // 4 bytes
        public static int OFFSET_VERSION = 0x04;        // 4 bytes
        public static int OFFSET_TOTAL_BLOCKS = 0x08;   // 4 bytes
        public static int OFFSET_USED_BLOCKS = 0x0C;    // 4 bytes
        public static int OFFSET_FREE_BLOCKS = 0x10;    // 4 bytes
        public static int OFFSET_BLOCK_SIZE = 0x14;     // 4 bytes
        public static int OFFSET_PAGE_SIZE = 0x18;      // 4 bytes
        public static int OFFSET_SECTOR_SIZE = 0x1C;    // 4 bytes
        public static int OFFSET_RESERVED = 0x20;       // 32 bytes reserved for future use
        // Signature and Version
        public static byte[] SIGNATURE = new byte[] { 0x3A,0xB7,0x19,0x4E }; // "SFEH" in ASCII
        public static uint VERSION_1 = 0x00010000; // Version
    }
}