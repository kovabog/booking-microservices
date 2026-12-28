namespace Flight.Booking.Consumers.BookingConfirmed.V1;

using Ardalis.GuardClauses;
using Griffin.Core.EventBus.Messages;
using Griffin.Core;
using Griffin.Core.Event;
using Griffin.Web;
using Data;
using Humanizer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Flight;

public class BookingConfirmedHandler
{
    private readonly ILogger<BookingConfirmedHandler> _logger;

    public BookingConfirmedHandler(ILogger<BookingConfirmedHandler> logger)
    {
        _logger = logger;
    }

    public async Task Handle(BookingConfirmed message, CancellationToken cancellationToken)
    {
        Guard.Against.Null(message, nameof(message));

        _logger.LogInformation($"Booking confirmed for {message.SeatNumber}");
    }
}