using System.Net.Http;
using System.Text.Json;

namespace dzHttp
{
    class Program
    {
        static async Task Main(string[] args)
        {
            await GetExample();
        }
        static async Task GetExample()
        {
            Console.Write("Введіть текст для пошуку: ");
            string query = Console.ReadLine();

            HttpClient client = new HttpClient();

            string url = $"https://api.duckduckgo.com/?q={query}&format=json";

            var response = await client.GetAsync(url);
            string json = await response.Content.ReadAsStringAsync();

            Response result = JsonSerializer.Deserialize<Response>(json);

            Console.WriteLine("Результати пошуку:");

            foreach (var item in result.RelatedTopics)
            {
                Console.WriteLine(item.Text);
                Console.WriteLine(item.FirstURL);
                Console.WriteLine("----------------------------");
            }
            
        }
    }
}
class Topic
{
    public string Text { get; set; }
    public string FirstURL { get; set; }
}

class Response
{
    public Topic[] RelatedTopics { get; set; }
}
