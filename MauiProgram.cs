using Microsoft.Extensions.Logging;
using Plugin.LocalNotification;
using SubsTracker.Services;
using SubsTracker.ViewModels;
using SubsTracker.Views;
using INotificationService = SubsTracker.Services.INotificationService;

namespace SubsTracker;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseLocalNotification()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // Register Services (Singleton - shared instance)
        builder.Services.AddSingleton<IDataService, DataService>();
        builder.Services.AddSingleton<INotificationService, NotificationService>();

        // Register ViewModels (Transient - new instance each time)
        builder.Services.AddTransient<SubscriptionListViewModel>();
        builder.Services.AddTransient<AddEditSubscriptionViewModel>();
        builder.Services.AddTransient<SubscriptionDetailViewModel>();

        // Register Pages (Transient - new instance each time)
        builder.Services.AddTransient<SubscriptionListPage>();
        builder.Services.AddTransient<AddEditSubscriptionPage>();
        builder.Services.AddTransient<SubscriptionDetailPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
