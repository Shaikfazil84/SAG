Imports System.Linq
Imports Sperry.MxS.CoordSys.ThirdPartyWrapper.Wrapper
Imports Sperry.MxS.CoordSys.ThirdPartyWrapper

Public Class clsMagCalc

    'Private mdMagSource As String
    Private mdWgsLat As Double
    Public Property WgsLat() As Double
        Get
            WgsLat = mdWgsLat
        End Get
        Set(ByVal Value As Double)
            mdWgsLat = Value
        End Set
    End Property
    Private mdWgsLng As Double
    Public Property WgsLng() As Double
        Get
            WgsLng = mdWgsLng
        End Get
        Set(ByVal Value As Double)
            mdWgsLng = Value
        End Set
    End Property

    Public Sub New(ByVal sCoordSysPath As String)
        If System.IO.Directory.Exists(sCoordSysPath) = False Then
            'MsgBox("CoordSys data folder: " + sCoordSysPath + " does not exist!")
            Return
            'Throw New System.Exception("CoordSys data folder: " + sCoordSysPath + " does not exist!"s)
        End If
        CS_altdr(sCoordSysPath)
        gsCoordSysPath = sCoordSysPath
    End Sub

    Public WriteOnly Property CoordSysPath() As String
        Set(ByVal value As String)
            gsCoordSysPath = value
        End Set
    End Property

    Public WriteOnly Property CoordSys() As String
        Set(ByVal value As String)
            gsCoordSys = value
        End Set
    End Property

    Private msMagModel As String
    Public WriteOnly Property MagModel() As String
        Set(ByVal value As String)
            msMagModel = value
        End Set
    End Property

    Private mdMagDate As Date
    Public WriteOnly Property MagDate() As Date
        Set(ByVal Value As Date)
            mdMagDate = Value
        End Set
    End Property

    Private mdMslTvd As Double
    Public WriteOnly Property MslTvd() As Double
        Set(ByVal Value As Double)
            mdMslTvd = Value
        End Set
    End Property

    Private mdMapLat As Double
    Public Property MapLat() As Double
        Get
            MapLat = mdMapLat
        End Get
        Set(ByVal Value As Double)
            mdMapLat = Value
        End Set
    End Property

    Private mdMapDep As Double
    Public Property MapDep() As Double
        Get
            MapDep = mdMapDep
        End Get
        Set(ByVal Value As Double)
            mdMapDep = Value
        End Set
    End Property

    Private mdGeoLat As Double
    Public Property GeoLat() As Double
        Get
            GeoLat = mdGeoLat
        End Get
        Set(ByVal Value As Double)
            mdGeoLat = Value
        End Set
    End Property

    Private mdGeoLng As Double
    Public Property GeoLng() As Double
        Get
            GeoLng = mdGeoLng
        End Get
        Set(ByVal Value As Double)
            mdGeoLng = Value
        End Set
    End Property

    Private mdMagFieldStrength As Double
    Public ReadOnly Property MagFieldStrength() As Double
        Get
            MagFieldStrength = mdMagFieldStrength
        End Get
    End Property

    Private mdMagDip As Double
    Public ReadOnly Property MagDip() As Double
        Get
            MagDip = mdMagDip
        End Get
    End Property

    Private mdMagDeclination As Double
    Public ReadOnly Property MagDeclination() As Double
        Get
            MagDeclination = mdMagDeclination
        End Get
    End Property

    Private mdMagVerticalComponent As Double
    Public ReadOnly Property MagVerticalComponent() As Double
        Get
            MagVerticalComponent = mdMagVerticalComponent
        End Get
    End Property

    Private mdMagHorizontalComponent As Double
    Public ReadOnly Property MagHorizontalComponent() As Double
        Get
            MagHorizontalComponent = mdMagHorizontalComponent
        End Get
    End Property

    Private mdMagNorthComponent As Double
    Public ReadOnly Property MagNorthComponent() As Double
        Get
            MagNorthComponent = mdMagNorthComponent
        End Get
    End Property

    Private mdMagEastComponent As Double
    Public ReadOnly Property MagEastComponent() As Double

        Get
            MagEastComponent = mdMagEastComponent
        End Get

    End Property

    Private mlMagChecksumInsite5 As Integer
    Public ReadOnly Property MagChecksumInsite5() As Integer
        Get
            MagChecksumInsite5 = mlMagChecksumInsite5
        End Get
    End Property

    Private mlMagChecksumInsite6 As Integer
    Public ReadOnly Property MagChecksumInsite6() As Integer
        Get
            MagChecksumInsite6 = mlMagChecksumInsite6
        End Get
    End Property

    Private msGridDescription As String
    Public ReadOnly Property GridDescription() As String
        Get
            GridDescription = msGridDescription
        End Get
    End Property

    Private msGridSource As String
    Public ReadOnly Property GridSource() As String
        Get
            GridSource = msGridSource
        End Get
    End Property

    Private msGridProjectionName As String
    Public ReadOnly Property GridProjectionName() As String
        Get
            GridProjectionName = msGridProjectionName
        End Get
    End Property

    Private msGridDatumName As String
    Public ReadOnly Property GridDatumName() As String
        Get
            GridDatumName = msGridDatumName
        End Get
    End Property

    Private msGridSpheroidName As String
    Public ReadOnly Property GridEllipsoidName() As String
        Get
            GridEllipsoidName = msGridSpheroidName
        End Get
    End Property

    Private mnHemisphere As Integer
    Public ReadOnly Property Hemisphere() As Short
        Get
            Hemisphere = mnHemisphere
        End Get
    End Property

    Private mdCentralMeridian As Double
    Public Property CentralMeridian() As Double
        Get
            CentralMeridian = mdCentralMeridian
        End Get
        Set(ByVal Value As Double)
            mdCentralMeridian = Value
        End Set
    End Property

    Private mdFalseEasting As Double
    Public ReadOnly Property FalseEasting() As Double
        Get
            FalseEasting = mdFalseEasting
        End Get
    End Property

    Private mdFalseNorthing As Double
    Public ReadOnly Property FalseNorthing() As Double
        Get
            FalseNorthing = mdFalseNorthing
        End Get
    End Property

    Private mdLatitudeOrigin As Double
    Public ReadOnly Property LatitudeOrigin() As Double
        Get
            LatitudeOrigin = mdLatitudeOrigin
        End Get
    End Property

    Private mdLongitudeOrigin As Double
    Public ReadOnly Property LongitudeOrigin() As Double
        Get
            LongitudeOrigin = mdLongitudeOrigin
        End Get
    End Property

    Private mdScaleReduction As Double
    Public ReadOnly Property ScaleReduction() As Double
        Get
            ScaleReduction = mdScaleReduction
        End Get
    End Property

    Private mdEquatorialRadius As Double
    Public ReadOnly Property EquatorialRadius() As Double
        Get
            EquatorialRadius = mdEquatorialRadius
        End Get
    End Property

    Private mdInverseFlattening As Double
    Public ReadOnly Property InverseFlattening() As Double
        Get
            InverseFlattening = mdInverseFlattening
        End Get
    End Property

    Private mdEccentricitySquared As Double
    Public ReadOnly Property EccentricitySquared() As Double
        Get
            EccentricitySquared = mdEccentricitySquared
        End Get
    End Property

    Private mdPolarRadius As Double
    Public ReadOnly Property PolarRadius() As Double
        Get
            PolarRadius = mdPolarRadius
        End Get
    End Property

    Private mdGridConvergence As Double
    Public ReadOnly Property GridConvergence() As Double
        Get
            GridConvergence = mdGridConvergence
        End Get
    End Property

    Private mdGridScaleFactor As Double
    Public ReadOnly Property GridScaleFactor() As Double
        Get
            GridScaleFactor = mdGridScaleFactor
        End Get
    End Property

    Private msOldCoordSys As String
    Public WriteOnly Property OldCoordSys() As String
        Set(ByVal Value As String)
            msOldCoordSys = Value
        End Set
    End Property

    Public Sub CalculateCoordinateParameters()
        Try
            System.Diagnostics.Debug.Print("Sub CalculateCoordinateParameters gsCoordSys: " + gsCoordSys)
            Dim bResult As Boolean = GetCoordStuff(gsCoordSys, msGridDescription, msGridSource, msGridProjectionName, msGridDatumName, msGridSpheroidName, mnHemisphere, mdCentralMeridian, mdLongitudeOrigin, mdLatitudeOrigin, mdFalseNorthing, mdFalseEasting, mdScaleReduction, mdEquatorialRadius, mdPolarRadius, mdInverseFlattening, mdEccentricitySquared)
        Catch ex As Exception
            'MsgBox(gsCoordSys & " is not supported" & vbCrLf)
            'Throw New System.Exception("An exception has occurred in CoordSys Sub CalculateCoordinateParameters: " + gsCoordSys + "is not supported" + ex.Message)
        End Try

    End Sub

    Private Function GetCoordStuff(ByVal sCoordSys As String, ByRef sDescription As Object, _
                     ByRef sSource As String, ByRef sProjection As String, ByRef sDatum As String, _
                     ByRef sSpheroid As String, ByRef nHemisphere As Short, ByRef dCMeridian As Double, _
                     ByRef dOriginLng As Double, ByRef dOriginLat As Double, ByRef dFalseLat As Double, _
                     ByRef dFalseDep As Double, ByRef dScale As Double, ByRef dEquRad As Double, _
                     ByRef dPolRad As Double, ByRef dInvFlat As Double, ByRef dEccSqrd As Double) As Boolean

        Dim nResult As Short

        Dim lCurPos As Integer

        Dim dCMOffset As Double
        Dim dConvert As Double

        Dim sSystem As String
        Dim sUnits As String

        Dim cs_def As typeCoordSys = Nothing
        Dim dt_def As typeDatum = Nothing
        Dim el_def As typeSpheroid = Nothing

        Select Case Left(sCoordSys, 3)

            '----- undefined coodinate system
            Case "", "Und"
                Return False
                Exit Function

                '----- User defined coordinate systems
            Case "UD:"
                lCurPos = 4
                'sSystem = "UD:" & ParseString(lCurPos, sCoordSys, ":") -Hank
                ' Complicated Alternate could be "UD:" & sCoordSys.Substring(3).Substring(0, (sCoordSys.Substring(3).Length - sCoordSys.Substring(3).IndexOf(":") + 1))
                sSystem = "UD:" & sCoordSys.Split(":")(1).Trim()
                If lCurPos = 0 Or lCurPos >= Len(sCoordSys) Then
                    dCMOffset = 0
                Else
                    'dCMOffset = CDbl(ParseString(lCurPos, sCoordSys, ":"))  -Hank  Starts at position 0
                    dCMOffset = CDbl(sCoordSys.Split(":")(2))   'Zhiqin, should be (2)
                End If
                sCoordSys = sSystem

            Case Else

        End Select

        nResult = CS_getcs(sCoordSys, cs_def)

        If nResult And Left(sCoordSys, 3) <> "SS:" Then
            sCoordSys = "SS:" & sCoordSys
            nResult = CS_getcs(sCoordSys, cs_def)
        End If

        If nResult Then

            sDescription = "Error"
            sSource = csError(nResult).ToCharArray().ToModernString()
            sProjection = ""
            sDatum = ""
            sSpheroid = ""
            nHemisphere = 0
            dCMeridian = 0
            dOriginLng = 0
            dOriginLat = 0
            dFalseLat = 0
            dFalseDep = 0
            dScale = 0
            dEquRad = 0
            dPolRad = 0

        Else

            'If QPTrim(cs_def.unit) = "METER" Then  '-Hank
            If cs_def.unit.ToModernString() = "METER" Then
                sUnits = "m."
                dConvert = 1
            ElseIf cs_def.unit.ToModernString() = "FOOT" Then
                sUnits = "ft."
                dConvert = 0.3048006096012
            ElseIf cs_def.unit.ToModernString() = "IFOOT" Then
                sUnits = "ft."
                dConvert = 0.3048
            End If

            '----- description
            'sDescription = QPTrim(cs_def.desc_nm) '- Hank
            sDescription = cs_def.desc_nm.ToModernString()
            If Right(sDescription, 7) = ", Meter" Then
                sDescription = Left(sDescription, Len(sDescription) - 7)
            End If

            '----- source
            'sSource = QPTrim(cs_def.info_src)
            sSource = cs_def.info_src.ToModernString()

            '----- this is just to correct a spelling mistake in tralaine
            nResult = InStr(sSource, "Synder")
            If nResult Then
                Mid(sSource, nResult, 6) = "Snyder"
            End If

            '----- projection method
            'Select Case QPTrim(cs_def.prj_knm)
            Select Case cs_def.prj_knm.ToModernString()
                Case "TM"
                    sProjection = "Transverse Mercator or Gauss Kruger Projection"
                Case "LM"
                    sProjection = "Lambert Conformal Conic Projection"
                Case "LMTAN"
                    sProjection = "Lambert Tangential Conformal Conic Projection"
                Case "ORTHO"
                    sProjection = "Orthographic Projection"
                Case "AE"
                    sProjection = "Albers Equal Area Conic Projection"
                Case "MSTERO"
                    sProjection = "Modified Stereographic Projection"
                Case "HOM1XY"
                    sProjection = "Rectified Hotline Oblique Mercator Projection, Single Point Form"
                Case Else
                    sProjection = ""
            End Select

            '----- central meridian
            If cs_def.prj_prm1 <> 0 Then
                If cs_def.org_lng = 0 Then
                    dCMeridian = cs_def.prj_prm1
                Else
                    dCMeridian = cs_def.org_lng
                End If
            ElseIf Left(sCoordSys, 3) = "UD:" Then
                dCMeridian = dCMOffset
            End If

            '----- longitude and latitude origins
            dOriginLng = cs_def.org_lng
            dOriginLat = cs_def.org_lat

            '----- false easting and northing
            dFalseLat = cs_def.y_off * dConvert
            dFalseDep = cs_def.x_off * dConvert

            If dFalseLat >= 10000000 Then
                nHemisphere = -1
            Else
                nHemisphere = 1
            End If

            '----- scale reduction
            dScale = cs_def.scl_red

            '----- datum key
            'sDatum = QPTrim(cs_def.dat_knm)
            sDatum = cs_def.dat_knm.ToModernString()

            '----- spheroid key
            'sSpheroid = QPTrim(cs_def.elp_knm) '-Hank
            sSpheroid = cs_def.elp_knm.ToModernString()

            '----- if the coordinate system definition contained a datum key...
            If Len(sDatum) Then

                nResult = CS_getdt(sDatum, dt_def)
                'Debug.Print dt_def.to84_via

                '----- if we were able to get a datum definition...
                If Not nResult Then

                    '----- datum description
                    'sDatum = QPTrim(dt_def.dscr_nm) '- Hank
                    sDatum = dt_def.dscr_nm.ToModernString()

                    '----- if we don't already have a datum key, get it here
                    If Len(sSpheroid) = 0 Then
                        'sSpheroid = QPTrim(dt_def.ell_knm) '- Hank
                        sSpheroid = dt_def.ell_knm.ToModernString()
                    End If

                End If

            End If

        End If

        '----- if we got a spheroid key...
        If Len(sSpheroid) Then

            nResult = CS_getel(sSpheroid, el_def)

            '----- if we were able to get a spheroid definition...
            If Not nResult Then

                '----- spheroid description
                'sSpheroid = QPTrim(el_def.dscr_nm) '- Hank
                sSpheroid = el_def.dscr_nm.ToModernString()

                '----- equatorial and polar radii
                dEquRad = el_def.e_rad
                dPolRad = el_def.p_rad
                dInvFlat = 1 / el_def.flat
                dEccSqrd = el_def.eccent ^ 2
            End If
        End If
        Return True

    End Function

    Public Sub CalculateMagneticParameters()
        Dim result As Boolean
        result = Map2Wgs(mdMapLat, mdMapDep, mdWgsLat, mdWgsLng)
        If UCase(Left(msMagModel, 4)) = "HDGM" Or Not result Then
            mdWgsLat = mdGeoLat
            mdWgsLng = mdGeoLng
        End If

        Call GetMagneticStuff(msMagModel, mdMagDate, mdMslTvd, mdWgsLat, mdWgsLng, mdMagDeclination, mdMagDip, mdMagFieldStrength, mdMagVerticalComponent, mdMagHorizontalComponent, mdMagNorthComponent, mdMagEastComponent)
        'Call Map2Geo(mdMapLat, mdMapDep, mdGeoLat, mdGeoLng)
        mdGridConvergence = CalcConvergence(gsCoordSys, mdGeoLat, mdGeoLng)
        mlMagChecksumInsite5 = CalcMagChecksum5(mdGridConvergence * gcRad2Deg, mdMagDeclination * gcRad2Deg, mdMagDip * gcRad2Deg, mdMagFieldStrength)
        mlMagChecksumInsite6 = CalcMagChecksum6(mdGridConvergence * gcRad2Deg, mdMagDeclination * gcRad2Deg, mdMagDip * gcRad2Deg, mdMagFieldStrength)

    End Sub

    Public Sub CalculateWgsCoordinates()
        Dim result As Boolean
        result = Map2Wgs(mdMapLat, mdMapDep, mdWgsLat, mdWgsLng)
        If UCase(Left(msMagModel, 4)) = "HDGM" Or Not result Then
            mdWgsLat = mdGeoLat
            mdWgsLng = mdGeoLng
        End If
    End Sub

    Private Function CalcMagChecksum6(ByVal dConvergence As Double, ByVal dDeclination As Double, ByVal dDip As Double, ByVal dMagnitude As Double) As Integer

        Dim dCorrection As Double

        dCorrection = dDeclination - dConvergence

        dCorrection = System.Math.Round(dCorrection, 3)
        dDip = System.Math.Round(dDip, 3)
        dMagnitude = System.Math.Round(dMagnitude, 0)
        CalcMagChecksum6 = CInt(30 * dMagnitude + 5000 * dDip + 7000 * dCorrection)
        '    sText = "30 x " & Format$(dMagnitude) & " + 5000 x " & Format$(dDip) & " + 7000 x " & Format$(dCorrection)

    End Function

    Private Function CalcMagChecksum5(ByVal dConvergence As Double, ByVal dDeclination As Double, ByVal dDip As Double, ByVal dMagnitude As Double) As Integer

        Dim fDip As Double
        Dim fCorrection As Double
        Dim fMagnitude As Double
        Dim dCorrection As Double

        dCorrection = dDeclination - dConvergence
        fMagnitude = Math.Floor(dMagnitude + 0.5)                             'LowInteger to Math.Floor, Zhiqin
        fDip = Math.Floor((1000 * dDip) + 0.5) / 1000
        fCorrection = Math.Floor((1000 * dCorrection) + 0.5) / 1000
        CalcMagChecksum5 = Math.Floor(30 * fMagnitude + 5000 * fDip + 7000 * fCorrection + 0.5)

    End Function

    Public Sub CalculateGeographicCoordinates()

        Call Map2Geo(mdMapLat, mdMapDep, mdGeoLat, mdGeoLng)

    End Sub

    Public Sub CalculateGeographicCoordinatesFromWgs84()

        Call Wgs2Geo(gsCoordSys, mdWgsLat, mdWgsLng, mdGeoLat, mdGeoLng)

    End Sub

    Public Sub CalculateMapCoordinates()

        Call Geo2Map(mdGeoLat, mdGeoLng, mdMapLat, mdMapDep)

    End Sub

    Public Sub CalculateMapCoordinatesFromWgs84()

        Call Wgs2Map(mdGeoLat, mdGeoLng, mdMapLat, mdMapDep)

    End Sub


    Public Sub CalculateGridConvergence()

        mdGridConvergence = CalcConvergence(gsCoordSys, mdGeoLat, mdGeoLng)

    End Sub

    Public Sub CalculateScaleFactor()

        mdGridScaleFactor = CalcScaleFactor(gsCoordSys, mdGeoLat, mdGeoLng)

    End Sub

    Public Sub ConvertGeographicCoordinates()

        Dim dOldGeoLat As Double
        Dim dOldGeoLng As Double
        Dim dNewGeoLat As Double
        Dim dNewGeoLng As Double

        dOldGeoLat = mdGeoLat
        dOldGeoLng = mdGeoLng

        Call Geo2Geo(msOldCoordSys, dOldGeoLat, dOldGeoLng, gsCoordSys, dNewGeoLat, dNewGeoLng)

        mdGeoLat = dNewGeoLat
        mdGeoLng = dNewGeoLng

    End Sub

End Class
