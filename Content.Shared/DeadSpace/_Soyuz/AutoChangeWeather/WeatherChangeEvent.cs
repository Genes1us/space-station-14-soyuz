// Мёртвый Космос, Союз-1, Licensed under custom terms with restrictions on public hosting and commercial use, full text: https://raw.githubusercontent.com/dead-space-server/space-station-14-soyuz/master/LICENSE-SOYUZ.TXT
using Content.Shared.Weather;

namespace Content.Shared.DeadSpace._Soyuz.AutoChangeWeather;

public sealed class WeatherChangedEvent : EntityEventArgs
{
    public EntityUid MapUid;
    public WeatherPrototype? NewWeather;

    public WeatherChangedEvent(EntityUid mapUid, WeatherPrototype? newWeather, bool isManual = false)
    {
        MapUid = mapUid;
        NewWeather = newWeather;
    }
}