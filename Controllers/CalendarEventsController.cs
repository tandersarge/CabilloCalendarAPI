using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using CabilloCalendarAPI.Models;

namespace CabilloCalendarAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CalendarEventsController : ControllerBase
    {
        private readonly string _connectionString;

        public CalendarEventsController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var events = new List<CalendarEvent>();
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            var cmd = new SqlCommand("SELECT EventId, EventDate, EventDescription FROM CalendarEvents", conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                events.Add(new CalendarEvent
                {
                    EventId = reader.GetInt32(0),
                    EventDate = reader.GetString(1),
                    EventDescription = reader.GetString(2)
                });
            }
            return Ok(events);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            var cmd = new SqlCommand("SELECT EventId, EventDate, EventDescription FROM CalendarEvents WHERE EventId = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                var ev = new CalendarEvent
                {
                    EventId = reader.GetInt32(0),
                    EventDate = reader.GetString(1),
                    EventDescription = reader.GetString(2)
                };
                return Ok(ev);
            }
            return NotFound(new { message = $"Event with ID {id} not found." });
        }

        [HttpPost]
        public IActionResult Create([FromBody] CalendarEvent newEvent)
        {
            if (string.IsNullOrWhiteSpace(newEvent.EventDate) || string.IsNullOrWhiteSpace(newEvent.EventDescription))
                return BadRequest(new { message = "EventDate and EventDescription are required." });

            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            var cmd = new SqlCommand("INSERT INTO CalendarEvents (EventDate, EventDescription) VALUES (@date, @desc)", conn);
            cmd.Parameters.AddWithValue("@date", newEvent.EventDate);
            cmd.Parameters.AddWithValue("@desc", newEvent.EventDescription);
            cmd.ExecuteNonQuery();
            return StatusCode(201, new { message = "Event created successfully." });
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] CalendarEvent updatedEvent)
        {
            if (string.IsNullOrWhiteSpace(updatedEvent.EventDate) || string.IsNullOrWhiteSpace(updatedEvent.EventDescription))
                return BadRequest(new { message = "EventDate and EventDescription are required." });

            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            var cmd = new SqlCommand("UPDATE CalendarEvents SET EventDate = @date, EventDescription = @desc WHERE EventId = @id", conn);
            cmd.Parameters.AddWithValue("@date", updatedEvent.EventDate);
            cmd.Parameters.AddWithValue("@desc", updatedEvent.EventDescription);
            cmd.Parameters.AddWithValue("@id", id);
            int rows = cmd.ExecuteNonQuery();
            if (rows == 0) return NotFound(new { message = $"Event with ID {id} not found." });
            return Ok(new { message = "Event updated successfully." });
        }

        [HttpPatch("{id}")]
        public IActionResult Patch(int id, [FromBody] CalendarEventPatch patchEvent)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            var updates = new List<string>();
            if (!string.IsNullOrWhiteSpace(patchEvent.EventDate))
                updates.Add("EventDate = @date");
            if (!string.IsNullOrWhiteSpace(patchEvent.EventDescription))
                updates.Add("EventDescription = @desc");

            if (updates.Count == 0)
                return BadRequest(new { message = "No fields provided to update." });

            var query = $"UPDATE CalendarEvents SET {string.Join(", ", updates)} WHERE EventId = @id";
            var cmd = new SqlCommand(query, conn);

            if (!string.IsNullOrWhiteSpace(patchEvent.EventDate))
                cmd.Parameters.AddWithValue("@date", patchEvent.EventDate);
            if (!string.IsNullOrWhiteSpace(patchEvent.EventDescription))
                cmd.Parameters.AddWithValue("@desc", patchEvent.EventDescription);

            cmd.Parameters.AddWithValue("@id", id);
            int rows = cmd.ExecuteNonQuery();

            if (rows == 0) return NotFound(new { message = $"Event with ID {id} not found." });
            return Ok(new { message = "Event partially updated successfully." });
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            var cmd = new SqlCommand("DELETE FROM CalendarEvents WHERE EventId = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            int rows = cmd.ExecuteNonQuery();
            if (rows == 0) return NotFound(new { message = $"Event with ID {id} not found." });
            return Ok(new { message = "Event deleted successfully." });
        }
    }

    public class CalendarEventPatch
    {
        public string? EventDate { get; set; }
        public string? EventDescription { get; set; }
    }
}