namespace TypedWinAPI.Kernel32;

partial struct WIN32_FIND_DATAW
{
    public WIN32_FIND_DATAW(
        FileAttributes dwFileAttributes,
        FILETIME ftCreationTime,
        FILETIME ftLastAccessTime,
        FILETIME ftLastWriteTime,
        uint nFileSizeHigh,
        uint nFileSizeLow)
    {
        this.dwFileAttributes = dwFileAttributes;
        this.ftCreationTime = ftCreationTime;
        this.ftLastAccessTime = ftLastAccessTime;
        this.ftLastWriteTime = ftLastWriteTime;
        this.nFileSizeHigh = nFileSizeHigh;
        this.nFileSizeLow = nFileSizeLow;
    }
}