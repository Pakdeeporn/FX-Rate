namespace FX_Dtos.Helpers
{
    public class ServiceConfig
    {
        public FrankfurterConfig Frankfurter { get; set; } = new();
    }

    public class FrankfurterConfig
    {
        public string Endpoint { get; set; } = string.Empty;
        public FrankfurterMethod Method { get; set; } = new();
    }

    public class FrankfurterMethod
    {
        public string GetLatestPerTHB { get; set; } = string.Empty;
        public string GetLatestPerTHBByCurrency { get; set; } = string.Empty;
        public string GetAllCurrency { get; set; } = string.Empty;
        public string GetLatestCurrencyByDate { get; set; } = string.Empty;
        public string GetLatestCurrencyBetweenDateBySymbol { get; set; } = string.Empty;
        public string GetLatestCurrencyBetweenDateAll { get; set; } = string.Empty;
    }
}
