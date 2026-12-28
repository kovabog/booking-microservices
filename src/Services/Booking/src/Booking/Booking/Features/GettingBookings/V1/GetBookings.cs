namespace Booking.Booking.Features.CreatingBook.V1;

using Ardalis.GuardClauses;
using Griffin.Core.CQRS;
using Griffin.Web;
using Duende.IdentityServer.EntityFramework.Entities;
using FluentValidation;
using Mapster;
using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using global::Booking.Data;
using MongoDB.Driver;
using MongoDB.Driver.Linq;
using global::Booking.Booking.Dtos;

public record GetBookings() : IQuery<GetBookingsResult>
{
}

public record GetBookingsResult(IList<BookingResponseDto> bookings);

public record GetBookingsRequestDto();

public record GetBookingsResponseDto(IList<BookingResponseDto> bookings);

public class GetBookingEndpoint : IMinimalEndpoint
{
    public IEndpointRouteBuilder MapEndpoint(IEndpointRouteBuilder builder)
    {
        builder.MapGet($"{EndpointConfig.BaseApiPath}/booking", async (IMediator mediator, IMapper mapper,
                CancellationToken cancellationToken) =>
            {
                var result = await mediator.Send(new GetBookings(), cancellationToken);

                var response = result.Adapt<GetBookingsResponseDto>();

                return Results.Ok(response);
            })
            .RequireAuthorization(nameof(ApiScope))
            .WithName("GetBookings")
            .WithApiVersionSet(builder.NewApiVersionSet("Booking").Build())
            .Produces<GetBookingsResponseDto>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .WithSummary("Get Bookings")
            .WithDescription("Get Bookings")
            .WithOpenApi()
            .HasApiVersion(1.0);

        return builder;
    }
}

internal class GetBookingsQueryHandler : IQueryHandler<GetBookings, GetBookingsResult>
{
    private readonly BookingReadDbContext _bookingReadDbContext;

    public GetBookingsQueryHandler(
        BookingReadDbContext bookingReadDbContext)
    {
        _bookingReadDbContext = bookingReadDbContext;
    }

    public async Task<GetBookingsResult> Handle(GetBookings query, CancellationToken cancellationToken)
    {
        Guard.Against.Null(query, nameof(query));

        var bookings = await _bookingReadDbContext.Booking.AsQueryable().ToListAsync(cancellationToken);

        return new GetBookingsResult(bookings.Adapt<List<BookingResponseDto>>());
    }
}