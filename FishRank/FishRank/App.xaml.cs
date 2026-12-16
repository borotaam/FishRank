using FishRank.Data;
using System.Windows;

namespace FishRank
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            using (var db = new AppDbContext())
            {
                db.Database.EnsureCreated();
            }
        }
    }
}