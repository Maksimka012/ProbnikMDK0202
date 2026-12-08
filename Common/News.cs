namespace Common
{
    public class News
    {
        public string Name { get; set; }
        public string Desc { get; set; }
        public DateTime Date { get; set; }
        public string Src { get; set; }
        public string SrcImg { get; set; }
        public News(string name, string desc, DateTime date, string src, string srcImg)
        {
            Name = name;
            Desc = desc;
            Date = date;
            Src = src;
            SrcImg = srcImg;
        }
    }
}
