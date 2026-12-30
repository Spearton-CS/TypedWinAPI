namespace TypedWinAPI.Kernel32;

partial struct FindData
{
    public FindData(
        FileAttributes fileAttributes,
        FileTime creationTime,
        FileTime lastAccessTime,
        FileTime lastWriteTime,
        uint fileSizeHigh,
        uint fileSizeLow)
    {
        FileAttributes = fileAttributes;
        CreationTime = creationTime;
        LastAccessTime = lastAccessTime;
        LastWriteTime = lastWriteTime;
        FileSizeHigh = fileSizeHigh;
        FileSizeLow = fileSizeLow;
    }
}