using Griffin.Core.Event;
using Wolverine.Attributes;

namespace Booking;

[MessageIdentity("booking-confirmed")]
public record BookingConfirmed(Guid Id, string FlightNumber, string SeatNumber) : IIntegrationEvent;
