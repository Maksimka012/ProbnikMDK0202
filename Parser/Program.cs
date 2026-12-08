using Common;
using HtmlAgilityPack;
using System.Diagnostics;
using System.Net;
using System.Timers;

namespace Parser
{
    internal class Program
    {
        public static float TimeUpdate = 60;
        public static int Month = 1;
        public static List<News> News = new List<News>();
        public static string Url = "https://pspu.ru/";
        public static System.Timers.Timer Timer;
        public static Stream file = File.Create("debug.txt");
        public static TextWriterTraceListener listner = new TextWriterTraceListener(file);

        public static async Task Main(string[] args)
        {
            Trace.Listeners.Add(listner);
            Trace.AutoFlush = true;

            Console.WriteLine("Введите частоту обновления:");
            string update = Console.ReadLine();
            if (update != "")
                TimeUpdate = Convert.ToInt32(update);

            Console.WriteLine("Введите период:");
            string period = Console.ReadLine();
            if (period != "")
                Month = Convert.ToInt32(period);

            Timer = new System.Timers.Timer(TimeUpdate*1000);
            Timer.Elapsed += TimerTick;
            Timer.Start();

            Console.Read();
        }

        public static void TimerTick(object sender, ElapsedEventArgs e)
        {
            AsyncGetContent();
        }

        public static async void AsyncGetContent()
        {
            string content = await GetContent();
            ParseContent(content);
        }

        public static async Task<string> GetContent()
        {
            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(Url);
                using(HttpWebResponse response = (HttpWebResponse) await request.GetResponseAsync())
                {
                    using(StreamReader reader = new StreamReader(response.GetResponseStream()))
                    {
                        string content = await reader.ReadToEndAsync();
                        Trace.WriteLine("Получение контента");
                        return content;
                    }
                }
            } catch (Exception ex)
            {
                return null;
            }
        }
        public static void ParseContent(string content)
        {
            try
            {
                News.Clear();

                HtmlDocument htmlDocument = new HtmlDocument();
                htmlDocument.LoadHtml(content);
                var doc = htmlDocument.DocumentNode;
                var ListNews = doc.SelectNodes("//div[contains(@class, 'news__item')]");

                foreach(var item in ListNews)
                {
                    string name = HtmlEntity.DeEntitize(item.SelectSingleNode(".//h5[not(@class)]")?.InnerText ?? "");
                    string desc = HtmlEntity.DeEntitize(item.SelectSingleNode(".//p[not(@class)]")?.InnerText ?? "");
                    string date = HtmlEntity.DeEntitize(item.SelectSingleNode(".//div[@class='news__date']")?.InnerText ?? "");
                    string src = HtmlEntity.DeEntitize(item.SelectSingleNode(".//div[@class='news__title']/a")?.GetAttributeValue("href", "")?? "");
                    string srcimg = HtmlEntity.DeEntitize(item.SelectSingleNode(".//div[@class='news__image']/img")?.GetAttributeValue("src", "") ?? "");

                    DateTime nDate = DateTime.Parse(date);
                    if (nDate.Month != Month) continue;

                    News nNew = new News(name, desc, nDate, src, srcimg);
                    News.Add(nNew);
                }

            } catch (Exception ex)
            {

            }
        }
    }
}