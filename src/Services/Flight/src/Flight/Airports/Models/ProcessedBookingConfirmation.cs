using System;
using System.Collections.Generic;
using System.Text;

namespace Flight.Airports.Models;

public record ProcessedBookingConfirmation
{
    public ProcessedBookingConfirmation(Guid id)
    {
        Id = id;
        ProcessedAt = DateTime.UtcNow;
    }

    public Guid Id { get; init; }
    public DateTime ProcessedAt { get; init; }
}
