namespace Flight.Booking.Consumers.BookingConfirmed.V1;

using Ardalis.GuardClauses;
using Data;
using Flight;
using Flight.Airports.Models;
using Flight.Airports.ValueObjects;
using Flight.Flights.Exceptions;
using Griffin.Core;
using Griffin.Core.Event;
using Griffin.Core.EventBus.Messages;
using Griffin.Web;
using Humanizer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

public class BookingConfirmedHandler
{
    private readonly ILogger<BookingConfirmedHandler> _logger;
    private readonly FlightDbContext _flightDbContext;

    public BookingConfirmedHandler(ILogger<BookingConfirmedHandler> logger, FlightDbContext flightDbContext)
    {
        _logger = logger;
        _flightDbContext = flightDbContext;
    }

    public async Task Handle(BookingConfirmed message, CancellationToken cancellationToken)
    {
        Guard.Against.Null(message, nameof(message));
        var bookingExist = await _flightDbContext.ProcessedBookingConfirmations.AnyAsync(e => e.Id == message.Id);
        if (bookingExist)
        {
            _logger.LogInformation($"Booking already added for {message.SeatNumber}");
            return;
        }

        await _flightDbContext.ProcessedBookingConfirmations.AddAsync(new ProcessedBookingConfirmation(message.Id), cancellationToken).ConfigureAwait(false);
        await _flightDbContext.SaveChangesAsync(cancellationToken);
        _logger.LogInformation($"Booking confirmed for {message.SeatNumber}");
    }
}