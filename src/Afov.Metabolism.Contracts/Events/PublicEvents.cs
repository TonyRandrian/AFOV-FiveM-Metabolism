namespace Afov.Metabolism.Contracts.Events;

public static class PublicEvents
{
    /// Received: another resource asks the metabolism to do something
    public const string AddToGauge = "metabolism:api:addToGauge";
    public const string StartGaugeChange = "metabolism:api:startGaugeChange";
    public const string StopGaugeChange = "metabolism:api:stopGaugeChange";
    public const string GetGauge = "metabolism:api:getGauge";

    /// Sent: the metabolism tells the other resources what happened
    public const string Died = "metabolism:public:died";
    public const string GaugeStateChanged = "metabolism:public:gaugeStateChanged";
}
