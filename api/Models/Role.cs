using System.Text.Json.Serialization;

namespace api.Models;

[JsonConverter(typeof(JsonStringEnumConverter))] // frontend sends and expects "STUDENT" / "TEACHER"
public enum Role
{
    STUDENT,
    TEACHER
}