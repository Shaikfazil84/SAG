
namespace Cazandra
{

    static class modConstant
    {

        public const string gcSperrySun = "Halliburton - Sperry Drilling Services";
        public const string gcCopyRight = "Copyright?2005";
        public const string gcSupport = "OpTec Support: (780) 955-6640";
        public const string gcEMail = "stuart.sargeant@halliburton.com";

        public const double gcPi = 3.14159265358979d; // 180?
        public const double gcRad2Deg = 180d / gcPi; // 180/pi
        public const double gcDeg2Rad = gcPi / 180d; // pi/180
        public const double gcTwoPi = 2d * gcPi; // 360?
        public const double gcPiOver2 = gcPi / 2d; // 90?
        public const double gcPiOver4 = gcPi / 4d; // 45?
        public const double gc3PiOver2 = 3d * gcPi / 2d; // 270?
        public const double gcInfinity = 1.0E+30d;
        public const double gcEpsilon = 1E-30d;
        public const double gcFeet2Meters = 0.3048d;
        public const double gcMeters2Feet = 1d / gcFeet2Meters;

        // '----- Colors
        // Public Const gcMaroon = &H80&
        // Public Const gcGreen = &H8000&
        // Public Const gcOlive = &H8080&
        public const int gcNavy = 0x800000;
        // Public Const gcPurple = &H800080
        // Public Const gcTeal = &H808000
        public const int gcGrey = 0x808080;
        public const int gcSilver = 0xC0C0C0;
        // Public Const gcCanary = &H80FFFF
        // Public Const gcLtBlue = &HFFC0C0 '&HFFFFC0
        // Public Const gcPink = &HE0E0FF  '&HC0C0FF
        // 
        // Public Const gcNull = ""
        // Public Const gcComma = ","

        // ----- cazMsgBox Constants                 Icon         Buttons             Behavior
        // ~~~~~~~~~~~~~~~~~~                 ************ ******************* **********************
        public const short gcMsgStopOk = 0; // STOP         OK                  Terminates Application
        public const short gcMsgExclYesNo = 1; // EXCLAMATION  YES/NO              Non-Terminal
        public const short gcMsgInfoOk = 2; // INFORMATION  OK                  Non-Terminal
        public const short gcMsgQuestYesNo = 3; // QUESTION     YES/NO              Non-Terminal
        public const short gcMsgStopOkCancel = 4; // STOP         OK/CANCEL           Non-Terminal
        public const short gcMsgExclOkCancel = 5; // EXCLAMATION  OK/CANCEL           Non-Terminal
        public const short gcMsgExclYesNoCancel = 6; // EXCLAMATION  YES/NO/CANCEL       Non-Terminal
        public const short gcMsgQuestOkCancel = 7; // QUESTION     OK/CANCEL           Non-Terminal
        public const short gcMsgQuestYesNoCancel = 8; // QUESTION     YES/NO/CANCEL       Non-Terminal
        public const short gcMsgStopOkContinue = 9; // STOP         OK                  Non-Terminal
        public const short gcMsgInfoYesNo = 10; // INFORMATION  YES/NO              Non-Terminal

        // ----- Error Message Constants
        // ~~~~~~~~~~~~~~~~~~~~~~~
        // Public Const gcErrorNone = 0                    ' no error number.
        // Public Const gcErrorWarning = 1                ' non-critical (non-terminal) error.
        // '''Public Const gcErrorInfo = 2                ' informational  warning.
        // Public Const gcErrorConfirm = 3                ' confirmational message.
        // Public Const gcErrorError = 4                  ' illegal error but non-terminal.
        public const short gcErrorInvalidCall = 5; // invalid procedure call or argument
                                                   // Public Const gcErrorOverflow = 6                ' numeric overflow
                                                   // Public Const gcErrorSubOutOfRange = 9           ' Subscript out of range
                                                   // Public Const gcErrorDivideByZero = 11           ' Divide by zero
                                                   // Public Const gcErrorBadFileName = 52            ' Bad file name or number
                                                   // Public Const gcErrorDosFileNotFound = 53
                                                   // Public Const gcErrorFileExists = 58            ' File/Path already exists.
                                                   // Public Const gcErrorInputPastEnd = 62           ' attempted to read past end of file
                                                   // Public Const gcErrorPathUnavailable = 68        ' Path unavailable.
                                                   // Public Const gcErrorPermissionDenied = 70       ' Access Denied.
                                                   // Public Const gcErrorAccessDenied = 75           ' Access Denied.
                                                   // Public Const gcErrorPathNotFound = 76           ' Path not found.
                                                   // Public Const gcErrorInvalidNull = 94
                                                   // Public Const gcErrorObjectNotSet = 91           ' Object variable not set.
                                                   // Public Const gcErrorObjectDefined = 364         ' Application Defined or Object Defined Error
                                                   // Public Const gcErrorUnableToUnload = 365        ' Unable to unload in this context error
                                                   // Public Const gcErrorInvalidPropertyValue = 380  ' Invalid property value
                                                   // Public Const gcErrorInvalidArrayIndex = 381     ' Invalid property array value
                                                   // Public Const gcErrorNotInCollection = 424       ' Item not found in this collection
                                                   // Public Const gcErrorInvalidObjectUse = 425     ' Invalid object use
                                                   // Public Const gcErrorInvalidProperty = 438       ' object doen't support this property or method
                                                   // Public Const gcErrorOleAutomation = 440         ' OLE Automation Error
                                                   // Public Const gcErrorInvalidPicture = 481        ' Invalid Picture
                                                   // Public Const gcErrorInvalidToolBand = 2006      '
                                                   // Public Const gcErrorInvalidToolBar = 2007       '
                                                   // Public Const gcErrorReserved = 3000             ' Reserved error, there is no message for this error.
                                                   // Public Const gcErrorObjNotFound = 3011          ' Couldn't find object.
                                                   // Public Const gcErrorNoRecord = 3021             ' No Current Record.
                                                   // Public Const gcErrorDuplicateValue = 3022       ' Duplicate value in index, primary key, or relationship.  Changes were unsuccessful.
                                                   // Public Const gcErrorFieldNotFound = 3018       ' Couldn't find field.
                                                   // Public Const gcErrorFileNotFound = 3024         ' Couldn't find file.
                                                   // Public Const gcErrorInvalidPassword = 3031
                                                   // Public Const gcErrorPermissionDeny = 3033
                                                   // Public Const gcErrorIncompatibleDB = 3041       ' Incompatible database version.
                                                   // Public Const gcErrorDiskOrNetErr = 3043         ' Disk or network error.
                                                   // Public Const gcErrorInvalidPath = 3044          ' isn't a valid path.
                                                   // Public Const gcErrorFileInUse = 3045            ' file already in use.
                                                   // Public Const gcErrorDBCorrupt = 3049            ' Can't open database. It may not be a Microsoft Access database, or the file may be corrupt.
                                                   // Public Const gcErrorCantOpen = 3051             ' Couldn't open file.
                                                   // Public Const gcErrorQueryNotFound = 3078        ' Jet
                                                   // '''Public Const gcErrorRecordDeleted = 3167    ' Record is deleted.
                                                   // Public Const gcErrorLockedByUser = 3186         ' Couldn't save, currently locked by user ? on machine ?.
                                                   // Public Const gcErrorDBInUse = 3196              ' Couldn't use, database already in use.
                                                   // Public Const gcErrorDataHasChanged = 3197       ' Data has changed, operation stopped
                                                   // '''Public Const gcErrorIntegrity = 3201        ' Referential integrity violated
                                                   // Public Const gcErrorDBExists = 3204             ' Database already exists.
                                                   // Public Const gcErrorInvalidObject = 3263       ' Invalid database object.
                                                   // Public Const gcErrorNameNotFound = 3265         ' Name not found in this collection.
                                                   // '''Public Const gcErrorObjNotValid = 3420      ' Object is invalid or no longer set.
                                                   // Public Const gcErrorDataType = 3421             ' Data Type Conversion Error

    }
}