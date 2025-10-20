using AutoInsight.DashboardAPI.Models;
using System.Xml.Linq;

namespace AutoInsight.DashboardAPI.Repositories
{
    public static class DashboardRepository
    {
        private static readonly List<Dashboard> Dashboards = new()
        {
            new Dashboard
            {
                Id = 1,
                Name = "Sales Overview",
                Widgets = new List<Widget>
                {
                    new Widget { Title = "Monthly Sales", Type = "chart", X = 0, Y = 0, W = 2, H = 2 },
                    new Widget { Title = "Top Products", Type = "table", X = 2, Y = 0, W = 2, H = 2 }
                }
            }
        };

        public static List<Dashboard> GetAll() => Dashboards;
        public static Dashboard? GetById(int id) => Dashboards.FirstOrDefault(d => d.Id == id);
        public static Dashboard Add(Dashboard dashboard)
        {
            dashboard.Id = Dashboards.Max(d => d.Id) + 1;
            Dashboards.Add(dashboard);
            return dashboard;
        }
        public static void Update(Dashboard dashboard)
        {
            var existing = GetById(dashboard.Id);
            if (existing == null) return;
            existing.Name = dashboard.Name;
            existing.Widgets = dashboard.Widgets;
        }
        public static void Delete(int id)
        {
            var dash = GetById(id);
            if (dash != null) Dashboards.Remove(dash);
        }
    }
}
