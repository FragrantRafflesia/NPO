// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System.Globalization;
using System.Text.Json;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;

namespace NPO.Pages
{
    public sealed partial class HomePage : Page
    {
        public HomePage()
        {
            InitializeComponent();
        }

        private async void Page_Loaded(object sender, RoutedEventArgs e)
        {
            var statusPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "Godot",
                "app_userdata",
                "NODE Protocol",
                "node_status.json");

            try
            {
                var json = await File.ReadAllTextAsync(statusPath);
                using var document = JsonDocument.Parse(json);

                if (document.RootElement.ValueKind != JsonValueKind.Object)
                {
                    ShowDataUnavailable("The JSON root is not an object.");
                    return;
                }

                if (document.RootElement.TryGetProperty("monitored", out var monitoredValue)
                    && (monitoredValue.ValueKind == JsonValueKind.True || monitoredValue.ValueKind == JsonValueKind.False))
                {
                    var monitored = monitoredValue.GetBoolean();
                    StatusIndicator.Fill = new SolidColorBrush(monitored ? Microsoft.UI.Colors.Red : Microsoft.UI.Colors.Green);
                    StatusText.Text = monitored ? "Monitored" : "Not Monitored";
                    StatusDetails.Text = string.Empty;
                }
                else
                {
                    ShowUnavailable("The 'monitored' value is missing or is not a boolean.");
                }

                if (document.RootElement.TryGetProperty("rig_throttling", out var rigThrottlingValue)
                    && (rigThrottlingValue.ValueKind == JsonValueKind.True || rigThrottlingValue.ValueKind == JsonValueKind.False))
                {
                    var rigThrottling = rigThrottlingValue.GetBoolean();
                    RigThrottlingIndicator.Fill = new SolidColorBrush(rigThrottling ? Microsoft.UI.Colors.Red : Microsoft.UI.Colors.Green);
                    RigThrottlingText.Text = rigThrottling ? "Overheating" : "Temp Nominal";
                    RigThrottlingDetails.Text = string.Empty;
                }
                else
                {
                    ShowRigThrottlingUnavailable("The 'rig_throttling' value is missing or is not a boolean.");
                }

                if (document.RootElement.TryGetProperty("btc_total", out var btcTotalValue)
                    && btcTotalValue.ValueKind == JsonValueKind.Number
                    && btcTotalValue.TryGetDecimal(out var btcTotal))
                {
                    BtcTotalText.Text = $"{btcTotal.ToString("F5", CultureInfo.InvariantCulture)} BTC";
                    BtcTotalDetails.Text = string.Empty;
                }
                else
                {
                    ShowBtcUnavailable("The 'btc_total' value is missing or is not a valid number.");
                }

                if (document.RootElement.TryGetProperty("btc_hot", out var btcHotValue)
                    && btcHotValue.ValueKind == JsonValueKind.Number
                    && btcHotValue.TryGetDecimal(out var btcHot))
                {
                    BtcHotText.Text = $"{btcHot.ToString("F5", CultureInfo.InvariantCulture)} BTC";
                    BtcHotDetails.Text = string.Empty;
                }
                else
                {
                    ShowBtcHotUnavailable("The 'btc_hot' value is missing or is not a valid number.");
                }

                if (document.RootElement.TryGetProperty("btc_cold", out var btcColdValue)
                    && btcColdValue.ValueKind == JsonValueKind.Number
                    && btcColdValue.TryGetDecimal(out var btcCold))
                {
                    BtcColdText.Text = $"{btcCold.ToString("F5", CultureInfo.InvariantCulture)} BTC";
                    BtcColdDetails.Text = string.Empty;
                }
                else
                {
                    ShowBtcColdUnavailable("The 'btc_cold' value is missing or is not a valid number.");
                }

                if (document.RootElement.TryGetProperty("btc_taint", out var btcTaintValue)
                    && btcTaintValue.ValueKind == JsonValueKind.Number
                    && btcTaintValue.TryGetDecimal(out var btcTaint)
                    && document.RootElement.TryGetProperty("btc_total", out var btcTotalForTaintValue)
                    && btcTotalForTaintValue.ValueKind == JsonValueKind.Number
                    && btcTotalForTaintValue.TryGetDecimal(out var btcTotalForTaint)
                    && btcTotalForTaint != 0)
                {
                    var taintPercentage = (double)btcTaint / (double)btcTotalForTaint * 100;
                    BtcTaintText.Text = $"{taintPercentage.ToString("F2", CultureInfo.InvariantCulture)}%";
                    BtcTaintDetails.Text = string.Empty;
                }
                else
                {
                    ShowBtcTaintUnavailable("A valid 'btc_taint' and non-zero 'btc_total' are required to calculate this percentage.");
                }

                if (document.RootElement.TryGetProperty("btc_total", out var btcTotalForUsdValue)
                    && btcTotalForUsdValue.ValueKind == JsonValueKind.Number
                    && btcTotalForUsdValue.TryGetDecimal(out var btcTotalForUsd)
                    && document.RootElement.TryGetProperty("btc_price_usd", out var btcPriceUsdValue)
                    && btcPriceUsdValue.ValueKind == JsonValueKind.Number
                    && btcPriceUsdValue.TryGetDecimal(out var btcPriceUsd))
                {
                    try
                    {
                        var totalUsd = btcTotalForUsd * btcPriceUsd;
                        BtcTotalUsdText.Text = $"${totalUsd.ToString("N2", CultureInfo.InvariantCulture)}";
                        BtcTotalUsdDetails.Text = string.Empty;
                    }
                    catch (OverflowException)
                    {
                        ShowBtcTotalUsdUnavailable("The BTC total value is too large to calculate.");
                    }
                }
                else
                {
                    ShowBtcTotalUsdUnavailable("Valid 'btc_total' and 'btc_price_usd' values are required.");
                }

                if (document.RootElement.TryGetProperty("closest_hops", out var closestHopsValue)
                    && closestHopsValue.ValueKind == JsonValueKind.Number
                    && closestHopsValue.TryGetInt32(out var closestHops))
                {
                    ClosestHopsText.Text = closestHops.ToString(CultureInfo.InvariantCulture);
                    ClosestHopsDetails.Text = string.Empty;
                }
                else
                {
                    ShowClosestHopsUnavailable("The 'closest_hops' value is missing or is not a valid integer.");
                }

                if (document.RootElement.TryGetProperty("heat", out var heatValue)
                    && heatValue.ValueKind == JsonValueKind.Number
                    && heatValue.TryGetDecimal(out var heat))
                {
                    HeatText.Text = heat.ToString(CultureInfo.InvariantCulture);
                    HeatDetails.Text = string.Empty;
                }
                else
                {
                    ShowHeatUnavailable("The 'heat' value is missing or is not a valid number.");
                }

                if (document.RootElement.TryGetProperty("investigations", out var investigationsValue)
                    && investigationsValue.ValueKind == JsonValueKind.Number
                    && investigationsValue.TryGetInt32(out var investigations))
                {
                    InvestigationsText.Text = investigations.ToString(CultureInfo.InvariantCulture);
                    InvestigationsDetails.Text = string.Empty;
                }
                else
                {
                    ShowInvestigationsUnavailable("The 'investigations' value is missing or is not a valid integer.");
                }

                if (document.RootElement.TryGetProperty("trust", out var trustValue)
                    && trustValue.ValueKind == JsonValueKind.Number
                    && trustValue.TryGetInt32(out var trust))
                {
                    TrustText.Text = trust.ToString(CultureInfo.InvariantCulture);
                    TrustDetails.Text = string.Empty;
                }
                else
                {
                    ShowTrustUnavailable("The 'trust' value is missing or is not a valid integer.");
                }

                if (document.RootElement.TryGetProperty("connected_ip", out var connectedIpValue)
                    && connectedIpValue.ValueKind == JsonValueKind.String)
                {
                    var connectedIp = connectedIpValue.GetString();
                    ConnectedIpText.Text = string.IsNullOrWhiteSpace(connectedIp) ? "Disconnected" : connectedIp;
                    ConnectedIpDetails.Text = string.Empty;
                }
                else
                {
                    ShowConnectedIpUnavailable("The 'connected_ip' value is missing or is not a string.");
                }
            }
            catch (IOException exception)
            {
                ShowDataUnavailable($"Unable to read node_status.json: {exception.Message}");
            }
            catch (UnauthorizedAccessException exception)
            {
                ShowDataUnavailable($"Unable to access node_status.json: {exception.Message}");
            }
            catch (JsonException exception)
            {
                ShowDataUnavailable($"node_status.json contains invalid JSON: {exception.Message}");
            }
        }

        private void ShowDataUnavailable(string details)
        {
            ShowUnavailable(details);
            ShowRigThrottlingUnavailable(details);
            ShowBtcUnavailable(details);
            ShowBtcHotUnavailable(details);
            ShowBtcColdUnavailable(details);
            ShowBtcTaintUnavailable(details);
            ShowBtcTotalUsdUnavailable(details);
            ShowHeatUnavailable(details);
            ShowClosestHopsUnavailable(details);
            ShowInvestigationsUnavailable(details);
            ShowTrustUnavailable(details);
            ShowConnectedIpUnavailable(details);
        }

        private void ShowUnavailable(string details)
        {
            StatusIndicator.Fill = new SolidColorBrush(Microsoft.UI.Colors.Gray);
            StatusText.Text = "Status unavailable";
            StatusDetails.Text = details;
        }

        private void ShowRigThrottlingUnavailable(string details)
        {
            RigThrottlingIndicator.Fill = new SolidColorBrush(Microsoft.UI.Colors.Gray);
            RigThrottlingText.Text = "Rig status unavailable";
            RigThrottlingDetails.Text = details;
        }

        private void ShowBtcUnavailable(string details)
        {
            BtcTotalText.Text = "Unavailable";
            BtcTotalDetails.Text = details;
        }

        private void ShowBtcHotUnavailable(string details)
        {
            BtcHotText.Text = "Unavailable";
            BtcHotDetails.Text = details;
        }

        private void ShowBtcColdUnavailable(string details)
        {
            BtcColdText.Text = "Unavailable";
            BtcColdDetails.Text = details;
        }

        private void ShowBtcTaintUnavailable(string details)
        {
            BtcTaintText.Text = "Unavailable";
            BtcTaintDetails.Text = details;
        }

        private void ShowBtcTotalUsdUnavailable(string details)
        {
            BtcTotalUsdText.Text = "Unavailable";
            BtcTotalUsdDetails.Text = details;
        }

        private void ShowHeatUnavailable(string details)
        {
            HeatText.Text = "Unavailable";
            HeatDetails.Text = details;
        }

        private void ShowClosestHopsUnavailable(string details)
        {
            ClosestHopsText.Text = "Unavailable";
            ClosestHopsDetails.Text = details;
        }

        private void ShowInvestigationsUnavailable(string details)
        {
            InvestigationsText.Text = "Unavailable";
            InvestigationsDetails.Text = details;
        }

        private void ShowTrustUnavailable(string details)
        {
            TrustText.Text = "Unavailable";
            TrustDetails.Text = details;
        }

        private void ShowConnectedIpUnavailable(string details)
        {
            ConnectedIpText.Text = "Unavailable";
            ConnectedIpDetails.Text = details;
        }
    }
}
