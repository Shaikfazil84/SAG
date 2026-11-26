using System;
using System.Runtime.InteropServices;
using System.Collections;

namespace Sperry.MxS.CoordSys.ThirdPartyWrapper
{
    public class Wrapper
    {
        [DllImport("3rdParty\\Tralaine.dll")]
        public static extern Int32 CS_getcs([MarshalAs(UnmanagedType.VBByRefStr)] ref string cs_name, ref typeCoordSys cs_def);

        [DllImport("3rdParty\\Tralaine.dll")]
        public static extern Int32 CS_getel([MarshalAs(UnmanagedType.VBByRefStr)] ref string cs_name, ref typeSpheroid cs_def); // Used Once

        [DllImport("3rdParty\\Tralaine.dll")]
        public static extern Int32 CS_getdt([MarshalAs(UnmanagedType.VBByRefStr)] ref string cs_name, ref typeDatum cs_def); //Used Once

        [DllImport("3rdParty\\Tralaine.dll")]
        public static extern void CS_errmsg([MarshalAs(UnmanagedType.VBByRefStr)] ref string my_bufr, Int32 bufr_size); // Used Once

        //[DllImport("3rdParty\\Tralaine.dll")]
        //public static extern void CS_csfnm([MarshalAs(UnmanagedType.VBByRefStr)] ref string my_bufr);

        //[DllImport("3rdParty\\Tralaine.dll")]
        //public static extern void CS_dtfnm([MarshalAs(UnmanagedType.VBByRefStr)] ref string my_bufr);

        //[DllImport("3rdParty\\Tralaine.dll")]
        //public static extern void CS_elfnm([MarshalAs(UnmanagedType.VBByRefStr)] ref string my_bufr);

        [DllImport("3rdParty\\Tralaine.dll")]
        public static extern Int32 CS_altdr([MarshalAs(UnmanagedType.VBByRefStr)] ref string new_dir);

        [DllImport("3rdParty\\Tralaine.dll")]
        public static extern double CS_cnvrg([MarshalAs(UnmanagedType.VBByRefStr)] ref string crd_sys, ref double xycoord); //Used Once

        [DllImport("3rdParty\\Tralaine.dll")]
        public static extern double CS_scale([MarshalAs(UnmanagedType.VBByRefStr)] ref string crd_sys, ref double xycoord); // Used Once

        [DllImport("3rdParty\\Tralaine.dll")]
        public static extern Int32 CS_cnvrt([MarshalAs(UnmanagedType.VBByRefStr)] ref string src_cs, [MarshalAs(UnmanagedType.VBByRefStr)] ref string dest_cs, ref double xycoord); // Used Often

        [DllImport("3rdParty\\BGGM.dll")]
        public static extern int bggm_vbx(string BGGMDir, int BGGMDatYear, double lat, double lon, double depth, int day, int month, int year, ref double mf_d, ref double mf_s, ref double mf_h, ref double mf_x, ref double mf_y, ref double mf_z, ref double mf_f, ref double sv_d, ref double sv_s, ref double sv_h, ref double sv_x, ref double sv_y, ref double sv_z, ref double sv_f, ref double d_err, ref double s_err, ref double f_err, ref int status, string errFile, int doAppend);

    }
    #region type defination for Tralaine


    public struct typeCoordSys
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 24)]
        public char[] key_nm;       /* The name used to identify the
                   coordinate system. */
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 24)]
        public char[] dat_knm;      /* The key name of the datum upon which
                   the coordinate system is based. */
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 24)]
        public char[] elp_knm;      /* The key name of the ellipsoid upon
                   which the coordinate system is based. */
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 24)]
        public char[] prj_knm;      /* The key name of the projection upon
                   which the coordinate system is based,
                   eight characters max. */
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 24)]
        public char[] group;	/* The classification into which this
                   coordinate system falls.  I.e.
                   State Plane 27, State Plane 83,
                   UTM 27, etc. */
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 24)]
        public char[] locatn;	/* Field by which coordinate systems can
                   be classified by location, for example,
                   world, North America, Central America,
                   Europe, etc.  To be used by selector
                   programs. */
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 48)]
        public char[] cntry_st;	/* Up to 24 two character codes which define
                   the countries (or US states) in which
                   this coordinate system is designed to be
                   used.  We use the US postal code
                   abbreviations for states in lower case,
                   and POSC country abbreviations in upper
                   case. This also, is intended for use by
                   a coordinate system selector program. */
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
        public char[] unit;         /* The name of the units of the coordinate
                   system, i.e. the units of the resulting
                   coordinate system. */
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
        public char[] fill;          /* Fill out to a boundary of 8. */
        public double prj_prm1;
        public double prj_prm2;
        public double prj_prm3;
        public double prj_prm4;
        public double prj_prm5;
        public double prj_prm6;
        public double prj_prm7;
        public double prj_prm8;
        public double prj_prm9;
        public double prj_prm10;
        public double prj_prm11;
        public double prj_prm12;
        public double prj_prm13;
        public double prj_prm14;
        public double prj_prm15;
        public double prj_prm16;
        public double prj_prm17;
        public double prj_prm18;
        public double prj_prm19;
        public double prj_prm20;
        public double prj_prm21;
        public double prj_prm22;
        public double prj_prm23;
        public double prj_prm24;
        /* Twenty four projection parameters.
           The actual contents depend upon the
           projection.  For example, for
           Transverse Mercator only prj_prm1
           is used and it contains the Central
           Meridian.  Values in degrees as
           opposed to radians. */
        public double org_lng;
        public double org_lat;         /* The origin of the projection.  Values
                   are in degrees.  For several
                   projections, parm1 carries the origin
                   longitude (i.e. central meridian). */
        public double x_off;           /* The false easting to be applied to keep X
                   coordinates positive.  Values are in the
                   units of the resulting coordinates. */
        public double y_off;           /* The false northing to be applied to keep
                   the Y coordinates positive.  Values are in
                   the units of the resulting coordinates. */
        public double scl_red;         /* The scale reduction which is used
                   on some projections to distribute
                   the distortion uniformily across
                   the map, else 1.0. */
        public double unit_scl;        /* The scale factor required to get
                   from coordinate system units to meters
                   by multiplication.  This factor is used
                   to convert scalars (i.e. text height,
                   elevations, etc.) in the system unit to
                   meters by multiplication.  It is also used
                   to convert scalars from meters to the
                   system unit by division. */
        public double map_scl;         /* The scale factor to get to the desired
                   map scale by division (e.g. 24000 for a
                   USGS topo quad map).  This feature of
                   CS_MAP is only used when one is trying
                   to produce inches, millimeters, etc. on
                   an existing map.  In this case, one sets
                   the unit to inches, millimeters, whatever,
                   and sets this value appropriately.  Usually,
                   this value is set to 1.0. */
        public double scale;           /* A single scale factor which includes
                   all the unit scale and the map scale
                   factors defined above.  This factor
                   must convert meters to coordinate system
                   units by multiplication.  Therefore, it
                   is essentially:

                    1.0 / (unit_scl * map_scl).

                   This value is used to convert the ellipsoid
                   equatorial radius to system units before
                   all other calculations are made.  This
                   variable exists primarily for historical
                   reasons. */
        public double zero_X;
        public double zero_Y; /* Absolute values of X & Y which are
                   smaller than this are to be converted
                   to a hard zero.  Set by the compiler
                   to the system unit equivalent of .01
                   millimeters by the setup function.
                   This feature is included to prevent
                   output such as 2.345E-05 which is
                   usually undesirable. */

        /* The following values are set to zero
           by the compiler and are an attempt to
           prepare for future changes. */

        public double hgt_xx;  //hgt_lng;		/* Longitude of the elevation point. */
        public double hgt_yy;	//hgt_lat;		/* Latitude of the elevation point. */
        public double hgt_zz;		/* Elevation of the coordinate system;
                   typically the actual elevation at
                   elevation average point.  This is
                   an orthometric height, i.e. height
                   above the geoid. */
        public double geoid_sep;	/* If defined by the user, the height of
                   the geoid above the ellipsoid, also
                   known as the geoid separation, at the
                   elevation point. */

        /* Lat/Longs outside the rectangle
           established by the following
           cause a warning message when
           converted???  If the min is
           greater than the max, the
           setup function generates these
           automatcially. */

        public double ll_min_lng;
        public double ll_min_lat;
        public double ll_max_lng;
        public double ll_max_lat;

        public double xy_min_X;
        public double xy_min_Y;
        public double xy_max_X;
        public double xy_max_Y;

        /* Back to reality for release 6.0 */

        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
        public char[] desc_nm;      /* The complete name of the coordinate
                   system. */
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
        public char[] info_src;	/* Description of where the data for this
                   coordinate system came from. */
        public short quad;		/* Quadrant of the cartesian coordinates.
                   Used to handle coordinate systems in
                   which X increases to the left, etc. */
        public short order;		/* Order of the complex series, if any
                   used for this coordinate system.
                   Order is currently computed automatically,
                   so this field is currently ignored. */
        public short zones;		/* Number of zones in an interrupted
                   coordinate system definition, such
                   as sinusoidal and Goode homolosine.
                   Currently, the number of zones is
                   automatically calculated and this
                   field is ignored. This, of course,
                   could change. */
        public short protect;          /* Set to TRUE is this definition is to
                   be protected from being changed by
                   users. */
        public short auto_geoid;	/* Normally zero == FALSE. When set to
                   true (specifically == 1), the geoid
                   separation is automatically calculated
                   by the setup function.  When false, the
                   user must provide the geoid separation
                   in the definition if 3D features are to
                   be activated. */
        public short elev_tech;	/* The elevation technique to be used. We
                   will probably need to support several
                   techniques so we can produce the exact
                   same numbers as others, or use our own
                   technique which, of course, is the best. */
        public short fill01;		/* Fill out to a multple of 16 to avoid
                   affects of byte aligment options in
                   many compilers. */
        public short fill02;		/* Ditto. */

    }

    public struct typeSpheroid
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 24)]
        public char[] key_nm;       /* Key name, used to identify a specific
				   entry in the table. */
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
        public char[] group;         /* Used to group ellipsoids for selection
				   purposes. */
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
        public char[] fill;     /* Filler, also used for encryption. */
        public double e_rad;           /* Equatorial radius IN METERS. */
        public double p_rad;           /* Polar radius IN METERS. */
        public double flat;            /* Flattening ratio, e.g. 1.0/297.0 */
        public double eccent;           /* Ecentricity. */
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
        public char[] dscr_nm;         /* Full descriptive name of the
				       datum. */
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
        public char[] info_src; /* Description of where the data for this
				       coordinate system came from. */
        public short protect;          /* TRUE indicates that this is a
				       distribution definition.  Typically
				       used to require a confirmation before
				       modification. */
        public short fill01;        /* Fill out to a multple of 16 to avoid
				       affects of byte aligment options in
				       many compilers. */
        public short fill02;        /* Ditto. */
        public short fill03;        /* Ditto. */
        public short fill04;        /* Ditto. */
        public short fill05;        /* Ditto. */
        public short fill06;        /* Ditto. */
        public short fill07;		/* Ditto. */
    }

    public struct typeDatum
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 24)]
        public char[] key_nm;	/* Key name, used to locate a specific
				   entry in the dictionary. */
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 24)]
        public char[] ell_knm;	/* Ellipsoid key name. Used to access the
				   Ellipsoid Dictionary to obtain the
				   ellipsoid upon which the datum is
				   based. */
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 24)]
        public char[] group;	/* The classification into which this
				   coordinate system falls.  I.e.
				   State Plane 27, State Plane 83,
				   UTM 27, etc. */
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 24)]
        public char[] locatn;	/* Field by which coordinate systems can
				   be classified by location, for example,
				   world, North America, Central America,
				   Europe, etc.  To be used by selector
				   programs. */
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 48)]
        public char[] cntry_st;	/* Up to 24 two character codes which define
				   the countries (or US states) in which
				   this coordinate system is designed to be
				   used.  We use the US postal code
				   abbreviations for states in lower case,
				   and POSC country abbreviations in upper
				   case. This also, is intended for use by
				   a coordinate system selector program. */
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 24)]
        public char[] fill;     /* Fill the sturcture out to a boundary
				   of 8 bytes, for portability
				   considerations.  Note, we need some
				   fill, even if 8 bytes, to provide a
				   place for encryption to work. */

        /* The following values are usually
           extracted from DMA Technical Report
           8350.2-B */

        public double delta_X;      /* X component of the vector from the
				   WGS-84 geocenter to the geocenter of
				   this datum. */
        public double delta_Y;      /* Y component of the vector from the
				   WGS-84 geocenter to the geocenter of
				   this datum. */
        public double delta_Z;      /* Z component of the vector from this
				   WGS-84 geocenter to the geocenter of
				   this datum. */

        /* If a Bursa/Wolfe definition has been
           made, one of the following values will
           be non-zero.  If a pure Molodensky
           definition is provided, the values
           of the rot_X, rot_Y, rot_Z, and
           bwscale are all set to hard zero.
           This is the switch which is used to
           determine is a Bursa/Wolf conversion
           has been defined as opposed to a
           standard Molodensky. */

        public double rot_X;        /* Angle from WGS-84 X axis to local
				   geodetic system X axis in arc
				   seconds, east is positive. */
        public double rot_Y;        /* Angle from WGS-84 Y axis to local
				   geodetic system Y axis in arc
				   seconds, north is positive. */
        public double rot_Z;        /* Angle from WGS-84 Z axis to local
				   geodetic system Z axis in arc
				   seconds, use right hand rule. */
        public double bwscale;      /* Scale factor in parts per million.
				   Don't include the base 1.0; we
				   add that at setup time. */
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
        public char[] dscr_nm;		/* Full descriptive name of the
				   datum. */
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
        public char[] info_src; /* Description of where the data for this
				   coordinate system came from. */
        public short protect;       /* TRUE indicates that this is a 
				   distribution definition.  Typically
				   requires confirmation for change. */
        public short to84_via;      /* Conversion technique, one of:
					cs_DTCTYP_MOLO
					cs_DTCTYP_BURSA
					cs_DTCTYP_MREG
					cs_DTCTYP_NAD27
					cs_DTCTYP_NAD83
					cs_DTCTYP_WGS84
					cs_DTCTYP_WGS72
					cs_DTCTYP_HPGN
					cs_DTCTYP_LCLGRF   */
        public short fill01;		/* Fill out to a multple of 16 to avoid
				   affects of byte aligment options in
				   many compilers. */
        public short fill02;		/* Ditto. */
        public short fill03;		/* Ditto. */
        public short fill04;		/* Ditto. */
        public short fill05;		/* Ditto. */
        public short fill06;		/* Ditto. */
    }
    #endregion

    public static class WrapperExtensionMethods
    {
        public static string ToModernString(this char[] oldVBFixed)
        {
            if (oldVBFixed == null)
                return null;
            //// Sometimes this will produce different result from that of MS3.0
            //return new string(oldVBFixed.Where(c => char.IsLetterOrDigit(c) || char.IsPunctuation(c) || char.IsSeparator(c)).ToArray());
            var separator = new char[] { '\0' };
            var sa = new string(oldVBFixed).Split(separator, StringSplitOptions.RemoveEmptyEntries);
            return sa != null && sa.Length > 0 ? sa[0].Trim() : null;

        }
    }
}

