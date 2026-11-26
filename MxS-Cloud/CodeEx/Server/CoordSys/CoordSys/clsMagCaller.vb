Imports VB = Microsoft.VisualBasic

Public Class clsMagCaller

    '----- For BField...
    Private mdMagDate As Date

    Private mdGeoLat As Double
    Private mdGeoLng As Double
    Private mdMslTvd As Double

    Private mdDeclination As Double
    Private mdDip As Double
    Private mdHorizontalComponent As Double
    Private mdVerticalComponent As Double
    Private mdNorthComponent As Double
    Private mdEastComponent As Double
    Private mdFieldStrength As Double

    Private msFileName As String

    Public WriteOnly Property FileName() As String

        Set(ByVal value As String)
            msFileName = value
        End Set

    End Property

    Public WriteOnly Property MagDate() As Date

        Set(ByVal Value As Date)
            mdMagDate = Value
        End Set

    End Property

    Public WriteOnly Property MslTvd() As Double

        Set(ByVal Value As Double)
            mdMslTvd = Value
        End Set

    End Property

    Public WriteOnly Property GeoLat() As Double

        Set(ByVal Value As Double)
            mdGeoLat = Value
        End Set

    End Property

    Public WriteOnly Property GeoLng() As Double

        Set(ByVal Value As Double)
            mdGeoLng = Value
        End Set

    End Property

    Public ReadOnly Property FieldStrength() As Double

        Get
            FieldStrength = mdFieldStrength
        End Get

    End Property

    Public ReadOnly Property Declination() As Double

        Get
            Declination = mdDeclination
        End Get

    End Property

    Public ReadOnly Property Dip() As Double

        Get
            Dip = mdDip
        End Get

    End Property

    Public ReadOnly Property VerticalComponent() As Double

        Get
            VerticalComponent = mdVerticalComponent
        End Get

    End Property

    Public ReadOnly Property HorizontalComponent() As Double

        Get
            HorizontalComponent = mdHorizontalComponent
        End Get

    End Property

    Public ReadOnly Property NorthComponent() As Double

        Get
            NorthComponent = mdNorthComponent
        End Get

    End Property

    Public ReadOnly Property EastComponent() As Double

        Get
            EastComponent = mdEastComponent
        End Get

    End Property

    Public Function Calculate() As Integer

        'Dim PF As New clsPathFunctions

        Dim nResult As Integer

        Dim sFileName As String
        Dim sFilePath As String

        Dim tDate As typeDate
        Dim tLocation As typeLocation
        Dim tBase As typeBField
        Dim tStep As typeBField

        Dim datModel As Date
        Dim nYear As Integer
        Dim sTemp As String
        Dim lDaysBetween As Long

        'On Error GoTo ERR_CalcMagDec

        '----- Get the model file path and file name.
        sFilePath = My.Application.Info.DirectoryPath & "\COORDSYS"
        sFileName = msFileName

        '----- Set the path for the model files.
        nResult = clsBField.SetFilePath(sFilePath)
        If nResult <> 0 Then
            Err.Raise(nResult, , "An Error has occured in the BField.dll - SetFilePath function.")
        End If

        '----- Load up the input structures.
        tDate.Month = Month(mdMagDate)
        tDate.Day = Day(mdMagDate)
        tDate.Year = Year(mdMagDate)

        tLocation.Lat = mdGeoLat
        tLocation.Lng = mdGeoLng
        tLocation.Tvd = mdMslTvd

        '----- If the model date is older than the date provided 'm_datDate' then extrapolate...

        '----- First calculate the end of year date for the model file. Assume that last two digits
        '----- of the file name (before the extension) is the year of the model.
        sTemp = Left(sFileName, InStr(sFileName, ".") - 1)
        sTemp = Right(sTemp, 2)
        nYear = CInt(sTemp)

        '----- Assume a pivot date of 1967 i.e. if yy < 67 then the century is 2000 not 1900.
        If nYear < 67 Then
            nYear = nYear + 2000
        Else
            nYear = nYear + 1900
        End If

        '----- So the end of year date is...
        datModel = CDate(Format("31/DEC/" & nYear))

        If datModel < mdMagDate Then

            '----- Calculate the days between the two dates.
            lDaysBetween = (mdMagDate.Date - datModel.Date).TotalDays

            '----- Load up the input structures.
            tDate.Month = Month(datModel)
            tDate.Day = VB.Day(datModel)
            tDate.Year = Year(datModel)

            '----- Calculate the Magnetic Declination.
            nResult = clsBField.CalcBField(sFileName, tDate, tLocation, tBase, tStep)
            If nResult <> 0 Then
                Err.Raise(nResult, , "An Error has occured in the BField.dll - CalcBField function.")
            End If

            '----- Extrapolate the step now based on the days between the two dates.
            tBase.Dec = tBase.Dec + (tStep.Dec / 60 / 365.25) * lDaysBetween
            tBase.East = tBase.East + (tStep.East / 365.25) * lDaysBetween
            tBase.Horiz = tBase.Horiz + (tStep.Horiz / 365.25) * lDaysBetween
            tBase.Inc = tBase.Inc + (tStep.Inc / 60 / 365.25) * lDaysBetween
            tBase.North = tBase.North + (tStep.North / 365.25) * lDaysBetween
            tBase.Total = tBase.Total + (tStep.Total / 365.25) * lDaysBetween
            tBase.Vert = tBase.Vert + (tStep.Vert / 365.25) * lDaysBetween

        Else

            '----- Calculate the Magnetic Declination.
            nResult = clsBField.CalcBField(sFileName, tDate, tLocation, tBase, tStep)
            If nResult <> 0 Then
                Err.Raise(nResult, , "An Error has occured in the BField.dll - CalcBField function.")
            End If

        End If

        '----- Set the output properties...
        mdDeclination = tBase.Dec
        mdDip = tBase.Inc
        mdHorizontalComponent = tBase.Horiz
        mdVerticalComponent = tBase.Vert
        mdNorthComponent = tBase.North
        mdEastComponent = tBase.East
        mdFieldStrength = tBase.Total

CONT_CalcMagDec:

        Return nResult
        On Error GoTo 0
        Exit Function

ERR_CalcMagDec:

        MsgBox(Err.Number & " " & Err.Description & vbCrLf)
        Resume CONT_CalcMagDec

    End Function

End Class
