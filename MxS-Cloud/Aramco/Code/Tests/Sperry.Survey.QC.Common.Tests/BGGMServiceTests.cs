using System;
using System.IO;
using Sperry.Survey.QC.Common.Models;
using Sperry.Survey.QC.Common.Services;
using Xunit;

namespace Sperry.Survey.QC.Common.Tests
{
    /// <summary>
    /// Integration tests for BGGMService coefficient-file selection.
    /// Uses the real libbggm DLL and the bggm2024/bggm2026 coefficient files copied to the output folder.
    /// </summary>
    public class BGGMServiceTests
    {
        public BGGMServiceTests()
        {
            Directory.CreateDirectory(@"C:\temp"); // DLL writes its error file here
        }

        private static BGGMResult Calc(DateTime date, string coeff) =>
            BGGMService.Calculate(new BGGMInput
            {
                Latitude = 26.3,
                Longitude = 50.1,
                Depth = 3.0,
                Date = date,
                CoefficientInput = coeff
            });

        [Fact]
        public void CoefficientFiles_AreCopiedToOutput()
        {
            string dir = Path.Combine(AppContext.BaseDirectory, "BGGM", "Coefficients");
            Assert.True(File.Exists(Path.Combine(dir, "bggm2024.dat")));
            Assert.True(File.Exists(Path.Combine(dir, "bggm2026.dat")));
        }

        [Theory]
        [InlineData("auto")]
        [InlineData("AUTO")]
        [InlineData("")]
        [InlineData(null)]
        public void Auto_2026Date_UsesLatest2026File(string coeff)
        {
            var r = Calc(new DateTime(2026, 3, 1), coeff);

            Assert.True(r.Success, r.ErrorMessage);
            Assert.Equal("bggm2026.dat", r.CoefficientFile);
            Assert.InRange(r.Mf_f, 30000, 60000);   // plausible total field (nT)
            Assert.InRange(r.Mf_s, 0, 90);          // plausible dip (deg)
        }

        [Fact]
        public void Auto_2025Date_PrefersNewest2026File()
        {
            var r = Calc(new DateTime(2025, 6, 1), "auto");

            Assert.True(r.Success, r.ErrorMessage);
            Assert.Equal("bggm2026.dat", r.CoefficientFile);
        }

        [Fact]
        public void ExplicitYear_StillUsesRequestedFile()
        {
            var r = Calc(new DateTime(2025, 6, 1), "2024");

            Assert.True(r.Success, r.ErrorMessage);
            Assert.Equal("bggm2024.dat", r.CoefficientFile);
        }

        [Fact]
        public void Auto_And_Explicit2026_GiveIdenticalResults()
        {
            var date = new DateTime(2026, 3, 1);
            var auto = Calc(date, "auto");
            var explicit2026 = Calc(date, "2026");

            Assert.Equal(explicit2026.Mf_f, auto.Mf_f, 6);
            Assert.Equal(explicit2026.Mf_s, auto.Mf_s, 6);
            Assert.Equal(explicit2026.Mf_d, auto.Mf_d, 6);
        }

        [Fact]
        public void Models2024And2026_ProduceDifferentValues()
        {
            var date = new DateTime(2025, 6, 1);
            var r2024 = Calc(date, "2024");
            var r2026 = Calc(date, "2026");

            Assert.True(r2024.Success && r2026.Success);
            Assert.NotEqual(r2024.Mf_f, r2026.Mf_f);
        }

        [Fact]
        public void Auto_DateOutsideAllModels_FailsGracefully()
        {
            var r = Calc(new DateTime(2035, 1, 1), "auto");

            Assert.False(r.Success);
            Assert.Contains("after the valid range", r.ErrorMessage);
            Assert.Equal(0, r.Mf_f);
        }
    }
}
