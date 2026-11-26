Module modTypeDef

    'Change by Zhiqin Wu to use consistent way of using Tralaine.dll, TODO: if no issue, this structure can be removed
    Structure typeCoordSysVB
        '----- The name used to identify the coordinate system.
        <VBFixedString(24), System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.ByValArray, SizeConst:=24)> Public key_nm() As Char

        '----- The key name of the datum upon which the coordinate system is based.
        <VBFixedString(24), System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.ByValArray, SizeConst:=24)> Public dat_knm() As Char

        '----- The key name of the ellipsoid upon which the coordinate system is based.
        <VBFixedString(24), System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.ByValArray, SizeConst:=24)> Public elp_knm() As Char

        '----- The key name of the projection upon which the coordinate system is based, eight characters max.
        <VBFixedString(24), System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.ByValArray, SizeConst:=24)> Public prj_knm() As Char

        '----- The classification into which this coordinate system falls. I.e. State Plane 27, State Plane 83, UTM 27, etc.
        <VBFixedString(24), System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.ByValArray, SizeConst:=24)> Public group() As Char

        '----- Field by which coordinate systems can be classified by location, for example, world, North America, Central America, Europe, etc.  To be used by selector programs.
        <VBFixedString(24), System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.ByValArray, SizeConst:=24)> Public locatn() As Char

        '----- Up to 24 two character codes which define the countries (or US states) in which this coordinate system is designed to beused. We use the US postal code 
        '      abbreviations for states in lower case, and POSC country abbreviations in upper case. This also, is intended for use by a coordinate system selector program.
        <VBFixedString(48), System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.ByValArray, SizeConst:=48)> Public cntry_st() As Char

        '----- The name of the units of the coordinate system, i.e. the units of the resulting coordinate system.
        <VBFixedString(16), System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.ByValArray, SizeConst:=16)> Public unit() As Char

        '----- Fill out to a boundary of 8.
        <VBFixedString(8), System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.ByValArray, SizeConst:=8)> Public fill() As Char

        Dim prj_prm1 As Double
        Dim prj_prm2 As Double
        Dim prj_prm3 As Double
        Dim prj_prm4 As Double
        Dim prj_prm5 As Double
        Dim prj_prm6 As Double
        Dim prj_prm7 As Double
        Dim prj_prm8 As Double
        Dim prj_prm9 As Double
        Dim prj_prm10 As Double
        Dim prj_prm11 As Double
        Dim prj_prm12 As Double
        Dim prj_prm13 As Double
        Dim prj_prm14 As Double
        Dim prj_prm15 As Double
        Dim prj_prm16 As Double
        Dim prj_prm17 As Double
        Dim prj_prm18 As Double
        Dim prj_prm19 As Double
        Dim prj_prm20 As Double
        Dim prj_prm21 As Double
        Dim prj_prm22 As Double
        Dim prj_prm23 As Double
        Dim prj_prm24 As Double

        ' Twenty four projection parameters.
        ' The actual contents depend upon the
        ' projection.  For example, for
        ' Transverse Mercator only prj_prm1
        ' is used and it contains the Central
        ' Meridian.  Values in degrees as
        ' opposed to radians.
        Dim org_lng As Double
        Dim org_lat As Double ' The origin of the projection.  Values
        ' are in degrees.  For several
        ' projections, parm1 carries the origin
        ' longitude (i.e. central meridian).
        Dim x_off As Double ' The false easting to be applied to keep X
        ' coordinates positive.  Values are in the
        ' units of the resulting coordinates.
        Dim y_off As Double ' The false northing to be applied to keep
        ' the Y coordinates positive.  Values are in
        ' the units of the resulting coordinates.
        Dim scl_red As Double ' The scale reduction which is used
        ' on some projections to distribute
        ' the distortion uniformily across
        ' the map, else 1.0.
        Dim unit_scl As Double ' The scale factor required to get
        ' from coordinate system units to meters
        ' by multiplication.  This factor is used
        ' to convert scalars (i.e. text height,
        ' elevations, etc.) in the system unit to
        ' meters by multiplication.  It is also used
        ' to convert scalars from meters to the
        ' system unit by division.
        Dim map_scl As Double ' The scale factor to get to the desired
        ' map scale by division (e.g. 24000 for a
        ' USGS topo quad map).  This feature of
        ' CS_MAP is only used when one is trying
        ' to produce inches, millimeters, etc. on
        ' an existing map.  In this case, one sets
        ' the unit to inches, millimeters, whatever,
        ' and sets this value appropriately.  Usually,
        ' this value is set to 1.0.
        Dim scale As Double ' A single scale factor which includes
        ' all the unit scale and the map scale
        ' factors defined above.  This factor
        ' must convert meters to coordinate system
        ' units by multiplication.  Therefore, it
        ' is essentially:
        '
        '       1.0 / (unit_scl * map_scl).
        '
        ' This value is used to convert the ellipsoid
        ' equatorial radius to system units before
        ' all other calculations are made.  This
        ' variable exists primarily for historical
        ' reasons.
        Dim zero_X As Double
        Dim zero_Y As Double ' Absolute values of X & Y which are
        ' smaller than this are to be converted
        ' to a hard zero.  Set by the compiler
        ' to the system unit equivalent of .01
        ' millimeters by the setup function.
        ' This feature is included to prevent
        ' output such as 2.345E-05 which is
        ' usually undesirable.
        ' The following values are set to zero
        ' by the compiler and are an attempt to
        ' prepare for future changes.
        Dim hgt_xx As Double ' X location of the elevation average
        ' point.  May be the longitude, don't
        ' know this yet.
        Dim hgt_yy As Double ' Y location of the elevation average
        ' point.
        Dim hgt_zz As Double ' Average elevation of the coordinate
        ' system; typically the actual
        ' elevation at the elevation average
        ' point.
        Dim geoid_sep As Double ' If defined by the user, the height of
        ' the geoid above the ellipsoid at the
        ' elevation point.
        ' Lat/Longs outside the rectangle
        ' established by the following
        ' cause a warning message when
        ' converted???  If the min is
        ' greater than the max, the
        ' setup function generates these
        ' automatcially.
        Dim ll_min_lng As Double
        Dim ll_min_lat As Double
        Dim ll_max_lng As Double
        Dim ll_max_lat As Double
        ' XY's outside the rectangle
        ' established by the following
        ' cause a warning message when
        ' converted???  If the min is
        ' greater than the max, the
        ' setup function generates these
        ' automatcially.
        Dim xy_min_X As Double
        Dim xy_min_Y As Double
        Dim xy_max_X As Double
        Dim xy_max_Y As Double
        '* UPGRADE_WARNING: Fixed-length string size must fit in the buffer. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="3C1E4426-0B80-443E-B943-0627CD55D48B"'
        <VBFixedString(64), System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.ByValArray, SizeConst:=64)> Public desc_nm() As Char ' The complete name of the coordinate
        ' system.
        '* UPGRADE_WARNING: Fixed-length string size must fit in the buffer. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="3C1E4426-0B80-443E-B943-0627CD55D48B"'
        <VBFixedString(64), System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.ByValArray, SizeConst:=64)> Public info_src() As Char ' Description of where the data for this
        ' coordinate system came from.
        Dim quad As Short ' Quadrant of the cartesian coordinates.
        ' Used to handle coordinate systems in
        ' which X increases to the left, etc.
        Dim order As Short ' Order of the complex series, if any
        ' used for this coordinate system.
        Dim zones As Short ' Number of zones in an interrupted
        ' coordinate system definition, such
        ' as sinusoidal and Goode homolosine.
        Dim protect As Short ' Set to TRUE is this definition is to
        ' be protected from being changed by
        ' users.
        Dim auto_geoid As Short ' Set to TRUE if CS_MAP is to dynamically
        ' compute the geoid separation.
        Dim elev_tech As Short ' An enumeration which selects the technique(s)
        ' to be used to compute horizontal adjustments
        ' due to elevation and vertical datum shifts.
        Dim fill01 As Short ' Fill out to a multple of 16 to avoid
        ' affects of byte aligment options in
        ' many compilers.
        Dim fill02 As Short ' Ditto.
    End Structure

End Module
