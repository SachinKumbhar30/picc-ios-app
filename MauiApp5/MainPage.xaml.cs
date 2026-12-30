namespace MauiApp5
{
    public partial class MainPage : ContentPage
    {
        private string currentUrl = "https://piccindia.com/?s=mobile&o=ios&v=1.0.0"; // Your default site
        private bool hasInitialized;
        private Exception? startupException;

        public MainPage()
        {
            try
            {
                InitializeComponent();
            }
            catch (Exception exception)
            {
                startupException = exception;
            }
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            if (hasInitialized)
            {
                return;
            }

            hasInitialized = true;
            if (startupException is not null)
            {
                ShowException("Page initialization failed", startupException);
                return;
            }

            TryLoadWebContent();
        }

        private void TryLoadWebContent()
        {
            try
            {
                LoadWebContent();
            }
            catch (Exception exception)
            {
                ShowException("Web content initialization failed", exception);
            }
        }

        private void ShowException(string title, Exception exception)
        {
            var details = exception.ToString();
            if (details.Length > 4000)
            {
                details = details[..4000] + "\n... (details truncated)";
            }

            Content = new ScrollView
            {
                Content = new Label
                {
                    Text = $"{title}\n\n{details}",
                    Padding = 24,
                    VerticalOptions = LayoutOptions.Start
                }
            };

            MainThread.BeginInvokeOnMainThread(async () =>
            {
                try
                {
                    await DisplayAlert(title, details, "OK");
                }
                catch
                {
                }
            });
        }

        private void LoadWebContent()
        {
            if (Connectivity.NetworkAccess == NetworkAccess.Internet)
            {
                MyWebView.Source = currentUrl;
            }
            else
            {
                var htmlSource = new HtmlWebViewSource
                {
                    Html = @"
                    <html>
                    <head>
                        <meta name='viewport' content='width=device-width, initial-scale=1.0'>
                        <script>
                            document.addEventListener('DOMContentLoaded', function() {
                                document.getElementById('status').innerText = 'Offline Mode';
                            });
                        </script>
                    </head>

                    <body style='font-family:sans-serif; text-align:center; padding:20px;'>
                        <h1 style='color: #2c4964;'>Indian Academy of Pediatrics Intensive Care Chapter</h1>
                        <h2 id='status'>Checking...</h2>
                        <p>You are currently offline. Please check your internet connection.</p>
                    </body>
                    </html>"
                };
                MyWebView.Source = htmlSource;
            }
        }

        private void OnBackClicked(object sender, EventArgs e)
        {
            if (MyWebView.CanGoBack)
                MyWebView.GoBack();
        }

        private void OnForwardClicked(object sender, EventArgs e)
        {
            if (MyWebView.CanGoForward)
                MyWebView.GoForward();
        }

        private void OnReloadClicked(object sender, EventArgs e)
        {
            TryLoadWebContent();
        }

        private void OnRefresh(object sender, EventArgs e)
        {
            try
            {
                TryLoadWebContent();
            }
            finally
            {
                RefreshControl.IsRefreshing = false;
            }
        }

        private void OnWebViewNavigated(object sender, WebNavigatedEventArgs e)
        {
            // Optional: update currentUrl if you want to preserve navigation
            if (e.Result == WebNavigationResult.Success && e.Url != null)
            {
                currentUrl = e.Url;
            }
        }

        //private async void OnWebViewNavigating(object sender, WebNavigatingEventArgs e)
        //{
        //    var url = e.Url;

        //    // Example: allow your own domain to load internally
        //    if (!url.Contains("piccindia.com"))
        //    {
        //        e.Cancel = true; // stop loading in WebView

        //        // open externally in default browser
        //        await Launcher.Default.OpenAsync(url);
        //    }
        //}

        private async void OnWebViewNavigating(object sender, WebNavigatingEventArgs e)
        {
            var url = e.Url;

            if (string.IsNullOrWhiteSpace(url))
            {
                return;
            }

            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
            {
                return;
            }

            if (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)
            {
                return;
            }

            // Example: allow your own domain to load internally
            if (!uri.Host.Contains("piccindia.com", StringComparison.OrdinalIgnoreCase))
            {
                e.Cancel = true; // stop loading in WebView

                // Ensure Launcher runs on main UI thread
                await MainThread.InvokeOnMainThreadAsync(async () =>
                {
                    try
                    {
                        await Launcher.Default.OpenAsync(uri);
                    }
                    catch (Exception ex)
                    {
                        await DisplayAlert("Error", $"Could not open link: {ex.Message}", "OK");
                    }
                });
            }
        }


    }
}
