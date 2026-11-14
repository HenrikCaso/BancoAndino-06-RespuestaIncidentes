using System;

public static class IncidentTimer
{
    public static string Format(int elapsedMinutes)
    {
        var safeMinutes = Math.Max(0, elapsedMinutes);
        var days = safeMinutes / 1440;
        var hours = (safeMinutes % 1440) / 60;
        var minutes = safeMinutes % 60;
        return string.Format("{0} d {1:00} h {2:00} min desde la primera señal", days, hours, minutes);
    }
}
