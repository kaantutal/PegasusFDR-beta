namespace PegasusFDR;
// Simulator-only recording conditions; not a real-world flight procedure.
internal static class FlightRules
{
    internal const double MaxParkedSpeedKt = 0.5;
    internal const double MaxStoppedN2 = 5.0;
    // PMDG standard Exit 1 is not a verified front-door channel. Use an explicit pilot attestation.
    internal static bool UsesManualFrontDoor(AircraftIdentity? aircraft) =>
        aircraft?.Approved == true && aircraft.ApprovedModel == "PMDG 737-800";
    internal static string? StartDoorBlock(bool? exitOneOpen, bool frontDoorMappingConfirmed, bool manualConfirmation = false)
    {
        if(manualConfirmation) return frontDoorMappingConfirmed ? null : "Confirm the front passenger door is open in the simulator (manual).";
        if(exitOneOpen is null) return "Door IPC data unavailable.";
        if(exitOneOpen != true) return "Open the front passenger door (IPC Exit 1).";
        if(!frontDoorMappingConfirmed) return "Confirm Exit 1 represents the front passenger door.";
        return null;
    }
    internal static string? ParkingBlock(Sample? s)
    {
        if(s is null || (DateTimeOffset.UtcNow-s.Utc).TotalSeconds>3) return "Waiting for fresh simulator data.";
        if(s.Latitude is null || s.Longitude is null) return "Position IPC data unavailable.";
        if(s.Quality.Slew==1) return "Slew is active.";
        if(s.Quality.SimRate is >256) return "Set simulation rate to 1x.";
        if(!s.Aircraft.Approved) return "Aircraft is not on the approved list or variant is unknown.";
        if(!s.ParkingDataValid) return "Parking / engine data unavailable.";
        if(!s.OnGround) return "Aircraft must be on the ground.";
        if(s.GroundSpeedKt>MaxParkedSpeedKt) return "Aircraft must be stationary.";
        if(!s.ParkingBrake) return "Set parking brake in the simulator.";
        if(s.Engine1Firing || s.Engine2Firing || s.Engine1N2>MaxStoppedN2 || s.Engine2N2>MaxStoppedN2)
            return "Both engines must be shut down.";
        return null;
    }
}
