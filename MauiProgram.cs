using Microsoft.Extensions.Logging;
using Microsoft.Maui.LifecycleEvents;

namespace simLottery
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureMauiHandlers(handler =>
                {
                    //handler.
                })
                .ConfigureLifecycleEvents(e =>
                {

                })
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif
                
            return builder.Build();
        }
    }
}
