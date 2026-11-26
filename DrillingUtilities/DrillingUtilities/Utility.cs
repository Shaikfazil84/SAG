using System;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;
using System.Data;
using System.Data.SqlClient;

namespace Sperry.Drilling
{
    public enum GeoPilot : int
    {
        Geo5200 = 1483,
        Geo5200EDL = 2794,
        Geo5200XL = 2388,
        Geo5200Flex = 2072,
        Geo5200FlexWearBand = 2263,
        Geo7600 = 1366,
        Geo7600EBU = 2252,
        Geo7600175C25KSI = 2387,
        Geo760022KSI = 2386,
        Geo7600BOT = 2183,
        Geo7600BOTEBU = 2462,
        Geo7600BOT175C25KSI = 2463,
        Geo7600BOT22KSI = 2464,
        Geo7600EDL = 2469,
        Geo7600EDLBOT = 2468,
        Geo7600Flex = 2073,
        Geo7600XL175C30KSI = 2391,
        Geo7600XL25KSI = 2389,
        Geo7600XLBOT175C30KSI = 2465,
        Geo7600XLBOT25KSI = 2466,
        Geo7600HYBRID = 2814,
        Geo9600 = 1367,
        Geo9600175C25KSI = 2558,
        Geo960030KSI = 2385,
        Geo9600EDL = 2467,
        Geo9600Flex = 2074,
        Geo9600XL175C30KSI = 2392,
        Geo9600XL25KSI = 2390,
    }

    public enum EZPilot : int
    {
        EZ1225MK3 = 1751,
        EZ850MK3 = 1752,
        EZ850MK4 = 2179

    }

    public enum VPilot : int
    {
        V9600 = 2180,
        MOTOR_8IN = 2306,
        MOTOR_9625IN = 2307

    }

    public class GegulusGUID
    {
        public const string Regulus_NoFlex = "696ec7ae-a849-46a7-9689-5ddebb84712e";
        public const string Regulus_Standard = "8d7b5661-d59e-4db6-88c0-6164b7d28018";
        public const string Regulus_SuperFlex = "3fb63def-b2f4-448d-9f60-81bfbab2636b";
    }

    public class iCruiseUtility
    {
        public const string DDE_SERVER = "Sperry.DDEWebServer";

        public const string iCruise_45 = "17456a53-5845-4c2a-8c56-14ce15972fa9";
        public const string iCruise_45_FLEX = "10ecc99a-3ac6-4705-a6a9-87578889aff6";
        public const string iCruise_45_IBS = "0e9c1e0b-5381-48f0-906f-7760de8a2947";
        public const string iCruise_45_NoFlex_650_Hole = "19caa495-6dd5-4bd1-9e77-9daa843bc26b";
        public const string iCruise_45_SuperFlex_650_Hole = "03f25dba-f37d-4ca5-b00c-2bb565c96490";

        public const string iCruise_475_NoFlex_6_Hole = "cc66905f-988a-4962-b6cd-448a569f1ed6";
        public const string iCruise_475_NoFlex_625_Hole = "8146b5fa-7a48-4583-9db1-5d06040e430c";
        public const string iCruise_475_SuperFlex_625_Hole = "879e1e74-cea0-42d7-b7aa-2861d363349f";

        public const string iCruise_475_NoFlex_6125_Hole = "17456a53-5845-4c2a-8c56-14ce15972fa9";
        public const string iCruise_475_SuperFlex_6125_Hole = "10ecc99a-3ac6-4705-a6a9-87578889aff6";
        public const string iCruise_475_NoFlex_675_Hole = "e0719dab-7c66-43dc-b445-62d519bac0e8";
        public const string iCruise_475_SuperFlex_675_Hole = "04603d64-fd36-4d35-a488-5137da6c3307";
        
        public const string iCruise_675_NoFlex_8375_Hole = "df3dd22b-97a4-4de9-9121-9ff4e00d1fb3";
        public const string iCruise_675_ToolFlex_8375_Hole = "4aa04e94-5d61-4731-bb61-cf01078d67dc";
        public const string iCruise_675_SuperFlex_8375_Hole = "52ff888f-5ac7-468b-b7a3-f7da0888c90c";

        public const string iCruise_675_NoFlex_850_Hole = "af35662b-ab95-44b3-ab2a-f6c145e3fcb7";
        public const string iCruise_675_ToolFlex_850_Hole = "14fd6ef5-d382-490b-97bb-65e3852ce9d7";
        public const string iCruise_675_SuperFlex_850_Hole = "e02fcfa7-e53e-49be-993d-edd51915ba1b";


        public const string iCruise_675_NoFlex_875_Hole = "f4c3a0e9-830d-4d61-9698-3ca05acbf8d5";
        public const string iCruise_675_ToolFlex_875_Hole = "2012e3d8-3cc6-4d39-a77f-2aaa26248952";
        public const string iCruise_675_SuperFlex_875_Hole = "d4a0b035-46ed-4f3c-ae52-c3b62f7f17c2";


        public const string iCruise_8_Flex_1225_Hole = "5232c220-a9e0-48b7-a5a5-e7b0c713a5a7";
        public const string iCruise_8_NoFlex_1225_Hole = "667289d7-bc0a-4627-9d40-a95f2a3f455a";

        public const string iCruise_8_Flex_12_Hole = "a06189d0-97d3-4c71-8841-1fc62502e1b6";
        public const string iCruise_8_NoFlex_12_Hole = "ec4729bf-e2b2-46bc-beba-3c9350a3f5cc";

        public const string iCruise_95 = "34ee3b36-2fcc-4a0a-b828-436b97de0a33";
        public const string iCruise_95_ILS = "2c7a4679-612f-485d-bcc1-f71e9b9c87cf";

        public const string iCruise_95_NoFlex_145_Hole = "f7614dee-8407-45c2-86bd-f0e0e9e09f9f";
        public const string iCruise_95_NoFlex_1475_Hole = "d3ce062f-ed17-437f-9f60-3b19e0e29976";
        public const string iCruise_95_NoFlex_ILS_145_Hole = "0bea6982-5b9a-4daa-89b1-69dff3e0c26e";
        public const string iCruise_95_NoFlex_ILS_1475_Hole = "732e8b96-a13b-4fae-a845-6957a3cf492c";



        public const string iCruise_95_Slk_X_16_Hole = "b133365d-f241-4e2e-ae31-b9f3edc1527d";
        public const string iCruise_95_Slk_X_165_Hole = "4578453b-1a96-42b0-9ce9-79ce5d50d8f3";
        public const string iCruise_95_ILS_Stab_16_Hole = "809b0cee-5ff5-4781-b370-d7a9e4da4f8b";
        public const string iCruise_95_ILS_Stab_165_Hole = "905ffafd-c66b-4979-9eb1-89749670aa81";


        public const string iCruise_675_NoFlex_9875_Hole = "7c404127-50c7-442f-b2d1-6db7f4c20642";
        public const string iCruise_675_ToolFlex_9875_Hole = "b0d76702-4ab3-466f-b6d3-630da992e879";
        public const string iCruise_675_SuperFlex_9875_Hole = "09ebf7aa-4673-4c80-9285-605eb5e0b8c7";

        public const string iCruise_95_NoFlex_ILS_18125_Hole = "9e3179a4-e60b-4fe4-9497-0ec85d972be8";
        public const string iCruise_95_NoFlex_18125_Hole = "a562936f-9764-479c-a5e8-3e6e6c98eb4a";

        public const string iCruise_8_NoFlex_10625_Hole = "aa193087-75e1-4537-b62e-28125246329d";
        public const string iCruise_8_ToolFlex_10625_Hole = "92e181ba-63c2-424a-a3c0-340792373523";

        public const string BrightStar_675_NoFlex_8375_Hole = "f2bd538b-07f6-4bb2-bc42-f64bdd783bd0";
        public const string BrightStar_675_NoFlex_8500_Hole = "a735bf78-0929-4eb3-ab50-b3efa559d86c";
        public const string BrightStar_675_NoFlex_8750_Hole = "6f769b69-a54e-4190-9fff-36290ab5864a";
        public const string BrightStar_675_NoFlex_9500_Hole = "d4992897-fda7-4e8f-a70b-29e34332451b";
        public const string BrightStar_675_NoFlex_9875_Hole = "a79c2589-98b6-46d5-95a7-183f022e7dd8";

        public const string BrightStar_800_NoFlex_1200_Hole = "32033b6e-d792-4068-bb4b-f44206a1fd24";
        public const string BrightStar_800_NoFlex_1225_Hole = "f9665a34-d82f-4b7a-9735-a6b8816fdaee";
        public const string BrightStar_800_NoFlex_10625_Hole = "d9dca144-1043-454c-960c-001ab77c7707";

        public const string iCruise_475_NO_FLEX_6125_HOLE_HAL40_ILS = "eedb58b0-6d6a-4d3c-b0d0-c180b146c374";
        public const string iCruise_475_SUPFLEX_6125_HOLE_HAL40_ILS = "a4558ce8-d865-43b4-b0d5-5bd76e040b52";
        public const string iCruise_475_NO_FLEX_650_HOLE_HAL40_ILS = "80cb2fe8-6c0d-4fa4-93dc-186ad4922c50";
        public const string iCruise_475_SUPFLEX_650_HOLE_HAL40_ILS = "74cb688d-6294-4a1c-817c-d67f2b4ff832";
        public const string iCruise_475_NOFLEX_675_HOLE_HAL40_ILS = "9df8e6cf-9a7d-420e-af21-a208db4caf56";
        public const string iCruise_475_SUPFLEX_675_HOLE_HAL40_ILS = "adc7f285-0cbf-4d73-845a-4ae954b23143";
        public const string iCruise_475_NO_FLEX_625_HOLE_HAL40_ILS = "478eb9d3-d53b-487a-a198-b381707291bf";
        public const string iCruise_475_SUPFLEX_625_HOLE_HAL40_ILS = "695b4e50-c38d-408a-bf00-ef7f304d5669";

        public const string iCruise_675_NoFlex = "af35662b-ab95-44b3-ab2a-f6c145e3fcb7";
        public const string iCruise_675_ToolFlex = "14fd6ef5-d382-490b-97bb-65e3852ce9d7";
        public const string iCruise_675_SuperFlex = "e02fcfa7-e53e-49be-993d-edd51915ba1b";

        public const string iCruise_8_Flex = "5232c220-a9e0-48b7-a5a5-e7b0c713a5a7";
        public const string iCruise_8_NoFlex = "667289d7-bc0a-4627-9d40-a95f2a3f455a";

        public static DataTable dtICruise = ReadICruisePadForceI4Lookup();  // Read padforceI4 data
        
        public static string GetDBConnectionString() 
        {
            return @"Data Source=.\INSITESQL;Initial Catalog=Geometry;Integrated Security=True"; 
        }  
        public static DataTable ReadICruisePadForceI4Lookup()
        {
            DataTable dtICruise = new DataTable();
            try
            {
                string sqlConnection = GetDBConnectionString();
                using (SqlConnection sqlConn = new SqlConnection(sqlConnection))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM [Geometry].[dbo].[tblICruisePadForceI4Data]", sqlConn);
                    DataSet dsData = new DataSet();
                    adapter.Fill(dsData, "ICruise");
                    dtICruise = dsData.Tables["ICruise"];
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
            return dtICruise;
        }

        public static Tuple<double, double> GetPadForceI4(double padForce, double I4)
        {
            return new Tuple<double, double>(padForce, I4);
        }        
        public static double GetiCruisePadForce(string guid)
        {
            double force = 2300; //default to 6.75" iCruise

            double dbValue = 0.0;
            if (dtICruise != null && dtICruise.Rows.Count > 0)    // Query datatable
            {
                dbValue = Convert.ToDouble((from rw in dtICruise.AsEnumerable()
                           where rw.Field<string>("ComponentGUID").Equals(guid)
                           select rw.Field<double>("PadForce")).FirstOrDefault());
            }

            if (guid == iCruise_45 || guid == iCruise_45_FLEX || guid == iCruise_45_IBS || guid == iCruise_45_NoFlex_650_Hole || guid == iCruise_45_SuperFlex_650_Hole || guid == iCruise_475_NoFlex_675_Hole ||
            guid == iCruise_475_SuperFlex_675_Hole
            || guid == iCruise_475_NoFlex_6_Hole
            || guid == iCruise_475_NoFlex_625_Hole
            || guid == iCruise_475_SuperFlex_625_Hole
            )
            {
                force = 1400;
            }
            else if (IsICruise_675_Tool(guid))//(guid == iCruise_675_NoFlex || guid == iCruise_675_ToolFlex || guid == iCruise_675_SuperFlex)
            {
                force = 2300;
            }
            else if (guid == iCruise_8_Flex_1225_Hole || guid == iCruise_8_NoFlex_1225_Hole || guid == iCruise_8_Flex_12_Hole || guid == iCruise_8_NoFlex_12_Hole)
            {
                force = 3800;
            }
            else if (IsICruise_95_Tool(guid))
            {
                force = 5400;
            }
            //else if(iCruisePadForceI4Lookup.ContainsKey(guid))
            //{
            //    force = iCruisePadForceI4Lookup[guid].Item1;
            //}
            else if (dbValue > 0)    
            {
                force = dbValue;
            }

            return force;
        }

        private static bool IsICruise_95_Tool(string guid)
        {
            
            return guid == iCruise_95 || guid == iCruise_95_ILS || guid == iCruise_95_NoFlex_145_Hole || guid == iCruise_95_NoFlex_1475_Hole || guid == iCruise_95_NoFlex_ILS_145_Hole || guid == iCruise_95_NoFlex_ILS_1475_Hole
                || guid == iCruise_95_Slk_X_16_Hole || guid == iCruise_95_Slk_X_165_Hole || guid == iCruise_95_ILS_Stab_16_Hole || guid == iCruise_95_ILS_Stab_165_Hole;
        }

        public static double GetiCruiseI4(string guid)
        {
            double I4 = 42; //default to 6.75" iCruise

           // DataTable dtCruise = ReadICruisePadForceI4Lookup();   // Read padforceI4 data
            double dbValue = 0.0;
            if (dtICruise != null && dtICruise.Rows.Count > 0)    // Query datatable
            {
                dbValue = Convert.ToDouble((from rw in dtICruise.AsEnumerable()
                                           where rw.Field<string>("ComponentGUID").Equals(guid)
                                           select rw.Field<double>("I4")).FirstOrDefault());
            }

            if (guid == iCruise_45 || guid == iCruise_475_NoFlex_625_Hole || guid == iCruise_45_FLEX || guid == iCruise_475_SuperFlex_625_Hole || guid == iCruise_475_NoFlex_675_Hole ||
            guid == iCruise_475_SuperFlex_675_Hole)
            {
                I4 = 11.28;
            }
            if (guid == iCruise_45_IBS || guid == iCruise_475_NoFlex_6_Hole || guid == iCruise_45_NoFlex_650_Hole || guid == iCruise_45_SuperFlex_650_Hole)
            {
                I4 = 8.037;
            }
            else if (IsICruise_675_Tool(guid))
            {
                I4 = 42;
            }
            else if (guid == iCruise_8_Flex_1225_Hole || guid == iCruise_8_NoFlex_1225_Hole || guid == iCruise_8_Flex_12_Hole || guid == iCruise_8_NoFlex_12_Hole)
            {
                I4 = 178;
            }
            else if (guid == iCruise_95 || guid == iCruise_95_ILS || guid == iCruise_95_Slk_X_16_Hole || guid == iCruise_95_Slk_X_165_Hole || guid == iCruise_95_ILS_Stab_16_Hole || guid == iCruise_95_ILS_Stab_165_Hole)
            {
                I4 = 747.0;
            }
            else if (guid == iCruise_95_NoFlex_145_Hole || guid == iCruise_95_NoFlex_1475_Hole || guid == iCruise_95_NoFlex_ILS_145_Hole || guid == iCruise_95_NoFlex_ILS_1475_Hole)
            {
                I4 = 336.8;
            }
            //else if (iCruisePadForceI4Lookup.ContainsKey(guid))
            //{
            //    I4 = iCruisePadForceI4Lookup[guid].Item2;
            ////}
            else if (dbValue > 0)
            {
                I4 = dbValue;
            }

            return I4;
        }

        public static double CalculateRegulusPadId(string guid, double od)
        {
            var I4 = GetiCruiseI4(guid);
            return Math.Sqrt(Math.Sqrt(Math.Abs(od * od * od * od - I4 * 64 / Math.PI)));
        }

        static bool IsICruise_675_Tool(string guid)
        {
            return (guid == iCruise_675_NoFlex_8375_Hole || guid ==
            iCruise_675_ToolFlex_8375_Hole || guid ==
            iCruise_675_SuperFlex_8375_Hole || guid ==
            iCruise_675_NoFlex_850_Hole || guid ==
            iCruise_675_ToolFlex_850_Hole || guid ==
            iCruise_675_SuperFlex_850_Hole || guid ==
            iCruise_675_NoFlex_875_Hole || guid ==
            iCruise_675_ToolFlex_875_Hole || guid ==
            iCruise_675_SuperFlex_875_Hole);
        }
    }

    public class GeoPilotGUID
    {        
        public const string Geo5200 = "d2f00676-32af-4c46-9e61-64b22b580e9f";
        public const string Geo5200EDL = "98f5e6e8-60fe-4099-ae5b-28220044be42";
        public const string Geo5200Flex = "c865b435-0c3e-49d4-8d93-291280ad4d94";
        public const string Geo5200XL = "a2746797-f955-4087-976e-19bda2f459d6";
        public const string Geo5200DURO = "4a34ccab-f764-4355-8a0a-e2670e3c2cda";
        public const string Geo7600 = "d7d9c943-1de8-4625-98ea-4f00c3138eed";
        public const string Geo7600EBU = "25d5e27f-ce78-4b3d-979b-12f56378a9be";
        public const string Geo7600175C25KSI = "142aaa19-d856-4d7f-8b75-272e51621b9a";
        public const string Geo760022KSI = "eaf79afc-e613-4d04-8d2c-074fe6db8cfa";
        public const string Geo7600BOT = "f62a21a0-65c4-4713-a337-715fddf92bc1";
        public const string Geo7600BOTEBU = "e9c4a2c0-ecc3-4267-9932-6228d7c85e2b";
        public const string Geo7600BOT175C25KSI = "de3c6ae1-bc07-4ff5-aa2f-d3117ff62753";
        public const string Geo7600BOT22KSI = "ff14c3c0-d032-43cd-9fd5-eedb22e3c303";
        public const string Geo7600EDL = "8e76ba76-a005-48ed-aad9-0f91fa747d7f";
        public const string Geo7600DURO = "5ac8ff2f-a4ef-4ac3-90cb-5dfd2302f214";
        public const string Geo7600EDL140C18KSI = "d5b08b13-a94a-488f-8493-0bf93e794086";
        public const string Geo7600EDL140C22KSI = "22bbf780-c9e9-4a15-8be4-182ed2e9923d";
        public const string Geo7600EDL175C25KSI = "aaab2e58-700a-4e5a-b23f-6db59fff3614";
        public const string Geo7600EDLBOT = "02e10ab0-a4f9-480a-a99f-aee34785671a";
        public const string Geo7600EDLBOT140C18KSI = "86b65f87-90ee-4142-b006-e7920bff3023";
        public const string Geo7600EDLBOT140C22KSI = "e2fcd39a-cb89-4fe6-a08e-8f213b169a94";
        public const string Geo7600EDLBOT175C25KSI = "9cc367b1-b533-42fa-a581-fbb91fbe76f0";
        public const string Geo7600Flex = "e50253d7-1c51-4c0b-80a9-7395b178a6b2";
        public const string Geo7600XL175C30KSI = "6df0da5a-a973-437e-acaa-7443e60681d0";
        public const string Geo7600XL25KSI = "d974bbb3-3ae6-4413-b7fc-43a3d9f70837";
        public const string Geo7600XLBOT175C30KSI = "6e235871-b07b-46ca-afce-198bf18f2071";
        public const string Geo7600XLBOT25KSI = "0652a557-6aac-461e-b604-492f2fe9b7b3";
        public const string Geo9600 = "538e1cad-82c7-424a-ade6-dde124fb7ce2";
        public const string Geo9600_11K = "0c285a01-72d6-4ef3-9522-baf76265f05c";
        public const string Geo9600_11KDURO = "3e83fdcf-4eea-430a-96e9-337d98364fde";
        public const string Geo9600175C25KSI = "8fca6dac-7896-4bec-becb-f39e1f6fc77f";
        public const string Geo960030KSI = "c8b4651b-9aa7-465c-bc58-439ca6a7bb13";
        public const string Geo9600EDL = "26f51011-221b-4261-aef3-a9b09981351b";
        public const string Geo9600DURO = "665f97de-74c6-4bdd-8b6c-580df7a55ed1";
        public const string Geo9600EDL30KSI = "fc5da1fc-6569-4d7a-abc0-13bb18a28380";
        public const string Geo9600Flex = "ab4f762e-11d6-4659-8fe2-9262214cdf77";
        public const string Geo9600XL175C30KSI = "a3bc853a-22fa-4b89-bd7c-47b69d89023c";
        public const string Geo9600XL25KSI = "9819d2e5-f56c-4b17-ae04-4fb5f481c5cc";
        public const string Geo7600HYBRIDSTD4 = "2bf6dba8-18c0-4d8c-ab94-1c99b0408837";
        public const string Geo7600HYBRIDSTD6 = "7f36a2fa-80b2-4fb2-a2d9-e5a44c2494f9";
        public const string Geo7600HYBRIDSTD8 = "2619836f-a215-44c4-a809-ca72862cc72d";
        public const string Geo7600HYBRIDSTD10 = "f02e99bb-d41f-4d67-a3c8-bdf60c587af2";
        public const string Geo7600HYBRIDBOT4 = "ebe19c45-d541-4274-8565-f7dbd5eba76b";
        public const string Geo7600HYBRIDBOT6 = "6828cb47-a47b-48fa-8b13-06a2114da4ca";
        public const string Geo7600HYBRIDBOT8 = "d8b031a2-4fe7-4e52-bb67-f33d988ef17f";
        public const string Geo7600HYBRIDBOT10 = "f2d757d8-491d-42d7-a0a8-2787e8944202";

        private static string[] GeoPilots_7600 = 
        {
            GeoPilotGUID.Geo7600,
            GeoPilotGUID.Geo7600EBU,
            GeoPilotGUID.Geo7600175C25KSI,
            GeoPilotGUID.Geo760022KSI,
            GeoPilotGUID.Geo7600BOT,
            GeoPilotGUID.Geo7600BOTEBU,
            GeoPilotGUID.Geo7600BOT175C25KSI,
            GeoPilotGUID.Geo7600BOT22KSI,

            GeoPilotGUID.Geo7600XL175C30KSI,
            GeoPilotGUID.Geo7600XL25KSI,
            GeoPilotGUID.Geo7600XLBOT175C30KSI,
            GeoPilotGUID.Geo7600XLBOT25KSI,
        };

        private static string[] EDLGeoPilots_7600 = 
        {
            GeoPilotGUID.Geo7600DURO,
            GeoPilotGUID.Geo7600EDL,
            GeoPilotGUID.Geo7600EDL140C18KSI,
            GeoPilotGUID.Geo7600EDL140C22KSI,
            GeoPilotGUID.Geo7600EDL175C25KSI,
            GeoPilotGUID.Geo7600EDLBOT,
            GeoPilotGUID.Geo7600EDLBOT140C18KSI,
            GeoPilotGUID.Geo7600EDLBOT140C22KSI,
            GeoPilotGUID.Geo7600EDLBOT175C25KSI,
        };

        private static string[] GeoPilots_9600 = 
        {
            GeoPilotGUID.Geo9600,
            GeoPilotGUID.Geo9600175C25KSI,
            GeoPilotGUID.Geo960030KSI,
            GeoPilotGUID.Geo9600XL175C30KSI,
            GeoPilotGUID.Geo9600XL25KSI,
        };


        private static string[] EDLGeoPilots_9600 = 
        {
            GeoPilotGUID.Geo9600EDL,
            GeoPilotGUID.Geo9600DURO,
            GeoPilotGUID.Geo9600EDL30KSI,
            GeoPilotGUID.Geo9600_11K,
            GeoPilotGUID.Geo9600_11KDURO,

        };

        private static string[] HybridGeoPilots = 
        {
            GeoPilotGUID.Geo7600HYBRIDSTD4,
            GeoPilotGUID.Geo7600HYBRIDSTD6,
            GeoPilotGUID.Geo7600HYBRIDSTD8,
            GeoPilotGUID.Geo7600HYBRIDSTD10,

            GeoPilotGUID.Geo7600HYBRIDBOT4,
            GeoPilotGUID.Geo7600HYBRIDBOT6,
            GeoPilotGUID.Geo7600HYBRIDBOT8,
            GeoPilotGUID.Geo7600HYBRIDBOT10,
        };

        public static bool IsEDL(string guid)
        {
            return EDLGeoPilots_7600.Contains(guid)
                || EDLGeoPilots_9600.Contains(guid) 
                || HybridGeoPilots.Contains(guid)
                || guid == Geo5200EDL || guid == Geo5200DURO;
        }

        public static bool IsHybrid(string guid)
        {
            return HybridGeoPilots.Contains(guid);
        }

        public static bool GetHardcodeGeoPilotBend(string guid, out double pos, out double angle)
        {
            bool found = true;
            pos = angle = 0;

            if (GeoPilots_7600.Contains(guid)) //compName.CompareTo("Geo-Pilot 7600") == 0)
            {
                #region GP7600
                pos = 2.314;
                angle = 0.4;
                #endregion
            }
            else if (EDLGeoPilots_7600.Contains(guid))
            {
                #region GP7600 EDL

                pos = 2.314;
                angle = 0.45;

                #endregion
            }
            //else if (guid == GeoPilotGUID.Geo7600Flex)//if (compName.CompareTo("Geo-Pilot 7600 Flex Collar") == 0)
            //{
            //    #region GP7600 Flex collar

            //    #endregion
            //}
            else if (GeoPilotGUID.IsHybrid(guid))            //Add GP7600 Hybrid
            {
                #region 7600 Hybrid

                pos = 2.314;
                angle = 0.557;

                #endregion
            }
            else if (guid == GeoPilotGUID.Geo5200 ||
                guid == GeoPilotGUID.Geo5200XL ||
                guid == GeoPilotGUID.Geo5200EDL ||
                guid == GeoPilotGUID.Geo5200DURO)//if (compName.CompareTo("Geo-Pilot 5200") == 0)
            {
                #region GP5200

                pos = 1.856;
                angle = 0.66;

                #endregion
            }
            else if (guid == GeoPilotGUID.Geo9600_11K || guid == GeoPilotGUID.Geo9600_11KDURO)
            {
                pos = 2.334;
                angle = 0.28;
            }
            else if (GeoPilots_9600.Contains(guid) || EDLGeoPilots_9600.Contains(guid))
            {
                #region GP9600

                pos = 2.334;
                angle = 0.57;

                #endregion
            }
            else
            {
                found = false;
            }

            return found;
        }
    }
    
    public class EZPilotGUID
    {
        public const string EZ1225MK3 = "89f03b54-8f8b-471d-81cd-79f42cd538cb";
        public const string EZ850MK3 = "144e59a4-045b-4bb5-bea6-4c5ef541a5db";
        public const string EZ850MK4 = "82e0c941-ab5e-4b68-a3b1-9dc58f2c1a9c";

    }


    public class VPilotGUID
    {
        public const string V9600 = "cd09b0db-68f3-4d25-96d7-d2d9a1c26134";
        public const string MOTOR_8IN = "4b5a5036-418b-470d-a7fe-57045384f857";
        public const string MOTOR_9625IN = "02125c71-ca72-4041-8393-11729dc38284";

    }

    public class VertiSteer_SPEC
    {
        public const string VST718_GUID = "889d137b-018c-4a84-b361-d754fb455d2b";
        public const string VST958_GUID = "725e67b6-957b-464d-a4c5-c9defc8b6d2d";
        public const string VST14_GUID = "12a51672-f869-4d62-b129-8888bc39b524";

        public const double VST718_MaxExtension = .57;
        public const double VST958_MaxExtension = .71;
        public const double VST14_MaxExtension = .71;

        public const double VST718_MaxPadForce = 3200;
        public const double VST958_MaxPadForce = 6600;
        public const double VST14_MaxPadForce = 10000;
        public const double VST14_20IN_MaxPadForce = 14300;

    }

	public class BitGUID
	{
		public const string PDC = "fe929057-cb9f-4039-8601-c1096b392841";
	}


   }
