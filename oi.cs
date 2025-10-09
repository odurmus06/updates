using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Timers;
using System.Collections.Generic;

class Program
{
    static System.Timers.Timer timer;
    static HashSet<string> printedTimes = new HashSet<string>(); // Zaman damgalarını tutar

    static void Main()
    {
        timer = new System.Timers.Timer(3000); // 3 saniye
        timer.Elapsed += async (sender, e) => await CheckOpenInterest();
        timer.AutoReset = true;
        timer.Enabled = true;

        Console.WriteLine("🚀 Pump/Dump kontrol sistemi başlatıldı...");
        Console.ReadLine(); // Uygulama açık kalsın
    }

    static async Task CheckOpenInterest()
    {
        string url = "https://fapi.binance.com/futures/data/openInterestHist?symbol=GIGGLEUSDT&period=5m&limit=2";

        try
        {
            using HttpClient client = new HttpClient();
            var response = await client.GetStringAsync(url);

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var data = JsonSerializer.Deserialize<OpenInterestEntry[]>(response, options);

            if (data == null || data.Length < 2)
            {
                Console.WriteLine("Veri yetersiz, analiz yapılamadı.");
                return;
            }

            var prev = data[0];
            var curr = data[1];

            decimal oiPrev = prev.GetOI();
            decimal oiCurr = curr.GetOI();
            decimal oiValuePrev = prev.GetOIValue();
            decimal oiValueCurr = curr.GetOIValue();

            decimal oiChange = (oiCurr - oiPrev) / oiPrev * 100;
            decimal oiValueChange = (oiValueCurr - oiValuePrev) / oiValuePrev * 100;

            string timeTR = UnixToTime(curr.Timestamp).ToString("HH:mm");

            // Eğer bu saat daha önce yazdırıldıysa, atla
            if (printedTimes.Contains(timeTR))
                return;

            printedTimes.Add(timeTR); // Yeni saat ekleniyor

            // 🚀 Pump sinyali
            if (oiChange > 0.2m && oiValueChange > 1.0m)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"[{timeTR}] 🚀 Pump sinyali! OI: {oiChange:F2}%, OI Value: {oiValueChange:F2}%");
            }
            // 💥 Dump sinyali
            else if (oiChange < -0.2m && oiValueChange < -1.0m)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[{timeTR}] 💥 Dump sinyali! OI: {oiChange:F2}%, OI Value: {oiValueChange:F2}%");
            }
            // ⚠️ Nötr bar
            else
            {
                Console.ResetColor();
                Console.WriteLine($"[{timeTR}] Normal bar. OI: {oiChange:F2}%, OI Value: {oiValueChange:F2}%");
            }

            Console.ResetColor();
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Hata oluştu: {ex.Message}");
            Console.ResetColor();
        }
    }

    static DateTime UnixToTime(long timestamp)
    {
        return DateTimeOffset.FromUnixTimeMilliseconds(timestamp).ToOffset(TimeSpan.FromHours(3)).DateTime;
    }
}

public class OpenInterestEntry
{
    public string Symbol { get; set; }
    public string SumOpenInterest { get; set; }
    public string SumOpenInterestValue { get; set; }
    public long Timestamp { get; set; }

    public decimal GetOI() => decimal.Parse(SumOpenInterest);
    public decimal GetOIValue() => decimal.Parse(SumOpenInterestValue);
}
