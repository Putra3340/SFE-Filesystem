# Simple File Environment

# Header
- Big Endian

### Sector 0 - Signature, Sector Data, Offset, etc

- `0x000` - SFE Signature `0x3A 0xB7 0x19 0x4E` 0x3A0xB7194E
- `0x004` - Total Sectors (64 bit Unsigned Int)
- `0x044` - Free Sectors (64 bit Unsigned Int)
- `0x084` - Trash Location (64 bit Sector Pointer)
- `0x0C4` - Folder Location (64 bit Sector Pointer)
- `0x104` - Start Data Location (64 bit Sector Pointer)
- `0x144 - 0x200` - Reserved

### Sector 0 - Disk Properties

- `0x000` - Disk Label (UTF-8, 64 bytes)
- `0x040` - Disk UUID (16 bytes)
- `0x050` - File System Version (4 bytes)
- `0x054` - Sector Size in Bytes (32-bit unsigned int)
- `0x058` - Cluster Size in Sectors (32-bit unsigned int)
- `0x05C` - Created Timestamp (64-bit Unix time)
- `0x064` - Modified Timestamp (64-bit Unix time)
- `0x06C` - Owner ID (32-bit unsigned int)
- `0x070` - Flags/Feature Bits (32-bit)
- `0x074` - `0x200` - Reserved for future properties

### Sector 100-5000 File/Folder Structure (We need to set this dynamically)
+----------------------+--------+-----------------------------+
| Field                | Size   | Offset                      |
+----------------------+--------+-----------------------------+
| Type                 | 1 byte | 0x00                        |
| Created Timestamp    | 8 bytes| 0x01 → 0x08                |
| Data Pointer         | 8 bytes| 0x09 → 0x10                |
| Name (UTF-8 padded)  |256 bytes| 0x11 → 0x110 (decimal 17→272) |
| Reserved Padding     | rest   | up to 512 bytes             |
+----------------------+--------+-----------------------------+


### Sector 5000-10000 Trash Audit
- `0x00` - 16 bytes	Original File UUID
- `0x10` - 256 bytes Original Name
- `0x110` - 8 bytes	Original Size
- `0x118` - 8 bytes	Deletion Timestamp
- `0x120` - 8 bytes	Start Cluster (for recovery)
- `0x128 - 0x1FF` Reserved


### Sector 10000-End File Data