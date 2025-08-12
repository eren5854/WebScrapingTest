using System;
using System.Net.Http;
using System.Threading.Tasks;
using HtmlAgilityPack;

class Program
{
    static async Task Main(string[] args)
    {
        string url = "https://www.amazon.com.tr/ASUS-ZENSCREEN-MB16ACE-Ta%C5%9F%C4%B1nabilir-1920X1080/dp/B082CVXQLX/?_encoding=UTF8&pd_rd_w=KwWqB&content-id=amzn1.sym.f92c583b-2c17-49fd-a1eb-fc39eedca66f&pf_rd_p=f92c583b-2c17-49fd-a1eb-fc39eedca66f&pf_rd_r=2RFMXD092ZRMFMMDXC8J&pd_rd_wg=bZRok&pd_rd_r=699f6ff5-23cf-4d40-a68d-5945db87668a&ref_=pd_hp_d_btf_pd_pss_gwp_d_0&th=1";

        using var httpClient = new HttpClient();
        httpClient.DefaultRequestHeaders.Add("accept", "application/json, text/plain, */*");
                httpClient.DefaultRequestHeaders.Add("accept-encoding", "gzip, deflate, br");
                httpClient.DefaultRequestHeaders.Add("accept-language", "en,fr-FR;q=0.9,fr;q=0.8,en-US;q=0.7");
                httpClient.DefaultRequestHeaders.Add("authorization", "Bearerundefined");
                httpClient.DefaultRequestHeaders.Add("cache-control", "no-cache");
                httpClient.DefaultRequestHeaders.Add("referer", $"{url}-yorumlari?sayfa=1");
                httpClient.DefaultRequestHeaders.Add("pragma", "no-cache");
                httpClient.DefaultRequestHeaders.Add("sec-fetch-mode", "cors");
                httpClient.DefaultRequestHeaders.Add("sec-fetch-site", "same-site");
                httpClient.DefaultRequestHeaders.Add("user-agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/139.0.0.0 Safari/537.36");
                httpClient.DefaultRequestHeaders.Add("X-Requested-With", "Fetch");
        var html = await httpClient.GetStringAsync(url);

        var htmlDoc = new HtmlDocument();
        htmlDoc.LoadHtml(html);

        var divs = htmlDoc.DocumentNode.Descendants("span")
            .ToList();

        foreach (var div in divs)
        {
            var paragraphs = div.Descendants("p").Where(p => !string.IsNullOrWhiteSpace(p.InnerText)).ToList();
            if (paragraphs.Count > 0)
            {
                Console.WriteLine(paragraphs[0].InnerText.Trim());
            }
        }
    }
}

//using System;
//using System.Net.Http;
//using System.Threading.Tasks;
//using HtmlAgilityPack;

//class Program
//{
//    static async Task Main(string[] args)
//    {
//        string url = "https://www.amazon.com.tr/ASUS-ZENSCREEN-MB16ACE-Ta%C5%9F%C4%B1nabilir-1920X1080/dp/B082CVXQLX/?_encoding=UTF8&pd_rd_w=KwWqB&content-id=amzn1.sym.f92c583b-2c17-49fd-a1eb-fc39eedca66f&pf_rd_p=f92c583b-2c17-49fd-a1eb-fc39eedca66f&pf_rd_r=2RFMXD092ZRMFMMDXC8J&pd_rd_wg=bZRok&pd_rd_r=699f6ff5-23cf-4d40-a68d-5945db87668a&ref_=pd_hp_d_btf_pd_pss_gwp_d_0&th=1";

//        using var httpClient = new HttpClient();

//        // Header'lar
//        httpClient.DefaultRequestHeaders.Add("accept", "application/json, text/plain, */*");
//        httpClient.DefaultRequestHeaders.Add("accept-encoding", "gzip, deflate, br");
//        httpClient.DefaultRequestHeaders.Add("accept-language", "en,fr-FR;q=0.9,fr;q=0.8,en-US;q=0.7");
//        httpClient.DefaultRequestHeaders.Add("authorization", "Bearerundefined");
//        httpClient.DefaultRequestHeaders.Add("cache-control", "no-cache");
//        httpClient.DefaultRequestHeaders.Add("referer", $"{url}-yorumlari?sayfa=1");
//        httpClient.DefaultRequestHeaders.Add("pragma", "no-cache");
//        httpClient.DefaultRequestHeaders.Add("sec-fetch-mode", "cors");
//        httpClient.DefaultRequestHeaders.Add("sec-fetch-site", "same-site");
//        httpClient.DefaultRequestHeaders.Add("user-agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/139.0.0.0 Safari/537.36");
//        httpClient.DefaultRequestHeaders.Add("X-Requested-With", "Fetch");

//        var html = await httpClient.GetStringAsync(url);

//        var htmlDoc = new HtmlDocument();
//        htmlDoc.LoadHtml(html);

//        // Ürün ismi
//        var nameNode = htmlDoc.DocumentNode.SelectSingleNode("//span[contains(@class,'a-size-large product-title-word-break')]");

//        // Fiyat (Hepsiburada farklı HTML yapısında olabiliyor)
//        var priceNode = htmlDoc.DocumentNode.SelectSingleNode("//div[contains(@class,'z7kokklsVwh0K5zFWjIO')]/span");

//        string name = nameNode?.InnerText.Trim() ?? "İsim bulunamadı";
//        string price = priceNode?.InnerText.Trim() ?? "Fiyat bulunamadı";

//        Console.WriteLine($"Ürün Adı: {name}");
//        Console.WriteLine($"Fiyat: {price}");
//    }
//}
