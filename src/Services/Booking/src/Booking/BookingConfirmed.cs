using Griffin.Core.Event;

namespace Booking;

public record BookingConfirmed(Guid Id, string FlightNumber, string SeatNumber) : IIntegrationEvent;
