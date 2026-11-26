using System.Runtime.InteropServices;

namespace Cazandra
{

    static class modDeclare
    {

        [DllImport("kernel32", EntryPoint = "GetSystemDirectoryA")]
        public static extern int GetSystemDirectory(string lpBuffer, int nSize);
        [DllImport("kernel32", EntryPoint = "GetWindowsDirectoryA")]
        public static extern int GetWindowsDirectory(string lpBuffer, int nSize);

        // UPGRADE_ISSUE: Declaring a parameter 'As Any' is not supported. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="FAE78A8D-8978-4FD4-8208-5B7324A8F795"'
        // Public Declare Function BitGet Lib "QPRO32.DLL" (ByRef flags As Any, ByVal Bit As Integer) As Integer
        // UPGRADE_ISSUE: Declaring a parameter 'As Any' is not supported. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="FAE78A8D-8978-4FD4-8208-5B7324A8F795"'
        // Public Declare Function BitSet Lib "QPRO32.DLL" (ByRef flags As Any, ByVal Bit As Integer, ByVal BOOL As Integer) As Integer
        // Public Declare Function Exist Lib "QPRO32.DLL" (ByVal FileSpec As String) As Integer
        // Public Function MaxInt(ByVal Value1 As Integer, ByVal Value2 As Integer) As Integer
        // If (Value1 > Value2) Then
        // MaxInt = Value1
        // Else
        // MaxInt = Value2
        // End If
        // End Function
        // Public Function MinInt(ByVal Value1 As Integer, ByVal Value2 As Integer) As Integer
        // If (Value1 < Value2) Then
        // MinInt = Value1
        // Else
        // MinInt = Value2
        // End If
        // End Function

        // Public Function QPTrim(ByVal Work As String) As String
        // Dim chars As Char()
        // Dim i As Integer
        // Dim temp As Integer
        // Dim sLength As Integer
        // sLength = -1
        // chars = Work.Trim().ToCharArray()
        // For i = 0 To chars.Length - 1
        // temp = AscW(chars(i))
        // If temp = 0 And sLength < 0 Then
        // sLength = i
        // End If
        // Next
        // If (sLength > 0) Then
        // QPTrim = Work.Substring(0, sLength)
        // Else
        // QPTrim = Work
        // End If
        // End Function

        [DllImport("advapi32.dll", EntryPoint = "GetUserNameA")]
        public static extern int GetUserName(string lpBuffer, ref int nSize);

        [DllImport("user32")]
        public static extern int SetWindowPos(int hWnd, int hWndInsertAfter, int x, int y, int cx, int cy, int wFlags);

    }
}