namespace CNet.LibC.CType;

public static class Lib
{
    [CNet.LibC.CExport("isalpha", header: "ctype.h")]
    public static int isalpha(int c)
        => (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') ? 1 : 0;

    [CNet.LibC.CExport("isdigit", header: "ctype.h")]
    public static int isdigit(int c)
        => (c >= '0' && c <= '9') ? 1 : 0;

    [CNet.LibC.CExport("isalnum", header: "ctype.h")]
    public static int isalnum(int c)
        => isalpha(c) != 0 || isdigit(c) != 0 ? 1 : 0;

    [CNet.LibC.CExport("isspace", header: "ctype.h")]
    public static int isspace(int c)
        => (c == ' ' || c == '\t' || c == '\n' || c == '\r' || c == '\v' || c == '\f') ? 1 : 0;

    [CNet.LibC.CExport("isupper", header: "ctype.h")]
    public static int isupper(int c)
        => (c >= 'A' && c <= 'Z') ? 1 : 0;

    [CNet.LibC.CExport("islower", header: "ctype.h")]
    public static int islower(int c)
        => (c >= 'a' && c <= 'z') ? 1 : 0;

    [CNet.LibC.CExport("iscntrl", header: "ctype.h")]
    public static int iscntrl(int c)
        => (c >= 0 && c <= 0x1F) || c == 0x7F ? 1 : 0;

    [CNet.LibC.CExport("isgraph", header: "ctype.h")]
    public static int isgraph(int c)
        => (c >= 0x21 && c <= 0x7E) ? 1 : 0;

    [CNet.LibC.CExport("isprint", header: "ctype.h")]
    public static int isprint(int c)
        => (c >= 0x20 && c <= 0x7E) ? 1 : 0;

    [CNet.LibC.CExport("ispunct", header: "ctype.h")]
    public static int ispunct(int c)
    {
        if (isalnum(c) != 0) return 0;
        return isgraph(c) != 0 && c != ' ' ? 1 : 0;
    }

    [CNet.LibC.CExport("isxdigit", header: "ctype.h")]
    public static int isxdigit(int c)
        => (c >= '0' && c <= '9') || (c >= 'a' && c <= 'f') || (c >= 'A' && c <= 'F') ? 1 : 0;

    [CNet.LibC.CExport("tolower", header: "ctype.h")]
    public static int tolower(int c)
        => isupper(c) != 0 ? c - 'A' + 'a' : c;

    [CNet.LibC.CExport("toupper", header: "ctype.h")]
    public static int toupper(int c)
        => islower(c) != 0 ? c - 'a' + 'A' : c;
}

