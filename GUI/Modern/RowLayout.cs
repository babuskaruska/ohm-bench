/*

  This Source Code Form is subject to the terms of the Mozilla Public
  License, v. 2.0. If a copy of the MPL was not distributed with this
  file, You can obtain one at http://mozilla.org/MPL/2.0/.

  Copyright (C) 2026 Open Hardware Monitor contributors

*/

#nullable enable

using System;

namespace OpenHardwareMonitor.GUI.Modern {

  /// <summary>
  /// How a settings row and a choice bar make room for long (translated) texts.
  /// Plain arithmetic, tested without a window.
  /// </summary>
  internal static class RowLayout {

    /// <summary>
    /// Whether the control goes under the text: beside it the title would be
    /// cut short, or the explanation squeezed into a very narrow column.
    /// </summary>
    public static bool Stacked(int rowWidth, int editorWidth, int gap, int titleWidth, bool hasDescription,
      int narrowestDescription) {
      if (editorWidth <= 0)
        return false;
      int beside = rowWidth - editorWidth - gap;
      return beside < titleWidth || hasDescription && beside < narrowestDescription;
    }

    /// <summary>
    /// The space on each side of a choice's label: the usual one, or less when
    /// the bar is narrower than its labels ask for.
    /// </summary>
    public static float ChoicePadding(float usual, float least, float barWidth, float labelsWidth, int count) {
      if (count <= 0 || barWidth <= 0 || labelsWidth + 2 * count * usual <= barWidth + 1)
        return usual;
      return Math.Clamp((barWidth - labelsWidth) / (2 * count), least, usual);
    }
  }
}
