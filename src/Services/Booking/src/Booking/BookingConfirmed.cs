using Griffin.Core.Event;
using Wolverine.Attributes;

namespace Booking;

[MessageIdentity("booking-confirmed")]
public record BookingConfirmed : IIntegrationEvent
{
    public required Guid Id { get; init; }
    public required string FlightNumber { get; init; }
    public required string SeatNumber { get; init; }
    public required string PassengerName { get; init; }
}
