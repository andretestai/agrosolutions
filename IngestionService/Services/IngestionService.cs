using IngestionService.DTOs;
using IngestionService.Models;
using MassTransit;
using Microsoft.AspNetCore.Connections;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace IngestionService.Services;

public class IngestionService
{
    private static readonly List<SensorReading> _readings = new();
    private readonly ISendEndpointProvider _publishedEndpoint;

    public IngestionService(ISendEndpointProvider publishEndpoint)
    {
        _publishedEndpoint = publishEndpoint;
    }

    public async Task<SensorReadingResponse> AddAsync(SensorReadingRequest req)
    {
        var reading = new SensorReading
        {
            FieldId = req.FieldId,
            SoilHumidity = req.SoilHumidity,
            Temperature = req.Temperature,
            Precipitation = req.Precipitation,
        };

        _readings.Add(reading);

        var endpoint = await _publishedEndpoint.GetSendEndpoint(new Uri("queue:sensor.data"));

        await endpoint.Send(new SensorDataEvent(
            reading.FieldId,
            reading.SoilHumidity,
            reading.Temperature,
            reading.Precipitation,
            reading.RecordedAt
            ));

        return ToResponse(reading);
    }

    public List<SensorReadingResponse> GetByField(Guid fieldId)
    {
        return _readings
            .Where(r  => r.FieldId == fieldId)
            .OrderByDescending(r => r.RecordedAt)
            .Select(ToResponse)
            .ToList();
    }

    private static SensorReadingResponse ToResponse(SensorReading r) => new(
        r.Id,
        r.FieldId,
        r.SoilHumidity,
        r.Temperature,
        r.Precipitation,
        r.RecordedAt);
}