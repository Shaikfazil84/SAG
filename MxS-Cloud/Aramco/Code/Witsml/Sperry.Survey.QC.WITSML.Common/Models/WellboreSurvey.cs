using Sperry.Survey.QC.Witsml.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.Survey.QC.Witsml.Common.Models
{
    public class WellboreSurvey
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid WellboreStateId { get; set; }

        public SurveyStatusEnum SurveyStatus { get; set; } = SurveyStatusEnum.Unknown;

        public string StatusMessage { get; set; } = "";

        public DatabaseMember<DateTime?> DTimStn { get; set; } = new DatabaseMember<DateTime?>();

        public DatabaseMember<string> TypeTrajStation { get; set; } = new DatabaseMember<string>("");

        public DatabaseMember<double?> MeasuredDepth { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> TVD { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> Inclination { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> Azimuth { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> MagneticToolface { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> GravityToolface { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> DispNS { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> DispEW { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> VerticalSection { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> DogLegSeverity { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> RateTurn { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> RateBuild { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<bool> GravAccelCorUsed { get; set; } = new DatabaseMember<bool>();

        public DatabaseMember<bool> MagXAxialCorUsed { get; set; } = new DatabaseMember<bool>();

        public DatabaseMember<bool> SagCorUsed { get; set; } = new DatabaseMember<bool>();

        public DatabaseMember<bool> MagDrlstrCorUsed { get; set; } = new DatabaseMember<bool>();

        public DatabaseMember<double?> GravTotalFieldReference { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> MagTotalFieldReference { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> MagDipAngleReference { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<string> StatusTrajStation { get; set; } = new DatabaseMember<string>();

        public DatabaseMember<double?> GravAxialRaw { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> GravTran1Raw { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> GravTran2Raw { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> MagAxialRaw { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> MagTran1Raw { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> MagTran2Raw { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> StnMagDeclUsed { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> StnGridConUsed { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> MagTotalFieldCalc { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> MagDipAngleCalc { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> GravTotalFieldCalc { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> Latitude { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> Longitude { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> Easting { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> Northing { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> LocalX { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> LocalY { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<DateTime?> DTimCreation { get; set; } = new DatabaseMember<DateTime?>();

        public DatabaseMember<DateTime?> DTimLastChange { get; set; } = new DatabaseMember<DateTime?>();

        public DatabaseMember<string> ItemState { get; set; } = new DatabaseMember<string>();

        public DatabaseMember<string> DefaultDatum { get; set; } = new DatabaseMember<string>();

    }
}
