namespace PegasusFDR;
// Simulator-only recording conditions; not a real-world flight procedure.
internal static class FlightRules
{
    internal const double MaxParkedSpeedKt = 0.5;
    internal const double MaxStoppedN2 = 5.0;
    // PMDG and FSLabs standard Exit 1 channels are not verified. Use explicit simulator-only pilot attestation.
    internal static bool UsesManualFrontDoor(AircraftIdentity? aircraft) =>
        aircraft?.Approved == true && (aircraft.ApprovedModel is "PMDG 737-800" or "FSLabs A321neo");
    internal static string? StartDoorBlock(bool? exitOneOpen, bool frontDoorMappingConfirmed, bool manualConfirmation = false)
    {
        if(manualConfirmation) return frontDoorMappingConfirmed ? null : "Confirm the front passenger door is open in the simulator (manual).";
        if(exitOneOpen is null) return "Door IPC data unavailable.";
        if(exitOneOpen != true) return "Open the front passenger door (IPC Exit 1).";
        if(!frontDoorMappingConfirmed) return "Confirm Exit 1 represents the front passenger door.";
        return null;
    }
    // FSLabs A321neo only: the standard brake offset can disagree with the virtual cockpit.
    // Manual attestation is an explicit alternative, not an IPC measurement.
    internal static bool UsesManualParkingBrake(AircraftIdentity? aircraft) =>
        aircraft?.Approved == true && aircraft.ApprovedModel == "FSLabs A321neo";
    internal static bool ParkingBrakeSatisfied(Sample s, bool pilotConfirmed = false) =>
        UsesManualParkingBrake(s.Aircraft) ? pilotConfirmed : s.ParkingBrake;
    internal static QualitySample ForQuality(Sample s) => new(s.Utc,s.OnGround,s.ParkingBrake,s.ParkingDataValid,s.GroundSpeedKt,
        UsesManualFrontDoor(s.Aircraft) ? s.Quality with {DoorOpen=null} : s.Quality,
        !UsesManualParkingBrake(s.Aircraft) && s.ParkingBrakeRaw is >=0);
    internal static bool ValidParkingData(int engineCount, int? brakeRaw, int speed, int n2a, int n2b, AircraftIdentity aircraft) =>
        engineCount==2 && (UsesManualParkingBrake(aircraft) || brakeRaw is >=0) && speed>=0
        && n2a is >=0 and <=32768 && n2b is >=0 and <=32768;
    internal static string? ParkingBlock(Sample? s, bool pilotConfirmedBrake = false)
    {
        if(s is null || (DateTimeOffset.UtcNow-s.Utc).TotalSeconds>3) return "Waiting for fresh simulator data.";
        if(s.Latitude is null || s.Longitude is null) return "Position IPC data unavailable.";
        if(s.Quality.Slew==1) return "Slew is active.";
        if(s.Quality.SimRate is >256) return "Set simulation rate to 1x.";
        if(!s.Aircraft.Approved) return "Aircraft is not on the approved list or variant is unknown.";
        if(!s.ParkingDataValid) return "Parking / engine data unavailable.";
        if(!s.OnGround) return "Aircraft must be on the ground.";
        if(s.GroundSpeedKt>MaxParkedSpeedKt) return "Aircraft must be stationary.";
        if(!ParkingBrakeSatisfied(s,pilotConfirmedBrake)) return "Set parking brake in the simulator.";
        if(s.Engine1Firing || s.Engine2Firing || s.Engine1N2>MaxStoppedN2 || s.Engine2N2>MaxStoppedN2)
            return "Both engines must be shut down.";
        return null;
    }
}
