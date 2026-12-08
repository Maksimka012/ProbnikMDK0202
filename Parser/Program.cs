using Common;
using HtmlAgilityPack;
using Newtonsoft.Json;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json.Nodes;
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

            AsyncGetContent();
            StartServer();

            Console.Read();
        }


        public static void StartServer()
        {
            IPAddress ip = IPAddress.Parse("127.0.0.1");
            IPEndPoint end = new IPEndPoint(ip, 5000);
            Socket listner = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            listner.Bind(end);
            listner.Listen(10);

            while (true)
            {
                Socket handler = listner.Accept();
                byte[] bytes = new byte[10000];
                int lbytes = handler.Receive(bytes);
                string message = Encoding.UTF8.GetString(bytes, 0, lbytes);
                Command command = JsonConvert.DeserializeObject<Command>(message);

                if(command.Message == "start")
                {
                    string response = JsonConvert.SerializeObject(News);
                    bytes = Encoding.UTF8.GetBytes(response);
                    handler.Send(bytes);
                }
            }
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
                    string srcimg = HtmlEntity.DeEntitize(item.SelectSingleNode(".//div[@class='news__image']/a/img")?.GetAttributeValue("src", "") ?? "");

                    DateTime nDate = DateTime.Parse(date);
                    if (nDate.Month != Month) continue;

                    News nNew = new News(name, desc, nDate, src, srcimg);
                    News.Add(nNew);
                }
                Console.WriteLine("Завершил парсинг");

            } catch (Exception ex)
            {

            }
        }
    }
}