/*

  This Source Code Form is subject to the terms of the Mozilla Public
  License, v. 2.0. If a copy of the MPL was not distributed with this
  file, You can obtain one at http://mozilla.org/MPL/2.0/.

  Copyright (C) 2026 Open Hardware Monitor contributors

*/

#nullable enable

using System;
using System.Collections.Generic;
using System.Drawing;

namespace OpenHardwareMonitor.GUI.Modern {

  /// <summary>
  /// Shared solid brushes and pens for owner-drawn controls. Readings repaint
  /// every second and animations every frame; creating and disposing GDI+
  /// objects for each fill was most of the allocation in a steady paint.
  /// Each thread has its own set: the crash window of a background error runs
  /// beside the main window, and GDI+ refuses a pen that two threads use at
  /// once. Callers must not dispose or modify what they get.
  /// </summary>
  internal static class PaintCache {

    private const int Limit = 512;
    [ThreadStatic] private static Dictionary<int, SolidBrush>? brushes;
    [ThreadStatic] private static Dictionary<(int, float), Pen>? pens;

    public static SolidBrush Brush(Color color) {
      brushes ??= new Dictionary<int, SolidBrush>();
      int key = color.ToArgb();
      if (!brushes.TryGetValue(key, out SolidBrush? brush)) {
        // Colour cross-fades produce many one-off colours. Dropped entries
        // are not disposed here because a caller may still hold one within
        // the current paint; the finalizer releases them.
        if (brushes.Count >= Limit)
          brushes.Clear();
        brush = new SolidBrush(color);
        brushes[key] = brush;
      }
      return brush;
    }

    public static Pen Pen(Color color, float width) {
      pens ??= new Dictionary<(int, float), Pen>();
      (int, float) key = (color.ToArgb(), width);
      if (!pens.TryGetValue(key, out Pen? pen)) {
        if (pens.Count >= Limit)
          pens.Clear();
        pen = new Pen(color, width);
        pens[key] = pen;
      }
      return pen;
    }

    /// <summary>
    /// Disposes this thread's cached brushes and pens, for when the window has been
    /// hidden a while (MainForm.TrayLight.cs). Call between paints only.
    /// </summary>
    public static void Clear() {
      if (brushes != null) {
        foreach (SolidBrush brush in brushes.Values)
          brush.Dispose();
        brushes.Clear();
      }
      if (pens != null) {
        foreach (Pen pen in pens.Values)
          pen.Dispose();
        pens.Clear();
      }
    }
  }
}
