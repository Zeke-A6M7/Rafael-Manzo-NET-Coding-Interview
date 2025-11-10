using Microsoft.AspNetCore.Mvc;
using SecureFlight.Api.Utils;
using SecureFlight.Core.DataTransferObjects;
using SecureFlight.Core.Entities;
using SecureFlight.Core.Interfaces;
using SecureFlight.Core.Mapping;

namespace SecureFlight.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class FlightsController(
    IService<Flight> flightService,
    IService<Passenger> passengerService,
    IService<PassengerFlight> passengerFlightService)
    : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<FlightDataTransferObject>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Get()
    {
        var flights = await flightService.GetAllAsync();
        return flights.Succeeded
            ? Ok(flights.Result.Select(x => x.ToFlightDto()))
            : Problem(flights.ErrorResult.Message, statusCode: flights.ErrorResult.Code.ToHttpStatusCode(), title: "Error Retrieving Flights");
    }

    [HttpPut]
    [ProducesResponseType(typeof(PassengerFlightDataTransferObject), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]

    public async Task<IActionResult> AddPassengerToExistingFlight([FromRoute] string code,  PassengerFlightDataTransferObject passengerFlightDto)
    {
        try
        {
            var flightResponse =  await flightService.FindAsync(passengerFlightDto.FlightId);

            if(flightResponse.Succeeded == false)
            {
                return Problem($"The flight '{code}' was not found", title: "Flight Not Found", statusCode: StatusCodes.Status404NotFound);
            }

            var passengerResponse =  await passengerService.FindAsync(passengerFlightDto.PassengerId);

            if(passengerResponse.Succeeded == false)
            {
                return Problem($"The passenger Id'{passengerFlightDto.PassengerId}' was not found", title: "Passenger Not Found", statusCode: StatusCodes.Status404NotFound);
            }

            var passengerFlight = new PassengerFlight
            {
                FlightId = passengerFlightDto.FlightId,
                PassengerId = passengerFlightDto.PassengerId
            };

            var entity = (await passengerFlightService.AddAsync(passengerFlight)).Result;

            return Ok(entity);
        }catch(Exception ex)
        {
            // Log ex.Message, ex.InnerException.Message, ex.StackTrace
            return Problem($"There was a problem while executing this request", title: "Error", statusCode: StatusCodes.Status500InternalServerError);
        }
    }
}