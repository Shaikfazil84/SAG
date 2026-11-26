Imports System.Runtime.InteropServices

'----- For BField...
<StructLayout(LayoutKind.Auto)> Public Structure typeDate
    Public Month As Int64
    Public Day As Int64
    Public Year As Int64
End Structure

<StructLayout(LayoutKind.Auto)> Public Structure typeLocation
    Dim Lat As Double
    Dim Lng As Double
    Dim Tvd As Double
End Structure

<StructLayout(LayoutKind.Auto)> Public Structure typeBField
    Dim Dec As Double
    Dim Inc As Double
    Dim Horiz As Double
    Dim Vert As Double
    Dim North As Double
    Dim East As Double
    Dim Total As Double
End Structure

Public Class clsBField

    <DllImport("BField")> Public Shared Function SetFilePath(ByVal sPath As String) As Integer
    End Function

    <DllImport("BField")> Public Shared Function CalcBField(ByVal sFile As String, ByVal tDate As typeDate, ByVal tLocations As typeLocation, ByVal tBase As typeBField, ByVal tStep As typeBField) As Integer
    End Function

End Class
