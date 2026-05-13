using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace CutWallsByLevel.APP
{
    public class WallCutterAPP : IExternalApplication
    {
        public Result OnStartup(UIControlledApplication app)
        {
            try
            {
                try
                {
                    app.CreateRibbonTab("Mazen's");
                }
              
                catch { }         

                BitmapImage iconEntry = new BitmapImage(new Uri("pack://application:,,,/CutWallsByLevel;component/Resources/app_icon.png", UriKind.RelativeOrAbsolute));

                RibbonPanel panel = app.CreateRibbonPanel("Mazen's", "Split Wall");

                string path = Assembly.GetExecutingAssembly().Location;

                PushButtonData p2 = new PushButtonData("btn3", "WallSplitter", path, "CutWallsByLevel.ViewModels.WallSplitterVM");
                p2.LargeImage = iconEntry; p2.Image = iconEntry;
                p2.ToolTip = "Split Selected Wall By Levels";
                panel.AddItem(p2);

                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                TaskDialog.Show("Error", ex.Message);
                return Result.Failed;
            }
        }

        public Result OnShutdown(UIControlledApplication app)
        {

            return Result.Succeeded;
        }
    }
}
