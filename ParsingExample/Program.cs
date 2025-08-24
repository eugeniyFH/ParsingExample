using static System.Net.WebRequestMethods;

class Parsig {
 
   static async Task Main(string[] args)
{

        
        

       try
        {
            string Htttp  = "https://www.cbr-xml-daily.ru/daily_json.js";
            string httpWeather = "https://api.openweathermap.org/data/2.5/weather?q=Москва&appid=твой_ключ&units=metric&lang=ru";
            await WeatherParser();
            await ConverterParser();
            await NewDataParser();

            // код HTTP запроса
         }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"Ошибка сети: {ex.Message}");
        }
        catch (TaskCanceledException)
        {
            Console.WriteLine("Таймаут запрос а"); }
    }
    static Task WeatherParser()
    {   
       
       

    }
    static Task ConverterParser()
    {

    }
    static Task NewDataParser()
    {

    }

}
class CurrectValute
{
    public Dictionary<string, Currency> Valute {  get; set; }

}
class Currency
{
    public string Name { get; set; }
    public decimal Value { get; set; }
    public decimal Previous {  get; set; }   
    public decimal Change =>Value - Previous;
    public string CurrencySymbol=> Change  >= 0 ? "↑" : "↓";

}
class CityWeather
{
    public string Name { get; set; }
    public Main main { get; set; }
    public List<Weather> weather { get; set; }
    public Wind wind { get; set; }

}
class Main
{
    public decimal temp {  get; set; }
    public decimal feels_like { get; set; }
    public decimal humidity { get; set; }
}
class Weather
{
    public string description { get; set; }
    public string icon { get; set; }

}
class Wind
{
    public decimal speed { get; set; }
}
class NewData
{

}

