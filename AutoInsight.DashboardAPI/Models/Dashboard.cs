namespace AutoInsight.DashboardAPI.Models
{
    public class Widget
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Title { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty; // chart, table, kpi
        public int X { get; set; }
        public int Y { get; set; }
        public int W { get; set; }
        public int H { get; set; }
    }

    public class Dashboard
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<Widget> Widgets { get; set; } = new();
    }
}
