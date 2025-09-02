using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MedalsMod.Data;


internal class TimeJsonConverter : JsonConverter<Time>
{
    public override Time Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.String)
        {
            throw new JsonException("Expected string for Time value.");
        }

        var str = reader.GetString();
        if (Time.TryParse(str!, out var parsed))
            return parsed;

        throw new JsonException($"Invalid time format: {str}");
    }

    public override void Write(Utf8JsonWriter writer, Time value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.GetStringWithMilliseconds());
    }
}

[JsonConverter(typeof(TimeJsonConverter))]
internal record Time
{
    internal static Time Zero => new Time();

    [JsonIgnore]
    public ulong TotalSeconds => stamp / 1000;
    
    [JsonInclude]
    public ulong stamp;

    public Time()
    {
        stamp = 0;
    }

    public Time(ulong stamp)
    {
        this.stamp = stamp;
    }
    
    public Time(DateTime timestamp1, DateTime timestamp2)
    {
        stamp = (ulong)(timestamp2 - timestamp1).TotalMilliseconds;
    }
    
    public Time(ulong minutes, ulong seconds)
    {
        stamp = (minutes * 60 + seconds) * 1000;
    }

    public string GetStringWithMilliseconds()
    {
        var minutes = stamp / 60000;
        var seconds = stamp % 60000 / 1000;
        var milliseconds = stamp % 1000;

        return minutes.ToString("D2") + ":" + seconds.ToString("D2") + "." + milliseconds.ToString("D3");
    }

    [Obsolete("Use `ToString` instead.")]
    public string GetString()
    {
        return ToString();
    }

    public static bool TryParse(string s, out Time time)
    {
        time = Zero;

        // Expect format "M:SS.mmm" or "MM:SS.mmm" where M can be > 59
        var parts = s.Split(':');
        if (parts.Length != 2)
            return false;

        if (!int.TryParse(parts[0], out var minutes))
            return false;

        // second+millis part "SS.mmm"
        var secParts = parts[1].Split('.');
        if (secParts.Length != 2)
            return false;

        if (!int.TryParse(secParts[0], out var seconds) || seconds < 0 || seconds > 59)
            return false;

        if (!int.TryParse(secParts[1], out var millis) || millis < 0 || millis > 999)
            return false;

        var totalMs = (minutes * 60_000L) + (seconds * 1000L) + millis;
        time = new Time((ulong)totalMs);
        return true;
    }

    public override string ToString()
    {
        var minutes = stamp / 60000;
        var seconds = stamp % 60000 / 1000;

        return minutes.ToString("D2") + ":" + seconds.ToString("D2");
    }

    /// <summary>
    /// This method is <b><i>lenient</i></b>, a time of <c>10:00.999</c> beats a time of <c>10:00</c> flat. <br/>
    /// (One second is added)
    /// </summary>
    /// <param name="other">Time to compare against</param>
    /// <returns>If this Time is beaten by the <paramref name="other"/> <b><i>leniently</i></b></returns>
    public bool IsBeatenBy(Time other)
    {
        return other.stamp < stamp + 1000;
    }

    public static bool operator <(Time left, Time right)
    {
        return left.stamp < right.stamp;
    }

    public static bool operator >(Time left, Time right)
    {
        return left.stamp > right.stamp;
    }

    public static Time operator +(Time left, Time right)
    {
        return new(left.stamp + right.stamp);
    }
    
    public static Time operator -(Time left, Time right)
    {
        if (right > left)
            return Zero;
        return new(left.stamp - right.stamp);
    }
}
