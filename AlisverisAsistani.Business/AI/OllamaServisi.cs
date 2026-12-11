using System.Net.Http.Json;

namespace AlisverisAsistani.Business.AI;

public class OllamaServisi : IYapayZekaServisi
{
    // Ollama bilgisayarda şu adreste çalışır
    private static readonly HttpClient _http = new()
    {
        BaseAddress = new Uri("http://localhost:11434"),
        Timeout = TimeSpan.FromMinutes(5)
    };

    private readonly string _model;

    public OllamaServisi(string model = "qwen2.5:7b")
    {
        _model = model;
    }

    public string Ad => $"Ollama ({_model})";

    public async Task<string> SorAsync(string sistemMesaji, string kullaniciMesaji, CancellationToken iptal = default)
    {
        var istek = new
        {
            model = _model,
            stream = false,
            format = "json",                     // cevabı JSON olarak iste
            keep_alive = "30m",                  // model 30 dakika hafızada kalsın
            options = new
            {
                temperature = 0.2,               // düşük = daha tutarlı cevap
                num_predict = 600,               // en fazla 600 parça yaz, takılı kalmasın
                num_ctx = 4096                   // uzun ürün listesinin tamamını okuyabilsin
            },
            messages = new[]
            {
                new { role = "system", content = sistemMesaji },
                new { role = "user", content = kullaniciMesaji }
            }
        };

        try
        {
            using var cevap = await _http.PostAsJsonAsync("/api/chat", istek, iptal);

            if (!cevap.IsSuccessStatusCode)
            {
                string detay = await cevap.Content.ReadAsStringAsync(iptal);
                throw new YapayZekaException($"Yapay zeka hata döndürdü ({(int)cevap.StatusCode}): {detay}");
            }

            var sonuc = await cevap.Content.ReadFromJsonAsync<OllamaCevap>(cancellationToken: iptal);
            return sonuc?.Message?.Content
                   ?? throw new YapayZekaException("Yapay zekadan boş cevap geldi.");
        }
        catch (HttpRequestException)
        {
            throw new YapayZekaException("Yapay zekaya bağlanılamadı. Ollama programının açık olduğundan emin olun.");
        }
        catch (TaskCanceledException) when (!iptal.IsCancellationRequested)
        {
            throw new YapayZekaException("Yapay zeka çok uzun sürede cevap vermedi. Lütfen tekrar deneyin.");
        }
    }

    // Ollama'nın cevabını okumak için küçük sınıflar
    private class OllamaCevap
    {
        public OllamaMesaj? Message { get; set; }
    }

    private class OllamaMesaj
    {
        public string? Content { get; set; }
    }
}