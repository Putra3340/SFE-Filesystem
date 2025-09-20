# Simple File Environment

# Header
- Big Endian

### Sector 1 - Signature, Sector Data, Offset, etc

- `0x000` - SFE Signature `0x3A 0xB7 0x19 0x4E` 0x3A0xB7194E
- `0x004` - Total Sectors (64 bit Unsigned Int)
- `0x044` - Free Sectors (64 bit Unsigned Int)
- `0x084` - Trash Location (64 bit Sector Pointer)
- `0x0C4` - Folder Location (64 bit Sector Pointer)
- `0x104` - Start Data Location (64 bit Sector Pointer)
- `0x144 - 0x200` - Reserved

### Sector 2 - Disk Properties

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

### Sector 1000-5000 File/Folder Structure (We need to set this dynamically)
- `0x00	` - 1 byte	Type (0x00 = file, 0x01 = folder)
- `0x01	` - 1 byte	Flags (bitmask: read-only, hidden, system, compressed, encrypted, etc.)
- `0x02	` - 2 bytes	Permissions (UNIX-like rwx bits or custom)
- `0x04	` - 8 bytes	Created Timestamp (Unix time)
- `0x0C	` - 8 bytes	Modified Timestamp (Unix time)
- `0x14	` - 8 bytes	Accessed Timestamp (Unix time)
- `0x1C	` - 8 bytes	File Size in Bytes (uint64)
- `0x24	` - 8 bytes	Start Cluster (first cluster pointer)
- `0x2C	` - 8 bytes	Parent Folder Sector (to trace hierarchy)
- `0x34	` - 16 bytes File UUID (for cross-check and unique tracking)
- `0x44	` - 256 bytes Name (UTF-8, null-terminated, max ~255 chars)
- `0x144` - 16 bytes Checksum / Hash (MD5/SHA1 partial)
- `0x154 - 0x1FF` ~ 108 bytes	Reserved (future attributes, ACLs, tags, etc.)

### Sector 5000-7000 Trash Audit
- `0x00` - 16 bytes	Original File UUID
- `0x10` - 256 bytes Original Name
- `0x110` - 8 bytes	Original Size
- `0x118` - 8 bytes	Deletion Timestamp
- `0x120` - 8 bytes	Start Cluster (for recovery)
- `0x128 - 0x1FF` Reserved

### Sector 7000-10000 Unknown

### Sector 10000-End File Data