using BatteryCharge.Core;
using System.Globalization;

namespace BatteryCharge.App;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        try
        {
            UiText.SetLanguage(LanguagePreferences.Load(LanguagePreferences.SettingsPath, CultureInfo.CurrentUICulture));
            ApplicationConfiguration.Initialize();

            using var instance = new SingleInstance();
            if (!instance.IsFirst)
            {
                if (instance.CanActivate)
                    instance.ShowWindow.Set();
                else
                    MessageBox.Show(UiText.Get("DifferentInstance"), UiText.Get("AppName"),
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            using var device = new EnergyDevice();
            var controller = new ChargeController(device);
            using var window = new MainForm(controller);
            // Create the handle before listening for activation requests.
            _ = window.Handle;
            var listener = ThreadPool.RegisterWaitForSingleObject(instance.ShowWindow,
                (_, _) => window.RequestShowWindow(), null, Timeout.Infinite, executeOnlyOnce: false);
            try
            {
                Application.Run(window);
            }
            finally
            {
                listener.Unregister(null);
            }
        }
        catch (Exception error)
        {
            MessageBox.Show(error.Message, UiText.Get("AppName"), MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
