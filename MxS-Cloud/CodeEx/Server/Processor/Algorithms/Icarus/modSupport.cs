using static System.Math;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using System;

namespace Icarus
{
    static class modSupport
    {

        // *************************************************
        // Find the Arc-Sine of an angle given in radians
        // *************************************************
        internal static double ASin(double dValue)
        {
            double ASinRet = default;

            if (dValue > 0.9999999999999d)
            {
                ASinRet = modConstant.gcPiOver2;
            }
            else if (dValue < -0.9999999999999d)
            {
                ASinRet = -modConstant.gcPiOver2;
            }
            else
            {
                ASinRet = Atan(dValue / Sqrt(1d - Pow(dValue, 2d)));
                // ACos = AH_dArcTan2(dValue, Sqr(1 - dValue ^ 2))
            }

            return ASinRet;

        }

        // *************************************************
        // Returns Atn(X/Y)
        // Improved Atn: x/y =  INFINITY or - INFINITY allowed
        // *************************************************
        internal static double ATan(double dX, double dY)
        {

            if (dY == 0d) // the only case that could go wrong with Atn
            {
                if (dX == 0d) // undefined - could be any real number
                {
                    return 0d; // might as well return something
                }
                else if (dX < 0d)
                {
                    return -modConstant.gcPiOver2;
                }
                else // x > 0
                {
                    return modConstant.gcPiOver2;
                }
            }
            else
            {
                return Atan(dX / dY);
            }

        }

        public static double Angle(double dY, double dX)
        {

            if (double.IsNaN(dX))
            {
                dX = 0d;
            }

            if (double.IsNaN(dY))
            {
                dY = 0d;
            }

            if (dX == 0d & dY == 0d)
            {
                return 0d;
            }
            else if (dY == 0d)
            {
                return modConstant.gcPiOver2 * Sign(dX);
            }
            else if (dX == 0d)
            {
                return -modConstant.gcPi * Conversions.ToShort(Sign(dY) < 0);
            }
            else
            {
                return Atan(dX / dY) - Conversions.ToShort(dY < 0d) * Sign(dX) * modConstant.gcPi;
            }

        }

        internal static double Mod360(double dValue)
        {

            if (dValue >= 360d)
            {
                dValue = dValue - 360d;
            }

            if (dValue < 0d)
            {
                dValue = dValue + 360d;
            }

            return dValue;

        }

        internal static double Mod2Pi(double dValue)
        {

            if (dValue >= modConstant.gcTwoPi)
            {
                dValue = dValue - modConstant.gcTwoPi;
            }

            if (dValue < 0d)
            {
                dValue = dValue + modConstant.gcTwoPi;
            }

            return dValue;

        }

        internal static void BitSet(ref int nFlag, int nBit, bool bSet)
        {

            if (bSet)
            {
                nFlag = nFlag | 1 << nBit;
            }
            else
            {
                nFlag = nFlag & ~(1 << nBit);
            }

        }

        internal static bool BitGet(int nFlag, int nBit)
        {

            return Conversions.ToBoolean(nFlag & 1 << nBit);

        }

        // ****************************************************************************
        // *                Copyright (c) 2005 Halliburton Sperry-Sun                 *
        // *==========================================================================*
        // *   Message handler for standard message boxes.                            *
        // *                                                                          *
        // *   Parms: sMessage  - additional information specific to current          *
        // *                      instance of the error.                              *
        // *          nType     - controls the icon,buttons and behavior as follows:  *
        // *                                                                          *
        // *                      Constant              Icon         Buttons          *
        // *                      ********************* ************ ***************  *
        // *                      gcMsgStopOk           STOP         OK               *
        // *                      gcMsgStopOkContinue   STOP         OK               *
        // *                      gcMsgStopOkCancel     STOP         OK/CANCEL        *
        // *                      gcMsgInfoOk           INFORMATION  OK               *
        // *                      gcMsgQuestYesNo       QUESTION     YES/NO           *
        // *                      gcMsgExclYesNoCancel  EXCLAMATION  YES/NO/CANCEL    *
        // *                      gcMsgExclYesNo        EXCLAMATION  YES/NO           *
        // *                      gcMsgExclOkCancel     EXCLAMATION  OK/CANCEL        *
        // *                      gcMsgQuestOkCancel    QUESTION     OK/CANCEL        *
        // *                      gcMsgQuestYesNoCancel QUESTION     YES/NO/CANCEL    *
        // *                      gcMsgInfoYesNo        INFORMATION  YES/NO           *
        // *                                                                          *
        // *          sModule   - module name where error occured                     *
        // *          sProc     - name of procedure (sub or function) where error     *
        // *                      occured                                             *
        // *                                                                          *
        // * Return Value:        Symbolic constant  Value  Meaning                   *
        // *                      *****************  *****  ************************  *
        // *                      vbOK               1      OK button selected.       *
        // *                      vbCancel           2      Cancel button selected.   *
        // *                      vbYes              6      Yes button selected.      *
        // *                      vbNo               7      No button selected.       *
        // *                                                                          *
        // ****************************************************************************
        
        // Modified
        //internal static MsgBoxResult cazMsgBox(string sMessage, int nType, string sModule = "", string sProc = "", object vErrNum = 0)
        internal static MsgBoxResult cazMsgBox(string sMessage, int nType, string sModule = "", string sProc = "", object vErrNum = null)
        {
            MsgBoxResult cazMsgBoxRet = default;

            MsgBoxResult vbResult;

            int nDefaultBtn;
            var nOptions = default(int);

            string sText = "";
            string sAppName;

            // ----- check if the second button should be the default
            if (nType > (int)MsgBoxStyle.DefaultButton3)
            {
                nType = nType - (int)MsgBoxStyle.DefaultButton3;
                nDefaultBtn = (int)MsgBoxStyle.DefaultButton3;
            }
            else if (nType > (int)MsgBoxStyle.DefaultButton2)
            {
                nType = nType - (int)MsgBoxStyle.DefaultButton2;
                nDefaultBtn = (int)MsgBoxStyle.DefaultButton2;
            }
            else
            {
                nDefaultBtn = 0;
            }

            // ----- exit sub if run in silent mode
            if (modGlobal.gbSilentMode)
            {

                // ----- If the error is critical, record the error number and message and continue
                // otherwise, return the positive response to the calling routine and continue.
                switch (nType)
                {

                    case modConstant.gcMsgStopOk:
                        {
                            modGlobal.glErrorNumber = Information.Err().Number;
                            modGlobal.gsErrorMessage = Information.Err().Description;
                            break;
                        }

                    case modConstant.gcMsgExclYesNoCancel:
                    case modConstant.gcMsgQuestYesNoCancel:
                        {
                            if (nDefaultBtn == (int)MsgBoxStyle.DefaultButton2)
                            {
                                cazMsgBoxRet = MsgBoxResult.No;
                            }
                            else
                            {
                                cazMsgBoxRet = MsgBoxResult.Yes;
                            }

                            break;
                        }

                    case modConstant.gcMsgStopOkCancel:
                    case modConstant.gcMsgExclOkCancel:
                    case modConstant.gcMsgQuestOkCancel:
                        {
                            cazMsgBoxRet = MsgBoxResult.Ok;
                            break;
                        }

                    default:
                        {
                            modGlobal.glErrorNumber = 0;
                            modGlobal.gsErrorMessage = "";
                            break;
                        }

                }

                return cazMsgBoxRet;

            }

            switch (nType)
            {

                // ----- Critical error
                case modConstant.gcMsgStopOk:
                    {

                        switch (Information.Err().Number)
                        {
                            default:
                                {
                                    sText = "A critical error has occurred... " + Environment.NewLine + Environment.NewLine;
                                    sText = sText + sMessage + Environment.NewLine;
                                    sText = sText + "Module:    " + Constants.vbTab + sModule + Environment.NewLine;
                                    sText = sText + "Procedure: " + Constants.vbTab + sProc + Environment.NewLine;
                                    if (Information.Err().Number == 0)
                                    {
                                        sText = sText + Environment.NewLine + "Please contact Software Support for more information.";
                                        sText = sText + Information.Err().Source;
                                    }
                                    else
                                    {
                                        //TODO: Suhail - Depends on VB
                                        //sText = sText + "Error: " + Constants.vbTab + Constants.vbTab + Microsoft.VisualBasic.Compatibility.VB6.Support.Format(Information.Err().Number) + Environment.NewLine;
                                        sText = sText + "Error: " + Constants.vbTab + Constants.vbTab +(Information.Err().Number) + Environment.NewLine;
                                        sText = sText + "Description: " + Constants.vbTab + Conversion.ErrorToString(Information.Err().Number) + Environment.NewLine;
                                        sText = sText + Environment.NewLine + "Please contact Software Support with this information.";
                                    }
                                    nOptions = (int)MsgBoxStyle.Critical + nDefaultBtn;
                                    break;
                                }

                        }

                        break;
                    }

                // ----- Severe error -> Stop then OK and continue
                case modConstant.gcMsgStopOkContinue:
                    {
                        sText = sMessage + Environment.NewLine;
                        if (Strings.Len(sModule) != 0)
                            sText = sText + Environment.NewLine + "Mod:  " + Constants.vbTab + sModule + Environment.NewLine;
                        if (Strings.Len(sProc) != 0)
                            sText = sText + "Proc: " + Constants.vbTab + sProc + Environment.NewLine;
                        nOptions = Conversions.ToShort((int)MsgBoxStyle.OkOnly + (int)MsgBoxStyle.Critical);
                        break;
                    }

                // ----- Yes/No Prompt with exclamation
                case modConstant.gcMsgExclYesNo:
                    {
                        sText = sMessage + Environment.NewLine;
                        if (Strings.Len(sModule) != 0)
                            sText = sText + "Mod:  " + Constants.vbTab + sModule + Environment.NewLine;
                        if (Strings.Len(sProc) != 0)
                            sText = sText + "Proc: " + Constants.vbTab + sProc + Environment.NewLine;
                        nOptions = (int)MsgBoxStyle.YesNo + (int)MsgBoxStyle.Exclamation + nDefaultBtn;
                        break;
                    }

                // ----- OK/Cancel Prompt with exclamation
                case modConstant.gcMsgExclOkCancel:
                    {
                        sText = sMessage + Environment.NewLine;
                        if (Strings.Len(sModule) != 0)
                            sText = sText + "Mod:  " + Constants.vbTab + sModule + Environment.NewLine;
                        if (Strings.Len(sProc) != 0)
                            sText = sText + "Proc: " + Constants.vbTab + sProc + Environment.NewLine;
                        nOptions = (int)MsgBoxStyle.OkCancel + (int)MsgBoxStyle.Exclamation + nDefaultBtn;
                        break;
                    }

                // ----- Yes/No/Cancel Prompt with exclamation
                case modConstant.gcMsgExclYesNoCancel:
                    {
                        sText = sMessage + Environment.NewLine;
                        if (Strings.Len(sModule) != 0)
                            sText = sText + "Mod:  " + Constants.vbTab + sModule + Environment.NewLine;
                        if (Strings.Len(sProc) != 0)
                            sText = sText + "Proc: " + Constants.vbTab + sProc + Environment.NewLine;
                        nOptions = (int)MsgBoxStyle.YesNoCancel + (int)MsgBoxStyle.Exclamation + nDefaultBtn;
                        break;
                    }

                // ----- OK with Info icon
                case modConstant.gcMsgInfoOk:
                    {

                        switch (Information.Err().Number)
                        {
                            default:
                                {
                                    sText = sMessage + Environment.NewLine;
                                    if (Strings.Len(sModule) != 0)
                                        sText = sText + "Mod:  " + Constants.vbTab + sModule + Environment.NewLine;
                                    if (Strings.Len(sProc) != 0)
                                        sText = sText + "Proc: " + Constants.vbTab + sProc + Environment.NewLine;
                                    nOptions = (int)MsgBoxStyle.Information + (int)MsgBoxStyle.OkOnly + nDefaultBtn;
                                    break;
                                }

                        }

                        break;
                    }

                // ----- Yes/No with Info icon
                case modConstant.gcMsgInfoYesNo:
                    {
                        sText = sMessage + Environment.NewLine;
                        if (Strings.Len(sModule) != 0)
                            sText = sText + "Mod:  " + Constants.vbTab + sModule + Environment.NewLine;
                        if (Strings.Len(sProc) != 0)
                            sText = sText + "Proc: " + Constants.vbTab + sProc + Environment.NewLine;
                        nOptions = (int)MsgBoxStyle.Information + (int)MsgBoxStyle.YesNo + nDefaultBtn;
                        break;
                    }

                // ----- Yes/No question
                case modConstant.gcMsgQuestYesNo:
                    {
                        sText = sMessage + Environment.NewLine;
                        nOptions = (int)MsgBoxStyle.Question + (int)MsgBoxStyle.YesNo + nDefaultBtn;
                        break;
                    }

                // ----- OK/Cancel question
                case modConstant.gcMsgQuestOkCancel:
                    {
                        sText = sMessage + Environment.NewLine;
                        nOptions = (int)MsgBoxStyle.Question + (int)MsgBoxStyle.OkCancel + nDefaultBtn;
                        break;
                    }

                // ----- Yes/No/Cancel question
                case modConstant.gcMsgQuestYesNoCancel:
                    {
                        sText = sMessage + Environment.NewLine;
                        nOptions = (int)MsgBoxStyle.Question + (int)MsgBoxStyle.YesNoCancel + nDefaultBtn;
                        break;
                    }

                // ----- OK/Cancel with stop icon
                case modConstant.gcMsgStopOkCancel:
                    {
                        Interaction.Beep();
                        sText = sMessage + Environment.NewLine;
                        nOptions = (int)MsgBoxStyle.Critical + (int)MsgBoxStyle.OkCancel + nDefaultBtn;
                        break;
                    }

            }

            // '----- hide the progress meter if it's loaded
            // For i = Forms.Count - 1 To 0 Step -1
            // 
            // If Forms(i).Name = "frmMessage" Then
            // bHideMeter = True
            // Forms(i).Hide
            // Exit For
            // End If
            // 
            // Next i

            // ----- display the message
            //TODO: Suhail - Depends on VB
            sAppName = modIcarus.gcAppName + " ";// + Microsoft.VisualBasic.Compatibility.VB6.Support.Format(My.MyProject.Application.Info.Version.Major / 100d, "0.00") + "." + Microsoft.VisualBasic.Compatibility.VB6.Support.Format(My.MyProject.Application.Info.Version.Minor, "00") + "." + Microsoft.VisualBasic.Compatibility.VB6.Support.Format(My.MyProject.Application.Info.Version.Revision, "000");
            vbResult = Interaction.MsgBox(sText, (MsgBoxStyle)nOptions, sAppName);

            // ----- if this is a critical error...
            // unless the user clicked on the retry button
            if (nType == modConstant.gcMsgStopOk)
            {
                // Stop
            }

            return vbResult;

        }

    }
}