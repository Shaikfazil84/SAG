# License Check Implementation for Template Manager

## Overview
License checking functionality has been successfully added to the Template Manager application following the MaxSurvey client license pattern.

## Files Created

### 1. ILicenseChecker.cs
**Location:** `Sperry.TempMgr.App\License\ILicenseChecker.cs`
- Interface for license checking functionality
- Defines the `Check` method that validates a license feature

### 2. LicenseChecker.cs
**Location:** `Sperry.TempMgr.App\License\LicenseChecker.cs`
- Implements `ILicenseChecker` interface
- Uses `Halliburton.INSITE.License.FlexLM` for license validation
- Formats license features as: `MAXSURVEY_6_0_0_{ROLETYPE}_FINAL`
- Bypasses license check in DEBUG mode for development

### 3. LicenseHelper.cs
**Location:** `Sperry.TempMgr.App\License\LicenseHelper.cs`
- Central license management class
- Defines supported role types: Full, Standard, Basic (ReadOnly)
- Checks licenses in priority order: Full ? Standard ? Basic
- Returns the highest role type available

## Files Modified

### App.xaml.cs
**Location:** `Sperry.TempMgr.App\App.xaml.cs`

#### Changes Made:
1. Added `using Sperry.TempMgr.App.License;` namespace
2. Added license check in `OnStartup` method before application initialization
3. Created `CheckLicense()` method that:
   - Creates license checker instances
   - Validates the license
   - Shows error message if license is invalid
   - Returns true/false based on license status
   - Logs successful license validation

## License Features

The application checks for the following license features in order:
1. **Full User** - `MAXSURVEY_6_0_0_FULL_FINAL`
2. **Standard User** - `MAXSURVEY_6_0_0_STANDARD_FINAL`
3. **Basic/ReadOnly User** - `MAXSURVEY_6_0_0_BASIC_FINAL`

## Application Flow

1. **Startup**: When the application starts, it checks if another instance is already running
2. **License Check**: Before proceeding with initialization:
   - License checker validates available licenses
   - If no valid license found, displays error message and shuts down
   - If valid license found, continues with normal startup
3. **Debug Mode**: License check is bypassed in DEBUG builds for development purposes
4. **Normal Initialization**: After successful license validation, the application proceeds with:
   - Token generator startup
   - Column options loading
   - MEF composition
   - UI initialization

## Error Handling

- Clear error messages displayed to users when license validation fails
- Exception handling around license check to prevent crashes
- Graceful shutdown if license is invalid

## Dependencies

The license check requires:
- `Halliburton.INSITE.License` assembly
- `MaxSurvey.Client.Common.Enum` for RoleTypes
- The FlexLM license server must be accessible

## Testing

### Debug Mode
- License check is automatically bypassed
- Application runs without requiring valid license

### Release Mode
- Full license validation is performed
- Application requires one of the three valid license features
- Error message shown if no valid license is found

## Compatibility

- .NET Framework 4.8.1
- C# 7.3
- WPF Application
- Compatible with existing MaxSurvey license infrastructure

## Notes

- License format matches the existing MaxSurvey 6.0 client license structure
- The implementation follows the same pattern used in `MaxSurvey.Client.Permission.License`
- License validation happens very early in the startup process to prevent resource initialization if license is invalid
