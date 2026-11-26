
namespace Icarus
{
    static class modConstant
    {

        // Friend Const gcSperrySun As String = "Halliburton - Sperry Drilling Services"
        // Friend Const gcCopyRight As String = "Copyright© 2007"
        // Friend Const gcSupport As String = "OpTec Support: (780) 955-6640"
        // Friend Const gcEMail As String = "stuart.sargeant@halliburton.com"

        internal const double gcPi = 3.14159265358979d; // 180°
        internal const double gcRad2Deg = 180d / gcPi; // 180/pi
        internal const double gcDeg2Rad = gcPi / 180d; // pi/180
        internal const double gcTwoPi = 2d * gcPi; // 360°
        internal const double gcPiOver2 = gcPi / 2d; // 90°
                                                     // Friend Const gcPiOver4 As Double = gcPi / 4 '45°
        internal const double gc3PiOver2 = 3d * gcPi / 2d; // 270°
        internal const double gcInfinity = 1.0E+30d;
        // Friend Const gcEpsilon As Double = 1.0E-30
        // Friend Const gcFeet2Meters As Double = 0.3048
        // Friend Const gcMeters2Feet As Double = 1 / gcFeet2Meters


        // ----- cazMsgBox Constants                 Icon         Buttons             Behavior
        // ~~~~~~~~~~~~~~~~~~                 ************ ******************* **********************
        internal const int gcMsgStopOk = 0; // STOP         OK                  Terminates Application
        internal const int gcMsgExclYesNo = 1; // EXCLAMATION  YES/NO              Non-Terminal
        internal const int gcMsgInfoOk = 2; // INFORMATION  OK                  Non-Terminal
        internal const int gcMsgQuestYesNo = 3; // QUESTION     YES/NO              Non-Terminal
        internal const int gcMsgStopOkCancel = 4; // STOP         OK/CANCEL           Non-Terminal
        internal const int gcMsgExclOkCancel = 5; // EXCLAMATION  OK/CANCEL           Non-Terminal
        internal const int gcMsgExclYesNoCancel = 6; // EXCLAMATION  YES/NO/CANCEL       Non-Terminal
        internal const int gcMsgQuestOkCancel = 7; // QUESTION     OK/CANCEL           Non-Terminal
        internal const int gcMsgQuestYesNoCancel = 8; // QUESTION     YES/NO/CANCEL       Non-Terminal
        internal const int gcMsgStopOkContinue = 9; // STOP         OK                  Non-Terminal
        internal const int gcMsgInfoYesNo = 10; // INFORMATION  YES/NO              Non-Terminal

    }
}