namespace MauiApp5
{
    public partial class App : Application
    {
        private Exception? startupException;
        private Exception? pendingException;

        public App()
        {
            AppDomain.CurrentDomain.UnhandledException += (_, args) =>
            {
                var exception = args.ExceptionObject as Exception
                    ?? new Exception(args.ExceptionObject?.ToString() ?? "Unknown exception");
                ReportException("Unhandled exception", exception);
            };

            TaskScheduler.UnobservedTaskException += (_, args) =>
            {
                args.SetObserved();
                ReportException("Background task exception", args.Exception);
            };

            try
            {
                InitializeComponent();
            }
            catch (Exception exception)
            {
                startupException = exception;
            }
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            if (startupException is not null)
            {
                return CreateErrorWindow("Application initialization failed", startupException);
            }

            try
            {
                var page = new AppShell();
                if (pendingException is not null)
                {
                    var exception = pendingException;
                    pendingException = null;
                    page.Loaded += async (_, _) => await ShowExceptionAsync(page, "Unhandled exception", exception);
                }

                return new Window(page);
            }
            catch (Exception exception)
            {
                return CreateErrorWindow("Application startup failed", exception);
            }
        }

        private Window CreateErrorWindow(string title, Exception exception)
        {
            var page = new ContentPage
            {
                Title = title,
                Content = new ScrollView
                {
                    Content = new Label
                    {
                        Text = exception.ToString(),
                        Padding = 24,
                        VerticalOptions = LayoutOptions.Start
                    }
                }
            };

            page.Loaded += async (_, _) => await ShowExceptionAsync(page, title, exception);
            return new Window(page);
        }

        private void ReportException(string title, Exception exception)
        {
            MainThread.BeginInvokeOnMainThread(async () =>
            {
                var page = Windows.FirstOrDefault()?.Page;
                if (page is null)
                {
                    pendingException = exception;
                    return;
                }

                await ShowExceptionAsync(page, title, exception);
            });
        }

        private static async Task ShowExceptionAsync(Page page, string title, Exception exception)
        {
            try
            {
                var message = exception.ToString();
                if (message.Length > 4000)
                {
                    message = message[..4000] + "\n... (details truncated)";
                }

                await page.DisplayAlert(title, message, "OK");
            }
            catch
            {
            }
        }
    }
}
