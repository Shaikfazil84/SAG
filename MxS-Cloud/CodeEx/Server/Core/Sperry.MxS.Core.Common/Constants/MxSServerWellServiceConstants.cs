namespace Sperry.MxS.Core.Common.Constants
{
    public class MxSServerWellServiceConstants
    {
        public const int limitTimeRangeSecond = 600;
        public const int limitDepthRangeFeet = 50;
        public const string UnlinkToInsiteWellMessage = " Well {0} is unassigned from the originating INSITE well.";
        public const string LinkToInsiteWellMessage = "Well {0} is assigned to the originating INSITE well";
        public const string LinkToInsiteWellFailedMessage = "Failed to assign to the originating INSITE well.";
        public const string CantActiveLinkToInsiteWellWhenCreateWellMessage = "Can't perform assign INSITE well action on creating well.";
        public const string ConflictInsiteWellMessage = "A well with Well ID \"{0}\" and Well Name \"{1}\" already exists. If you continue assigining the existing Well ID to the new well, the existing well will no longer be used for sending and receiving data to the RT agent. Do you want to continue?";
        public const string LockedByOthersMessage = " Warning: there is already a well with well ID “{0}” (and well name “{1}”), which is locked by {2}. Please unlock it first.";
        public const string MoreThanOneWellLinkToInsiteWellErrorMessage = "More than 1 well has the same INSITE well Id.";

    }
}
