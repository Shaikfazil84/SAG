Imports System.Math
Imports Interop
Imports Interop.DQ3MagCalcs
Imports Sperry.MxS.CoordSys.ThirdPartyWrapper.Wrapper
Imports Sperry.MxS.CoordSys.ThirdPartyWrapper
Imports System.IO
Imports CoordSys.modTypeDef

Module modCalculations

  Public Function Map2Geo(ByVal dMapLat As Double, ByVal dMapDep As Double, ByRef dGeoLat As Double, ByRef dGeoLng As Double) As Boolean

    Dim nResult As Short

    Dim dConv As Double
    Dim dCMOffset As Double

    Dim sLLSys As String = ""
    Dim sCoordSys As String

    Dim adCoord(2) As Double

    Dim tCoorSys As typeCoordSys = Nothing

    sCoordSys = ParseCoordSys(gsCoordSys, dCMOffset)

    '----- for special cooridnate conversions, call the coded calculation
    If sCoordSys = "SS:BRSO" Then
      Call CalcCustomMap2Geo(sCoordSys, dMapLat, dMapDep, dGeoLat, dGeoLng)
      Map2Geo = True
      Exit Function
    End If

    '----- we need to know what units the coordinate system
    '      requires so that we can apply the correct conversion
    '      before calling the Tralaine routine
    nResult = CS_getcs(sCoordSys, tCoorSys)

    If nResult Then
      sCoordSys = "SS:" & sCoordSys
      nResult = CS_getcs(sCoordSys, tCoorSys)
    End If

    If nResult Then

      dConv = 1.0#
      dGeoLat = 0
      dGeoLng = 0

    Else

      '----- is coordinate system based on feet or meters?
      'Select Case QPTrim(tCoorSys.unit) '- Hank
      Select Case tCoorSys.unit.ToModernString()
        Case "METER"
          dConv = 1.0#
        Case "FOOT"
          dConv = 0.3048006096012
        Case "IFOOT"
          dConv = 0.3048
      End Select

      '----- is coordinate system based on NAD27 or NAD83?
      'Select Case QPTrim(tCoorSys.dat_knm) '- Hank
      Select Case tCoorSys.dat_knm.ToModernString()
        Case "NAD27"
          sLLSys = "LL27"
        Case "NAD83"
          sLLSys = "LL83"
        Case "HPGN"
          sLLSys = "LL-HPGN"
        Case "IGN"
          sLLSys = "LL-IGN"
        Case "GD1949"
          sLLSys = "LL-GD1949"
        Case "PSAD56", "SS:PSAD56"
          sLLSys = "LLPSAD56"
        Case "EUROP50"
          sLLSys = "LL-ERP50"
        Case "WGS72"
          sLLSys = "LL72"
        Case "OLDHI"
          sLLSys = "LL-OLDHI"
        Case Else
          sLLSys = "LL"
      End Select

    End If

    adCoord(0) = dMapDep / dConv
    adCoord(1) = dMapLat / dConv
    adCoord(2) = 0

    If Len(sCoordSys) <> 0 And sCoordSys <> "Undefined" Then

      nResult = CS_cnvrt(sCoordSys, sLLSys, adCoord(0))

      If nResult Then
        Call csError(nResult)
        dGeoLat = 0
        dGeoLng = 0
        Return False
      Else
        dGeoLat = adCoord(1)
        If adCoord(0) + dCMOffset >= 0 Then
          dGeoLng = adCoord(0) + dCMOffset
        Else
          dGeoLng = adCoord(0) + dCMOffset + 360
        End If
        Return True
      End If

    End If

  End Function

  Public Function Map2Wgs(ByVal dMapLat As Double, ByVal dMapDep As Double, ByRef dWgsLat As Double, ByRef dWgsLng As Double) As Boolean

    Dim nResult As Short

    Dim dConv As Double
    Dim dCMOffset As Double

    Dim dGeoLat As Double
    Dim dGeoLng As Double

    Dim sLLSys As String
    Dim sCoordSys As String

    Dim adCoord(2) As Double

    Dim tCoorSys As typeCoordSys = Nothing

    sCoordSys = ParseCoordSys(gsCoordSys, dCMOffset)

    '----- for special cooridnate conversions, call the coded calculation
    If sCoordSys = "SS:BRSO" Then
      Call CalcCustomMap2Geo(sCoordSys, dMapLat, dMapDep, dGeoLat, dGeoLng)
      Call CalcCustomGeo2Wgs(sCoordSys, dGeoLat, dGeoLng, dWgsLat, dWgsLng)
      Map2Wgs = True
      Exit Function
    End If

    '----- we need to know what units the coordinate system
    '      requires so that we can apply the correct conversion
    '      before calling the Tralaine routine
    nResult = CS_getcs(sCoordSys, tCoorSys)

    If nResult Then
      sCoordSys = "SS:" & sCoordSys
      nResult = CS_getcs(sCoordSys, tCoorSys)
    End If

    If nResult Then

      dConv = 1.0#
      dWgsLat = 0
      dWgsLng = 0

    Else

      '----- is coordinate system based on feet or meters?
      'Select Case QPTrim(tCoorSys.unit) '- Hank
      Select Case tCoorSys.unit.ToModernString()
        Case "METER"
          dConv = 1.0#
        Case "FOOT"
          dConv = 0.3048006096012
        Case "IFOOT"
          dConv = 0.3048
      End Select

    End If

    sLLSys = "LL84"

    adCoord(0) = dMapDep / dConv
    adCoord(1) = dMapLat / dConv
    adCoord(2) = 0

    If Len(sCoordSys) <> 0 And sCoordSys <> "Undefined" Then

      nResult = CS_cnvrt(sCoordSys, sLLSys, adCoord(0))

      If nResult Then
        Call csError(nResult)
        dWgsLat = 0
        dWgsLng = 0
        Return False
      Else
        dWgsLat = adCoord(1)
        If adCoord(0) + dCMOffset >= 0 Then
          dWgsLng = adCoord(0) + dCMOffset
        Else
          dWgsLng = adCoord(0) + dCMOffset + 360
        End If
        Return True
      End If

    End If

  End Function

  Public Function Geo2Map(ByVal dGeoLat As Double, ByVal dGeoLng As Double, ByRef dMapLat As Double, ByRef dMapDep As Double) As Boolean

    Dim nResult As Short
    Dim dConv As Double
    Dim dCMOffset As Double
    Dim sCoordSys As String
    Dim sLLSys As String = ""

    Dim adCoord(2) As Double

    Dim tCoorSys As typeCoordSys = Nothing

    sCoordSys = ParseCoordSys(gsCoordSys, dCMOffset)

    '----- for special cooridnate conversions, call the coded calculation
    If sCoordSys = "SS:BRSO" Then
      Call CalcCustomGeo2Map(sCoordSys, dGeoLat, dGeoLng, dMapLat, dMapDep)
      Geo2Map = True
      Exit Function
    End If

    '----- we need to know what units the coordinate system
    '      requires so that we can apply the correct conversion
    '      before calling the routine Tralaine routine
    nResult = CS_getcs(sCoordSys, tCoorSys)
    If nResult Then

      dConv = 1.0#

    Else

      '----- is coordinate system based on feet or meters?
      '      we always assume metres unless its a state plane that uses US feet
      '      in which case the conversion factor is 0.3048006096012
      'Select QPTrim(tCoorSys.unit)  '-Hank
      Select Case tCoorSys.unit.ToModernString()
        Case "METER"
          dConv = 1.0#
        Case "FOOT"
          dConv = 0.3048006096012
        Case "IFOOT"
          dConv = 0.3048
      End Select

      '----- is coordinate system based on NAD27 or NAD83?
      '        Select Case QPTrim$(tCoorSys.dat_knm)
      '            Case "NAD27":   sLLSys = "LL27"
      '            Case "NAD83":   sLLSys = "LL83"
      '            Case "HPGN":    sLLSys = "LL-HPGN"
      '            Case "IGN":     sLLSys = "LL-IGN"
      '            Case "GD1949":  sLLSys = "LL-GD1949"
      '            Case Else:      sLLSys = "LL"
      '        End Select

      '----- is coordinate system based on NAD27 or NAD83?
      'Select Case QPTrim(tCoorSys.dat_knm)
      Select Case tCoorSys.dat_knm.ToModernString()
        Case "NAD27"
          sLLSys = "LL27"
        Case "NAD83"
          sLLSys = "LL83"
        Case "HPGN"
          sLLSys = "LL-HPGN"
        Case "IGN"
          sLLSys = "LL-IGN"
        Case "GD1949"
          sLLSys = "LL-GD1949"
        Case "PSAD56", "SS:PSAD56"
          sLLSys = "LLPSAD56"
        Case "EUROP50"
          sLLSys = "LL-ERP50"
        Case "WGS72"
          sLLSys = "LL72"
        Case "OLDHI"
          sLLSys = "LL-OLDHI"
        Case Else
          sLLSys = "LL"
      End Select

    End If

    If dGeoLng > 180 Then
      adCoord(0) = dGeoLng - 360 - dCMOffset
    Else
      adCoord(0) = dGeoLng - dCMOffset
    End If

    adCoord(1) = dGeoLat
    adCoord(2) = 0.0#

    SyncLock GetType(clsMagCalc)
      nResult = CS_cnvrt(sLLSys, sCoordSys, adCoord(0))
    End SyncLock


    If nResult Then
      Call csError(nResult)
      Return False
    Else
      dMapLat = adCoord(1) * dConv
      dMapDep = adCoord(0) * dConv
      Return True
    End If

  End Function

  Public Sub Wgs2Geo(ByRef sCoordSys As String, ByVal dWgsLat As Double, ByVal dWgsLng As Double, ByRef dGeoLat As Double, ByRef dGeoLng As Double)

    Dim nResult As Short

    Dim sLLSys As String

    Dim adCoord(2) As Double

    Dim tCoorSys As typeCoordSys = Nothing

    '----- we need to know what ellipsoid the coordinate system is referenced to
    nResult = CS_getcs(sCoordSys, tCoorSys)
    'Select QPTrim(tCoorSys.dat_knm)
    Select Case tCoorSys.dat_knm.ToModernString()
      Case "NAD27"
        sLLSys = "LL27"
      Case "NAD83"
        sLLSys = "LL83"
      Case "HPGN"
        sLLSys = "LL-HPGN"
      Case "IGN"
        sLLSys = "LL-IGN"
      Case "GD1949"
        sLLSys = "LL-GD1949"
      Case "PSAD56", "SS:PSAD56"
        sLLSys = "LLPSAD56"
      Case "EUROP50"
        sLLSys = "LL-ERP50"
      Case "WGS72"
        sLLSys = "LL72"
      Case "OLDHI"
        sLLSys = "LL-OLDHI"
      Case Else
        sLLSys = "LL"
    End Select

    '----- populate the Tralaine array
    If dWgsLng > 180 Then
      adCoord(0) = dWgsLng - 360
      adCoord(1) = dWgsLat
      adCoord(2) = 0.0#
    Else
      adCoord(0) = dWgsLng
      adCoord(1) = dWgsLat
      adCoord(2) = 0.0#
    End If

    '----- convert the project coordinates
    nResult = CS_cnvrt("LL84", sLLSys, adCoord(0))

    '----- display any error messages
    If nResult Then
      Call csError(nResult)
      'Call CS_errmsg(sErrMsg, Len(sErrMsg))
      'nResult = DQMsgBox(sErrMsg, dqMsgStopOkContinue, "", "")
    End If

    '----- read the Tralaine array back into the passed variables
    If adCoord(0) >= 0 Then
      dGeoLng = adCoord(0)
      dGeoLat = adCoord(1)
    Else
      dGeoLng = adCoord(0) + 360
      dGeoLat = adCoord(1)
    End If

  End Sub

  Public Function Wgs2Map(ByVal dWgsLat As Double, ByVal dWgsLng As Double, ByRef dMapLat As Double, ByRef dMapDep As Double) As Boolean

    Dim nResult As Short

    Dim dConv As Double
    Dim dCMOffset As Double

    Dim sCoordSys As String
    Dim sLLSys As String

    Dim adCoord(2) As Double

    Dim tCoorSys As typeCoordSys = Nothing

    sCoordSys = ParseCoordSys(gsCoordSys, dCMOffset)

    '----- for special cooridnate conversions, call the coded calculation
    If sCoordSys = "SS:BRSO" Then
      Call CalcCustomGeo2Map(sCoordSys, dWgsLat, dWgsLng, dMapLat, dMapDep)
      Wgs2Map = True
      Exit Function
    End If

    '----- we need to know what units the coordinate system
    '      requires so that we can apply the correct conversion
    '      before calling the Tralaine routine
    nResult = CS_getcs(sCoordSys, tCoorSys)

    If nResult Then
      sCoordSys = "SS:" & sCoordSys
      nResult = CS_getcs(sCoordSys, tCoorSys)
    End If

    If nResult Then

      dConv = 1.0#
      dWgsLat = 0
      dWgsLng = 0

    Else

      '----- is coordinate system based on feet or meters?
      'Select QPTrim(tCoorSys.unit)
      Select Case tCoorSys.unit.ToModernString()
        Case "METER"
          dConv = 1.0#
        Case "FOOT"
          dConv = 0.3048006096012
        Case "IFOOT"
          dConv = 0.3048
      End Select

    End If

    sLLSys = "LL84"

    If dWgsLng > 180 Then
      adCoord(0) = dWgsLng - 360 - dCMOffset
    Else
      adCoord(0) = dWgsLng - dCMOffset
    End If
    adCoord(1) = dWgsLat
    adCoord(2) = 0

    If Len(sCoordSys) <> 0 And sCoordSys <> "Undefined" Then

      nResult = CS_cnvrt(sLLSys, sCoordSys, adCoord(0))

      If nResult Then
        Call csError(nResult)
        dMapLat = 0
        dMapDep = 0
        Return False
      Else
        dMapLat = adCoord(1) * dConv
        dMapDep = adCoord(0) * dConv
        Return True
      End If

    End If

  End Function


  Public Sub Geo2Geo(ByRef sOldCoordSys As String, ByVal dOldGeoLat As Double, ByVal dOldGeoLng As Double, ByRef sNewCoordSys As String, ByRef dNewGeoLat As Double, ByRef dNewGeoLng As Double)

    Dim nResult As Short

    Dim sOldLLSys As String
    Dim sNewLLSys As String

    Dim adCoord(2) As Double

    Dim tCoorSys As typeCoordSys = Nothing

    nResult = CS_getcs(sOldCoordSys, tCoorSys)
    'Select QPTrim(tCoorSys.dat_knm)
    Select Case tCoorSys.dat_knm.ToModernString()
      Case "NAD27"
        sOldLLSys = "LL27"
      Case "NAD83"
        sOldLLSys = "LL83"
      Case "HPGN"
        sOldLLSys = "LL-HPGN"
      Case "IGN"
        sOldLLSys = "LL-IGN"
      Case "GD1949"
        sOldLLSys = "LL-GD1949"
      Case "PSAD56", "SS:PSAD56"
        sOldLLSys = "LLPSAD56"
      Case "EUROP50"
        sOldLLSys = "LL-ERP50"
      Case "WGS72"
        sOldLLSys = "LL72"
      Case "OLDHI"
        sOldLLSys = "LL-OLDHI"
      Case Else
        sOldLLSys = "LL"
    End Select

    nResult = CS_getcs(sNewCoordSys, tCoorSys)
    'Select Case QPTrim(tCoorSys.dat_knm)
    Select Case tCoorSys.dat_knm.ToModernString()
      Case "NAD27"
        sNewLLSys = "LL27"
      Case "NAD83"
        sNewLLSys = "LL83"
      Case "HPGN"
        sNewLLSys = "LL-HPGN"
      Case "IGN"
        sNewLLSys = "LL-IGN"
      Case "GD1949"
        sNewLLSys = "LL-GD1949"
      Case "PSAD56", "SS:PSAD56"
        sNewLLSys = "LLPSAD56"
      Case "EUROP50"
        sNewLLSys = "LL-ERP50"
      Case "WGS72"
        sNewLLSys = "LL72"
      Case "OLDHI"
        sNewLLSys = "LL-OLDHI"
      Case Else
        sNewLLSys = "LL"
    End Select

    '----- populate the Tralaine array
    If dOldGeoLng > 180 Then
      adCoord(0) = dOldGeoLng - 360
      adCoord(1) = dOldGeoLat
      adCoord(2) = 0.0#
    Else
      adCoord(0) = dOldGeoLng
      adCoord(1) = dOldGeoLat
      adCoord(2) = 0.0#
    End If

    '----- convert the project coordinates
    nResult = CS_cnvrt(sOldLLSys, sNewLLSys, adCoord(0))

    '----- display any error messages
    If nResult Then
      Call csError(nResult)
      'Call CS_errmsg(sErrMsg, Len(sErrMsg))
      'nResult = DQMsgBox(sErrMsg, dqMsgStopOkContinue, "", "")
    End If

    '----- read the Tralaine array back into the passed variables
    If adCoord(0) >= 0 Then
      dNewGeoLng = adCoord(0)
      dNewGeoLat = adCoord(1)
    Else
      dNewGeoLng = adCoord(0) + 360
      dNewGeoLat = adCoord(1)
    End If

  End Sub

  Public Function CalcConvergence(ByVal sCoordSys As String, ByVal dGeoLat As Double, ByVal dGeoLng As Double) As Double

    Dim nErr As Short

    Dim dConvergence As Double
    Dim dCMOffset As Double

    Dim adCoord(2) As Double

    sCoordSys = ParseCoordSys(sCoordSys, dCMOffset)

    dGeoLng = dGeoLng - dCMOffset

    '----- for special coordinate conversions, call the coded calculation
    If sCoordSys = "SS:BRSO" Then
      CalcConvergence = CalcCustomConvergence(sCoordSys, dGeoLat, dGeoLng)
      nErr = False
      Exit Function
    End If

    If dGeoLng > 180 Then
      adCoord(0) = dGeoLng - 360
      adCoord(1) = dGeoLat
      adCoord(2) = 0.0#
    ElseIf dGeoLng < -180 Then
      adCoord(0) = dGeoLng + 360
      adCoord(1) = dGeoLat
      adCoord(2) = 0.0#
    Else
      adCoord(0) = dGeoLng
      adCoord(1) = dGeoLat
      adCoord(2) = 0.0#
    End If

    dConvergence = CS_cnvrg(sCoordSys, adCoord(0))

    If dConvergence = -360 Then
      Call csError(1)
      CalcConvergence = 0
      nErr = True
    Else
      CalcConvergence = dConvergence * gcDeg2Rad
      nErr = False
    End If

  End Function

  Public Function CalcScaleFactor(ByVal sCoordSys As String, ByVal dGeoLat As Double, ByVal dGeoLng As Double) As Double

    Dim lCurPos As Integer

    Dim dScaleFactor As Double
    Dim dCMOffset As Double

    Dim sSystem As String

    Dim adCoord(2) As Double

    Select Case Left(sCoordSys, 3)

            '----- undefined coodinate system
      Case "", "Und"
        Return 0
        Exit Function

                '----- User defined coordinate systems
      Case "UD:"
        lCurPos = 4
        'sSystem = "UD:" & ParseString(lCurPos, sCoordSys, ":") - Hank
        sSystem = "UD:" & sCoordSys.Split(":")(1).Trim()
        If lCurPos = 0 Or lCurPos >= Len(sCoordSys) Then
          dCMOffset = 0
        Else
          'dCMOffset = CDbl(ParseString(lCurPos, sCoordSys, ":"))
          dCMOffset = CDbl(sCoordSys.Split(":")(2).Trim())   'Zhiqin, should be (2)
        End If
        sCoordSys = sSystem

      Case Else
        dCMOffset = 0

    End Select

    dGeoLng = dGeoLng - dCMOffset

    If dGeoLng > 180 Then
      adCoord(0) = dGeoLng - 360
      adCoord(1) = dGeoLat
      adCoord(2) = 0.0#
    ElseIf dGeoLng < -180 Then
      adCoord(0) = dGeoLng + 360
      adCoord(1) = dGeoLat
      adCoord(2) = 0.0#
    Else
      adCoord(0) = dGeoLng
      adCoord(1) = dGeoLat
      adCoord(2) = 0.0#
    End If

    dScaleFactor = CS_scale(sCoordSys, adCoord(0))

    If dScaleFactor < 0 Then
      Return 0
    Else
      Return dScaleFactor
    End If

  End Function

  Public Function GetMagneticStuff(ByVal sMagModel As String, ByVal dMagDate As Date,
                                   ByVal dMslTvd As Double, ByVal dWgsLat As Double,
                                   ByVal dWgsLng As Double, ByRef dMagDeclination As Double,
                                   ByRef dMagDip As Double, ByRef dMagFieldStrength As Double,
                                   ByRef dVerticalComponent As Double, ByRef dHorizontalComponent As Double,
                                   ByRef dNorthComponent As Double, ByRef dEastComponent As Double) As Boolean

    Dim nResult As Short

    'Dim sDate As String
    Dim sFileName As String
    'Dim sFilePath As String
    Dim sMsg As String



    'sDate = Format(dMagDate, "Short Date")
    'sFilePath = My.Application.Info.DirectoryPath & "\CoordSys\"
    sFileName = sMagModel & ".DAT"

    '----- if no magnetic model was selected, that's OK, just skip this
    'If QPTrim(sMagModel) = "" Or QPTrim(sMagModel) = "(N/A)" Then
    If String.IsNullOrWhiteSpace(sMagModel) Or sMagModel.Trim() = "(N/A)" Then

      Return False

      '----- if we can't find the magnetic data file, report the problem
    ElseIf Not My.Computer.FileSystem.FileExists(gsCoordSysPath & sFileName) Then

      sMsg = "File " & gsCoordSysPath & sFileName & " not found." & vbCr
      sMsg = sMsg & "Magnetic declination could not be calculated." & vbCr
      GoTo ErrorHandler

      '----- should be able to calculate the magnetic parameters
    Else

      If UCase(Left(sMagModel, 4)) = "BGGM" Then

        Dim day = dMagDate.Day
        Dim month = dMagDate.Month
        Dim year = dMagDate.Year
        Dim mf_d As Double
        Dim mf_s As Double
        Dim mf_h As Double
        Dim mf_x As Double
        Dim mf_y As Double
        Dim mf_z As Double
        Dim mf_f As Double
        Dim sv_d As Double
        Dim sv_s As Double
        Dim sv_h As Double
        Dim sv_x As Double
        Dim sv_y As Double
        Dim sv_z As Double
        Dim sv_f As Double
        Dim d_err As Double
        Dim s_err As Double
        Dim f_err As Double

        Dim append As Long
        Dim status As Int32

        Dim BGGMYear As Long
        BGGMYear = CInt(Right(sMagModel, 4))

        Dim errorFile As String
        errorFile = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "Halliburton\MaxSurvey\MagUTMForWindows\bggmerrfile.txt")

        append = 0

        Dim returnStatus = bggm_vbx(gsCoordSysPath, BGGMYear, dWgsLat, dWgsLng, dMslTvd, day, month, year, mf_d, mf_s, mf_h, mf_x, mf_y, mf_z, mf_f, sv_d, sv_s, sv_h, sv_x, sv_y, sv_z, sv_f, d_err, s_err, f_err, status, errorFile, append)
        If returnStatus = 0 Or returnStatus = 1 Or returnStatus = 2 Then
          dMagFieldStrength = mf_f
          dMagDip = mf_s * gcDeg2Rad
          dMagDeclination = mf_d * gcDeg2Rad
          dVerticalComponent = mf_z
          dNorthComponent = mf_x
          dEastComponent = mf_y
          dHorizontalComponent = mf_h
        Else
          sMsg = "Please check the Magnetic Model and Date." & vbCrLf
          sMsg = sMsg & "Magnetic declination could not be calculated." & vbCrLf
          GoTo ErrorHandler
        End If
      ElseIf UCase(sMagModel) = "IGRFGEN9" Then
        Dim bIsCalculationValid As Boolean = False

        'If sMagModel.Contains("BGGM2008") = True Then
        Dim clsMagCalcNew As MagCalc.IBggmMagCalc
        clsMagCalcNew = New MagCalc.BggmMagCalc

        clsMagCalcNew.CoefficientFileName = gsCoordSysPath & sFileName
        clsMagCalcNew.Day = dMagDate.Day 'CShort(VB6.Format(sDate, "dd"))
        clsMagCalcNew.Month = dMagDate.Month 'CShort(VB6.Format(sDate, "mm"))
        clsMagCalcNew.Year = dMagDate.Year 'CShort(VB6.Format(sDate, "yyyy")) '1, 12, 1990   'Set dd mm year
        clsMagCalcNew.DepthInMeter = dMslTvd
        clsMagCalcNew.LatitudeInDecimal = dWgsLat
        clsMagCalcNew.LongitudeInDecimal = dWgsLng
        'clsMagCalcNew.SecularVariation = False
        clsMagCalcNew.CalcBField()
        'bIsCalculationValid = clsMagCalcNew.IsCalculationValid
        bIsCalculationValid = True

        If bIsCalculationValid Then

          dMagFieldStrength = clsMagCalcNew.BFieldTotal
          dMagDip = clsMagCalcNew.BFieldInclination * gcDeg2Rad
          dMagDeclination = clsMagCalcNew.BFieldDeclination * gcDeg2Rad
          dVerticalComponent = clsMagCalcNew.BFieldVertical
          dNorthComponent = clsMagCalcNew.BFieldNorth
          dEastComponent = clsMagCalcNew.BFieldEast
          dHorizontalComponent = clsMagCalcNew.BFieldHorizontal
        End If

        If bIsCalculationValid = False Then
          clsMagCalcNew = Nothing
          sMsg = "Please check the Magnetic Model and Date." & vbCrLf
          sMsg = sMsg & "Magnetic declination could not be calculated." & vbCrLf
          GoTo ErrorHandler
        End If

        clsMagCalcNew = Nothing

      ElseIf UCase(Left(sMagModel, 4)) = "HDGM" Then

        Dim inputLine As String
        Dim lng As Double = dWgsLng
        If lng > 180 Then
          lng = 360 - lng
          lng *= -1
        End If
        inputLine = Trim(Round(DateToDecimal(dMagDate.Day, dMagDate.Month, dMagDate.Year), 3) & "  M   M" & Round(dMslTvd, 0) & "    " & Format(dWgsLat, "0.00000") & "  " & Format(lng, "0.00000"))

        If (Not System.IO.Directory.Exists("C:\temp\")) Then
          System.IO.Directory.CreateDirectory("C:\temp\")
        End If

        Dim inputFilePath As String
        inputFilePath = "C:\temp\MxS_HDGM_Input.txt"
        If (System.IO.File.Exists(inputFilePath)) Then
          System.IO.File.Delete(inputFilePath)
        End If

        Dim outputFilePath As String
        outputFilePath = "C:\temp\MxS_HDGM_Output.txt"
        If (System.IO.File.Exists(outputFilePath)) Then
          System.IO.File.Delete(outputFilePath)
        End If

        WriteToFile(inputFilePath, inputLine)

        Dim exePath As String = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, $"MagUTMForWindows\{sMagModel}.exe")
        Dim info As New ProcessStartInfo()
        info.FileName = exePath
        info.Arguments = $"e f {inputFilePath} {outputFilePath}"
        info.CreateNoWindow = True
        info.RedirectStandardInput = True
        info.RedirectStandardOutput = False
        info.UseShellExecute = False
        info.WindowStyle = ProcessWindowStyle.Hidden
        Dim process As Process = Process.Start(info)

        process.WaitForExit(5000)



        If (System.IO.File.Exists(outputFilePath)) Then
          Dim resultLines = File.ReadAllLines(outputFilePath)
          Dim lines As List(Of String) = New List(Of String)()
          For Each line As String In resultLines
            lines.Add(line)
          Next

          If lines.Count >= 2 Then
            Dim splitLineArray = lines(1).Trim().Split()
            Dim splitLine As New List(Of String)
            splitLine.AddRange(splitLineArray)
            splitLine.RemoveAll(Function(l) String.IsNullOrEmpty(l))

            If splitLine.Count > 13 Then
              dMagDeclination = CDbl(Trim(Replace(splitLine(5), "d", ""))) + (CDbl(Trim(Replace(splitLine(6), "m", ""))) / 60)
              dMagDeclination *= gcDeg2Rad
              dMagFieldStrength = CDbl(Trim(splitLine(13)))
              dMagDip = CDbl(Trim(Replace(splitLine(7), "d", ""))) + (CDbl(Trim(Replace(splitLine(8), "m", ""))) / 60)
              dMagDip *= gcDeg2Rad
              dNorthComponent = CDbl(Trim(splitLine(10)))
              dEastComponent = CDbl(Trim(splitLine(11)))
              dVerticalComponent = CDbl(Trim(splitLine(12)))
              dHorizontalComponent = CDbl(Trim(splitLine(9)))
            End If

          Else
            sMsg = "Please check the Magnetic Model and Date." & vbCrLf
            sMsg = sMsg & "Magnetic declination could not be calculated." & vbCrLf
            GoTo ErrorHandler
          End If

        End If
        If (System.IO.File.Exists(inputFilePath)) Then
          System.IO.File.Delete(inputFilePath)
        End If
        If (System.IO.File.Exists(outputFilePath)) Then
          System.IO.File.Delete(outputFilePath)
        End If
      Else

        '---- call server DQFuncs to get the magnetic parameters based
        '     on the Magnetic Model, the Date, and the wellhead coordinates
        Dim clsMagDec As BFieldWrapper.clsMagDec
        clsMagDec = New BFieldWrapper.clsMagDec

        clsMagDec.FileName = sFileName
        clsMagDec.FilePath = gsCoordSysPath
        clsMagDec.MagDate = dMagDate
        clsMagDec.Latitude = dWgsLat
        clsMagDec.Longitude = dWgsLng
        clsMagDec.VerticalDepth = dMslTvd

        '----- if we get an error prompt user to check the model and date
        If clsMagDec.Calculate() <> 0 Then

          clsMagDec = Nothing
          sMsg = "Please check the Magnetic Model and Date." & vbCrLf
          sMsg = sMsg & "Magnetic declination could not be calculated." & vbCrLf
          GoTo ErrorHandler

        Else

          '----- return the calculated values
          dMagFieldStrength = clsMagDec.TotalField
          dMagDip = clsMagDec.Dip * gcDeg2Rad
          dMagDeclination = clsMagDec.Declination * gcDeg2Rad
          dVerticalComponent = clsMagDec.VerticalComponent
          dNorthComponent = clsMagDec.NorthComponent
          dEastComponent = clsMagDec.EastComponent
          dHorizontalComponent = clsMagDec.HorizontalComponent

        End If

        clsMagDec = Nothing

      End If

      Return True

    End If

    Exit Function

ErrorHandler:

    Select Case Err.Number

            '----- DQFuncs wasn't able to convert the data
      Case 0
        nResult = MsgBox(sMsg, MsgBoxStyle.Exclamation And MsgBoxStyle.OkOnly)
        Return False

        '----- a system error occurred
      Case Else
        nResult = MsgBox(sMsg, MsgBoxStyle.Critical)
        Resume

    End Select

  End Function

  Private Function CheckIfRunning(processName As String) As Boolean
    Dim p = Process.GetProcessesByName(processName)
    If p.Count > 0 Then
      Return True
    Else
      Return False
    End If
  End Function

  Private Sub WriteToFile(filename As String, content As String)
    Dim file As System.IO.StreamWriter
    file = My.Computer.FileSystem.OpenTextFileWriter(filename, False, Text.Encoding.ASCII)
    file.WriteLine(content)
    file.Close()
  End Sub

  Private Const BGGM_LEAP As Integer = 1
  Private Const BGGM_NOTLEAP As Integer = 2

  Private Function DateToDecimal(ByVal day As Integer, ByVal month As Integer, ByVal year As Integer) As Double

    Dim im As Integer
    Dim doubleDay As Double
    Dim decimalYear As Double

    Select Case month
      Case 1
        im = 0
      Case 2
        im = 31
      Case 3
        im = 59
      Case 4
        im = 90
      Case 5
        im = 120
      Case 6
        im = 151
      Case 7
        im = 181
      Case 8
        im = 212
      Case 9
        im = 243
      Case 10
        im = 273
      Case 11
        im = 304
      Case 12
        im = 334
      Case Else
        Return -1.0
    End Select

    doubleDay = im + day - 0.5

    If IsLeap(year) = BGGM_NOTLEAP Then
      decimalYear = CDbl(year) + doubleDay / 365
    Else

      If month = 1 OrElse month = 2 Then
        decimalYear = CDbl(year) + doubleDay / 366
      Else
        doubleDay += 1
        decimalYear = CDbl(year) + doubleDay / 366
      End If
    End If
    Return decimalYear
  End Function

  Private Function IsLeap(ByVal year As Integer) As Integer
    If (year Mod 100) = 0 Then

      If year Mod 400 = 0 Then
        Return BGGM_LEAP
      End If
    Else

      If year Mod 4 = 0 Then
        Return BGGM_LEAP
      End If
    End If

    Return BGGM_NOTLEAP
  End Function

  Private Function CalcCustomMap2Geo(ByVal sCoordSys As String, ByVal dUtmLat As Double, ByVal dUtmDep As Double, ByRef dGeoLat As Double, ByRef dGeoLng As Double) As Integer

    Dim A As Double
    Dim E As Double
    Dim e2 As Double

    Dim Q As Double
    Dim l As Double
    Dim Qc As Double
    Dim Lc As Double
    Dim ac As Double
    Dim yc As Double
    Dim kc As Double
    Dim EC As Double
    Dim Nc As Double

    Dim BB As Double
    Dim AA As Double
    Dim t0 As Double
    Dim d As Double
    Dim D2 As Double
    Dim f As Double
    Dim H As Double
    Dim G As Double
    Dim y0 As Double
    Dim A0 As Double
    Dim Vc As Double
    Dim Uc As Double

    Dim VV1 As Double
    Dim UU1 As Double
    Dim Q1 As Double
    Dim S1 As Double
    Dim tt1 As Double
    Dim V1 As Double
    Dim U1 As Double
    Dim t1 As Double
    Dim X As Double

    Select Case sCoordSys

      Case "SS:BRSO"
        '----- Datum Name = Timbalai
        '----- Ellipsoid Name = Everest 1830 (Modified)
        A = 6377298.561         ' ellipsoid semi major axis
        'fi = 300.8017          ' Inverse flattening
        E = 0.081472981         ' eccentricity
        e2 = 0.006637847        ' eccentricity squared

        Qc = 0.06981317         ' Latitude of Origin = 4?0'00.0000" N
        Lc = 2.00712864         ' Longitude of Origin = 115?0'00.0000" E
        ac = 0.930536611        ' Bearing of Initial Line (Alpha) = 53?8'56.9534"
        yc = 0.927295218        ' Skew to Rectified (Gamma) = 53?7'48.3685"
        EC = 590476.87          ' False Easting at Origin = 590476.87 metres
        Nc = 442857.65          ' False Northing at Origin = 442857.65 metres
        kc = 0.99984            ' Scale Factor at Origin = 0.99984

        '----- constants for BRSO
        BB = (1 + (e2 * (Cos(Qc)) ^ 4 / (1 - e2))) ^ 0.5
        AA = A * BB * kc * (1 - e2) ^ 0.5 / (1 - e2 * (Sin(Qc)) ^ 2)
        t0 = Tan(gcPi / 4 - Qc / 2) / ((1 - E * Sin(Qc)) / (1 + E * Sin(Qc))) ^ (E / 2)
        d = BB * (1 - e2) ^ 0.5 / (Cos(Qc) * (1 - e2 * (Sin(Qc)) ^ 2) ^ 0.5)
        If d < 1 Then D2 = 1 Else D2 = d ^ 2
        f = d + (D2 - 1) ^ 0.5 * Sign(Qc)
        H = f * t0 ^ BB
        G = (f - 1 / f) / 2
        y0 = Asin(Sin(ac) / d)
        A0 = Lc - (Asin(G * Tan(y0))) / BB
        Vc = 0
        'Uc = (AA / BB) * Atan((D2 - 1) ^ 0.5, Cos(ac)) * Sign(Qc)
        Uc = (AA / BB) * Atan(((D2 - 1) ^ 0.5) / Cos(ac)) * Sign(Qc)

        '----- reverse from Map to Geo
        V1 = (dUtmDep - EC) * Cos(yc) - (dUtmLat - Nc) * Sin(yc)
        U1 = (dUtmLat - Nc) * Cos(yc) + (dUtmDep - EC) * Sin(yc) + (Abs(Uc) * Sign(Qc))
        Q1 = Exp(-(BB * V1 / AA))
        S1 = (Q1 - 1 / Q1) / 2
        tt1 = (Q1 + 1 / Q1) / 2
        VV1 = Sin(BB * U1 / AA)
        UU1 = (VV1 * Cos(y0) + S1 * Sin(y0)) / tt1
        t1 = (H / ((1 + UU1) / (1 - UU1)) ^ 0.5) ^ (1 / BB)
        'X = gcPi / 2 - 2 * ATan(t1, 1)
        X = gcPi / 2 - 2 * Atan(t1)

        Q = (X + Sin(2 * X) * (E ^ 2 / 2 + 5 * E ^ 4 / 24 + E ^ 6 / 12 + 13 * E ^ 8 / 360) _
                  + Sin(4 * X) * (7 * E ^ 4 / 48 + 29 * E ^ 6 / 240 + 811 * E ^ 8 / 11520) _
                  + Sin(6 * X) * (7 * E ^ 6 / 120 + 81 * E ^ 8 / 1120) _
                  + Sin(8 * X) * (4279 * E ^ 8 / 161280))

        'l = (A0 - ATan((S1 * Cos(yc) - VV1 * Sin(yc)) / Cos(BB * U1 / AA), 1) / BB)
        l = (A0 - Atan((S1 * Cos(yc) - VV1 * Sin(yc)) / Cos(BB * U1 / AA)) / BB)

        dGeoLat = Q * gcRad2Deg
        dGeoLng = l * gcRad2Deg

    End Select

  End Function

  Private Function CalcCustomGeo2Wgs(ByVal sCoordSys As String, ByVal dGeoLat As Double, ByVal dGeoLng As Double, ByRef dWgsLat As Double, ByRef dWgsLng As Double) As Integer

    Dim i As Integer

    Dim Xs As Double
    Dim Ys As Double
    Dim Zs As Double

    Dim Xt As Double
    Dim Yt As Double
    Dim Zt As Double

    Dim A As Double
    'Dim b As Double
    'Dim rf As Double
    Dim v As Double
    Dim Q As Double
    Dim l As Double
    Dim H As Double
    Dim e2 As Double

    Dim ds As Double
    Dim m As Double
    Dim dX As Double
    Dim dY As Double
    Dim dZ As Double
    Dim Rx As Double
    Dim Ry As Double
    Dim Rz As Double

    Select Case sCoordSys

      Case "SS:BRSO"
        '----- Datum Name = Timbalai
        '----- Ellipsoid Name = Everest 1830 (Modified)
        Q = dGeoLat * gcDeg2Rad
        l = dGeoLng * gcDeg2Rad

        A = 6377298.561         ' ellipsoid semi major axis
        'b = 6356097.554        ' ellipsoid semi minor axis
        'fi = 300.8017          ' Inverse flattening
        'e = 0.081472981         ' eccentricity
        'e2 = 0.006637847        ' eccentricity squared
        e2 = 0.0066378466302    'eccentricity squared
        H = 0                   'height above ellipsoid

        v = A / (1 - e2 * Sin(Q) ^ 2) ^ 0.5

        Xs = (v + H) * Cos(Q) * Cos(l)
        Ys = (v + H) * Cos(Q) * Sin(l)
        Zs = ((1 - e2) * v + H) * Sin(Q)

        '-----Helmert 7-parameter transformation for BRSO to WGS84
        dX = -533.4
        dY = 669.2
        dZ = -52.5
        Rx = 0
        Ry = 0
        Rz = 4.28 / 60 / 60 * gcDeg2Rad
        ds = 9.4
        m = 1 + ds * 0.000001

        Xt = m * (Xs - Rz * Ys + Ry * Zs) + dX
        Yt = m * (Rz * Xs + Ys - Rx * Zs) + dY
        Zt = m * (-Ry * Xs + Rx * Ys + Zs) + dZ

        '-----Geocentric to Geographical conversion for WGS84
        A = 6378137
        'b = 6356752.3142
        e2 = 0.00669438000426089
        'rf = 298.257222932867

        Q = 0
        v = 0
        For i = 1 To 20
          'Q = ATan(Zt + e2 * v * Sin(Q), (Xt ^ 2 + Yt ^ 2) ^ 0.5)
          Q = Atan((Zt + e2 * v * Sin(Q)) / ((Xt ^ 2 + Yt ^ 2) ^ 0.5))
          v = A / (1 - e2 * Sin(Q) ^ 2) ^ 0.5
        Next i
        'L = ATan(Yt, Xt)
        l = Angle(Xt, Yt)
        H = Xt * Sec(l) * Sec(Q) - v

        dWgsLat = Q * gcRad2Deg
        dWgsLng = l * gcRad2Deg

      Case Else

    End Select

  End Function

  Private Function CalcCustomGeo2Map(ByVal sCoordSys As String, ByVal dGeoLat As Double, ByVal dGeoLng As Double, ByRef dUtmLat As Double, ByRef dUtmDep As Double) As Integer

    Dim A As Double
    'Dim fi As Double
    Dim E As Double
    Dim e2 As Double

    Dim Q As Double
    Dim l As Double
    Dim Qc As Double
    Dim Lc As Double
    Dim ac As Double
    Dim yc As Double
    Dim kc As Double
    Dim EC As Double
    Dim Nc As Double

    Dim BB As Double
    Dim AA As Double
    Dim t0 As Double
    Dim d As Double
    Dim D2 As Double
    Dim f As Double
    Dim H As Double
    Dim G As Double
    Dim y0 As Double
    Dim A0 As Double
    Dim Vc As Double
    Dim Uc As Double

    Dim T As Double
    Dim QQ As Double
    Dim SS As Double
    Dim TT As Double
    Dim VV As Double
    Dim UU As Double
    Dim v As Double
    Dim U As Double
    'Dim EE As Double
    'Dim NN As Double

    Select Case sCoordSys

      Case "SS:BRSO"
        '----- Datum Name = Timbalai
        '----- Ellipsoid Name = Everest 1830 (Modified)
        Q = dGeoLat * gcDeg2Rad
        l = dGeoLng * gcDeg2Rad

        A = 6377298.561         ' ellipsoid semi major axis
        'fi = 300.8017          ' Inverse flattening
        E = 0.081472981         ' eccentricity
        'e2 = 0.006637847        ' eccentricity squared
        e2 = 0.0066378466302    'eccentricity squared

        Qc = 0.06981317         ' Latitude of Origin = 4?0'00.0000" N
        Lc = 2.00712864         ' Longitude of Origin = 115?0'00.0000" E
        ac = 0.930536611        ' Bearing of Initial Line (Alpha) = 53?8'56.9534"
        yc = 0.927295218        ' Skew to Rectified (Gamma) = 53?7'48.3685"
        EC = 590476.87          ' False Easting at Origin = 590476.87 metres
        Nc = 442857.65          ' False Northing at Origin = 442857.65 metres
        kc = 0.99984            ' Scale Factor at Origin = 0.99984

        '----- constants for BRSO
        BB = (1 + (e2 * (Cos(Qc)) ^ 4 / (1 - e2))) ^ 0.5
        AA = A * BB * kc * (1 - e2) ^ 0.5 / (1 - e2 * (Sin(Qc)) ^ 2)
        t0 = Tan(gcPi / 4 - Qc / 2) / ((1 - E * Sin(Qc)) / (1 + E * Sin(Qc))) ^ (E / 2)
        d = BB * (1 - e2) ^ 0.5 / (Cos(Qc) * (1 - e2 * (Sin(Qc)) ^ 2) ^ 0.5)
        If d < 1 Then D2 = 1 Else D2 = d ^ 2
        f = d + (D2 - 1) ^ 0.5 * Sign(Qc)
        H = f * t0 ^ BB
        G = (f - 1 / f) / 2
        y0 = Asin(Sin(ac) / d)
        A0 = Lc - (Asin(G * Tan(y0))) / BB
        Vc = 0
        'Uc = (AA / BB) * Atan((D2 - 1) ^ 0.5, Cos(ac)) * Sign(Qc)
        Uc = (AA / BB) * Atan(((D2 - 1) ^ 0.5) / Cos(ac)) * Sign(Qc)

        '----- forward from Geo to Map
        T = Tan(gcPi / 4 - Q / 2) / ((1 - E * Sin(Q)) / (1 + E * Sin(Q))) ^ (E / 2)
        QQ = H / T ^ BB
        SS = (QQ - 1 / QQ) / 2
        TT = (QQ + 1 / QQ) / 2
        VV = Sin(BB * (l - A0))
        UU = (-VV * Cos(y0) + SS * Sin(y0)) / TT
        v = AA * Log((1 - UU) / (1 + UU)) / (2 * BB)
        'U = (AA * Atan((SS * Cos(y0) + VV * Sin(y0)), Cos(BB * (l - A0))) / BB) - (Abs(Uc) * Sign(Qc))
        U = (AA * Atan(((SS * Cos(y0) + VV * Sin(y0))) / (Cos(BB * (l - A0)))) / BB) - (Abs(Uc) * Sign(Qc))

        dUtmDep = v * Cos(yc) + U * Sin(yc) + EC
        dUtmLat = U * Cos(yc) - v * Sin(yc) + Nc

    End Select

  End Function

  Private Function CalcCustomConvergence(ByVal sCoordSys As String, ByVal dGeoLat As Double, ByVal dGeoLng As Double) As Double

    Select Case sCoordSys

      Case "SS:BRSO"

        Dim Ai As Double
        Dim Qc As Double
        Dim Lc As Double
        Dim Q As Double
        Dim L As Double
        Dim A As Double
        Dim F As Double
        Dim b As Double
        Dim e2 As Double
        Dim e As Double
        Dim BB As Double
        Dim p As Double
        Dim P1 As Double
        Dim v As Double
        Dim AA As Double
        Dim po As Double
        Dim C As Double
        Dim wo As Double
        Dim w As Double
        Dim I0 As Double
        Dim I1 As Double
        Dim I2 As Double
        Dim I3 As Double
        Dim Y As Double
        Dim Ydeg As Double
        Dim Yr As Double

        '----- Datum Name = Timbalai
        '----- Ellipsoid Name = Everest 1830 (Modified)
        Q = dGeoLat * gcDeg2Rad                    ' geographical latitude
        L = dGeoLng * gcDeg2Rad                    ' geographical longitude

        Ai = 53.13010236                            ' angle of intitial line of projection that passes through the origin
        Qc = 4 * gcDeg2Rad                          ' Latitude of Origin = 4?0'00.0000" N
        Lc = 109.685520194444 * gcDeg2Rad           ' basic longitude

        A = 6377298.5618                          ' semi major axis of spheroid
        F = 1 / 300.8017                          ' flattening of speroid
        b = A * (1 - F)                       ' semi-minor axis of spheroid
        e2 = ((A ^ 2) - (b ^ 2)) / (A ^ 2)    ' e2
        e = e2 ^ 0.5                                ' eccentricity
        BB = ((1 + (((A ^ 2) - (b ^ 2)) / (b ^ 2)) * (Cos(Qc) ^ 4))) ^ (1 / 2) 'constant

        p = (A * (1 - e2)) / ((1 - ((e2) * ((Sin(Qc)) ^ (2)))) ^ (3 / 2))     ' radius of curvature in the meridian
        P1 = (A * (1 - e2)) / ((1 - (e2 * (Sin(Qc)) ^ 2)) ^ (1.5))             ' radius of curvature in the meridian
        v = p * (1 + ((((A ^ 2) - (b ^ 2)) / (b ^ 2)) * ((Cos(Qc)) ^ 2))) ' radius of curvature in the prime vertical
        AA = BB * ((P1 * v) ^ (1 / 2))                                         ' constant

        po = (A / (1 - e2 * (Sin(Qc)) ^ 2) ^ 0.5) * Cos(Qc)                     ' distance from polar axis
        C = 0.00000299133                                                         ' constant
        wo = Log(Tan((gcPi / 4) + (Qc / 2))) - (e / 2) * Log((1 + e * Sin(Qc)) / (1 - e * Sin(Qc)))  ' isometric latitude for ?O=4?
        w = Log(Tan(gcPi / 4 + Q / 2)) - (e / 2) * Log((1 + e * Sin(Q)) / (1 - e * Sin(Q)))      ' isometric latitude
        I0 = Cosh(BB * w + C)                         ' function associated with convergence calculation
        I1 = 0.8 * Sinh(BB * w + C)                   ' function associated with convergence calculation
        I2 = Cos(BB * (L - Lc))                          ' function associated with convergence calculation
        I3 = 0.8 * Sin((BB) * (L - Lc))                  ' function associated with convergence calculation
        Y = Atan((1.5625 * I1 * I3 + 4 / 3) / (I0 * I2))
        Ydeg = Y * gcRad2Deg
        Yr = Ydeg - Ai

        Return Yr * gcDeg2Rad

      Case Else

    End Select

  End Function

  'Public Function LowInteger(ByRef dValue As Double) As Integer

  '    Dim nCurPos As Short
  '    Dim sText As String

  '    sText = Format(dValue, "0.00000000000000")
  '    nCurPos = InStr(sText, ".")
  '    LowInteger = Val(Left(sText, nCurPos))

  'End Function

  Private Function Angle(ByVal dYValue As Double, ByVal dXValue As Double) As Double

    Dim dAngle As Double

    If dYValue = 0 Then
      dAngle = gcPi / 2 * Sign(dXValue)
    ElseIf dXValue = 0 Then
      dAngle = -gcPi * (Sign(dYValue) < 0)
    Else
      dAngle = Atan(dXValue / dYValue) - (dYValue < 0) * Sign(dXValue) * gcPi
    End If

    If dAngle < 0 Then dAngle = dAngle + 2 * gcPi

    Angle = dAngle

  End Function

  Private Function Sec(ByVal dValue As Double) As Double

    Sec = 1 / Cos(dValue)

  End Function

  Private Function ParseCoordSys(ByVal sCoordSys As String, ByRef dCMOffset As Double) As String

    Dim lCurPos As Integer
    Dim sSystem As String

    If Left(sCoordSys, 3) = "UD:" Then
      lCurPos = 4
      'sSystem = "UD:" & ParseString(lCurPos, sCoordSys, ":")  '-Hank
      'dCMOffset = CDbl(ParseString(lCurPos, sCoordSys, ":")) '-Hank
      sSystem = "UD:" & sCoordSys.Split(":")(1).Trim()
      dCMOffset = CDbl(sCoordSys.Split(":")(2).Trim())   'Zhiqin, Should be (2)
    Else
      sSystem = sCoordSys
      dCMOffset = 0
    End If

    Return sSystem

  End Function

  Public Function csError(ByRef nError As Object) As String

    Dim csMsg As New VB6.FixedLengthString(256)
    Dim sMsg As String

    Select Case nError

      Case 1
        sMsg = "The coordinate was outside the domain of the coordinate system."

      Case 2
        sMsg = "The coordinate conversion/datum shift produced a coordinate outside the domain of the coordinate system."

      Case 3
        sMsg = "The coordinate conversion/datum shift produced a coordinate outside the domain of the coordinate system."

      Case 4
        sMsg = "The intermediary latitude/longitude were outside the range of the appropriate datum conversion function," & vbCrLf
        sMsg = sMsg & "or specific data for the datum conversion is not present on the system."

      Case Else
        Call CS_errmsg(csMsg.Value, Len(csMsg.Value))
        sMsg = csMsg.Value.Trim()

    End Select

    csError = sMsg

  End Function

End Module
