/*

  This Source Code Form is subject to the terms of the Mozilla Public
  License, v. 2.0. If a copy of the MPL was not distributed with this
  file, You can obtain one at http://mozilla.org/MPL/2.0/.

*/

#nullable enable

using System;
using System.Globalization;

namespace OpenHardwareMonitor.GUI.Modern {

  /// <summary>
  /// Temperatures as labels, in the unit chosen in the settings. Everything
  /// is kept and compared in °C; only the shown text changes. Set by
  /// <see cref="UnitManager"/>, read on the UI thread.
  /// </summary>
  internal static class TemperatureText {

    public static bool Fahrenheit { get; set; }

    /// <summary>"°C" or "°F".</summary>
    public static string Unit => Fahrenheit ? "°F" : "°C";

    /// <summary>A temperature, as the number to show.</summary>
    public static double Value(double celsius) => Fahrenheit ? celsius * 1.8 + 32 : celsius;

    /// <summary>A temperature difference, as the number to show.</summary>
    public static double Difference(double celsius) => Fahrenheit ? celsius * 1.8 : celsius;

    /// <summary>"65 °C" or "149 °F".</summary>
    public static string Format(double celsius, string format = "0") =>
      Value(celsius).ToString(format, CultureInfo.CurrentCulture) + " " + Unit;

    /// <summary>"3 °C" or "5 °F" for a difference.</summary>
    public static string FormatDifference(double celsius, string format = "0") =>
      Difference(celsius).ToString(format, CultureInfo.CurrentCulture) + " " + Unit;

    /// <summary>"65°" or "149°", for scales whose unit is clear.</summary>
    public static string Scale(double celsius) =>
      Value(celsius).ToString("0", CultureInfo.CurrentCulture) + "°";
  }
}
