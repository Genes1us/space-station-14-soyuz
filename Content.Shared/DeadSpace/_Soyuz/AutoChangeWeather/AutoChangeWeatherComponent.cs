using Robust.Shared.Prototypes;
using System.Collections.Generic;

namespace Content.Shared.DeadSpace._Soyuz.AutoChangeWeather;

[RegisterComponent]
public sealed partial class AutoChangeWeatherComponent : Component
{
    [DataField(required: true)]
    public List<EntProtoId> WeatherSequence = new();

    [DataField]
    public float Interval = 600f; // 10 минут

    [DataField]
    public Dictionary<EntProtoId, string> Announcements = new();

    [DataField]
    public string Sender = "АСС 'Марта'";

    [ViewVariables]
    public int CurrentIndex = 0;

    [ViewVariables]
    public TimeSpan NextChangeTime;
}