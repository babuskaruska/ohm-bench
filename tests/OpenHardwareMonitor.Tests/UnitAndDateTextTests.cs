/*

  This Source Code Form is subject to the terms of the Mozilla Public
  License, v. 2.0. If a copy of the MPL was not distributed with this
  file, You can obtain one at http://mozilla.org/MPL/2.0/.

  Copyright (C) 2026 Open Hardware Monitor contributors

*/

#nullable enable

using System;
using System.Globalization;
using System.Threading;
using OpenHardwareMonitor.GUI.Modern;
using OpenHardwareMonitor.Hardware.History;
using OpenHardwareMonitor.Hardware.Network;
using OpenHardwareMonitor.Localization;
using Xunit;

namespace OpenHardwareMonitor.Tests {

  /// <summary>Temperatures in the chosen unit, and month names in the chosen language.</summary>
  public class UnitAndDateTextTests {

    private static void With(string culture, bool fahrenheit, Action body) {
      CultureInfo before = Thread.CurrentThread.CurrentCulture;
      try {
        Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo(culture);
        TemperatureText.Fahrenheit = fahrenheit;
        body();
      } finally {
        TemperatureText.Fahrenheit = false;
        Thread.CurrentThread.CurrentCulture = before;
      }
    }

    [Fact]
    public void TemperaturesFollowTheUnitAndTheCulture() {
      With("en-US", false, () => {
        Assert.Equal("65 °C", TemperatureText.Format(65));
        Assert.Equal("3 °C", TemperatureText.FormatDifference(3));
        Assert.Equal("65°", TemperatureText.Scale(65));
      });
      With("et-EE", true, () => {
        Assert.Equal("149 °F", TemperatureText.Format(65));
        Assert.Equal("149,9 °F", TemperatureText.Format(65.5, "0.0"));
        // A difference has no offset: 5 °C of margin is 9 °F, not 41 °F.
        Assert.Equal("9 °F", TemperatureText.FormatDifference(5));
        Assert.Equal("+9 °F", TemperatureText.FormatDifference(5, "+0;−0"));
        Assert.Equal("212°", TemperatureText.Scale(100));
      });
    }

    [Fact]
    public void AnEnglishProgramOnAnEstonianWindowsNamesMonthsInEnglish() {
      With("et-EE", false, () => {
        NetworkUsageReport r = new NetworkUsageReport { CycleDay = 4, CycleStart = new DateTime(2026, 12, 4) };
        using (Translations.Scope(Catalog.English))
          Assert.Equal("Since 4 Dec", r.CycleLabel);
      });
    }

    [Theory]
    [InlineData("de")]
    [InlineData("et")]
    [InlineData("pl")]
    [InlineData("pt-BR")]
    public void TranslatedDatesNameMonthsInThatLanguage(string id) {
      Catalog catalog = Translations.Get(id)!;
      DateTime day = new DateTime(2026, 12, 23, 12, 0, 0, DateTimeKind.Utc);
      With("en-US", false, () => {
        using (Translations.Scope(catalog)) {
          string text = HistoryText.Day(day, day);
          Assert.Contains(day.ToString("MMM", catalog.Culture), text);
          Assert.DoesNotContain("Dec", text);
        }
      });
    }
  }
}
