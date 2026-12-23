/*

  This Source Code Form is subject to the terms of the Mozilla Public
  License, v. 2.0. If a copy of the MPL was not distributed with this
  file, You can obtain one at http://mozilla.org/MPL/2.0/.

  Copyright (C) 2026 Open Hardware Monitor contributors

*/

#nullable enable

using System;
using System.Drawing;
using System.Threading;
using OpenHardwareMonitor.GUI.Modern;
using Xunit;

namespace OpenHardwareMonitor.Tests {

  /// <summary>
  /// The crash window of a background error runs on a thread of its own while
  /// the main window may still paint. GDI+ refuses a pen that two threads use
  /// at once ("Object is currently in use elsewhere").
  /// </summary>
  public class PaintCacheTests {

    private static T OnOtherThread<T>(Func<T> get) {
      T result = default!;
      Thread thread = new Thread(() => result = get());
      thread.Start();
      thread.Join();
      return result;
    }

    [Fact]
    public void OneThreadGetsTheSamePenAgain() {
      Assert.Same(PaintCache.Pen(Color.Red, 1.5f), PaintCache.Pen(Color.Red, 1.5f));
      Assert.Same(PaintCache.Brush(Color.Red), PaintCache.Brush(Color.Red));
    }

    [Fact]
    public void TwoThreadsNeverShareAPenOrABrush() {
      Pen pen = PaintCache.Pen(Color.Teal, 1f);
      SolidBrush brush = PaintCache.Brush(Color.Teal);
      Assert.NotSame(pen, OnOtherThread(() => PaintCache.Pen(Color.Teal, 1f)));
      Assert.NotSame(brush, OnOtherThread(() => PaintCache.Brush(Color.Teal)));
    }

    [Fact]
    public void ClearingOnOneThreadLeavesTheOtherItsPens() {
      Pen pen = PaintCache.Pen(Color.Navy, 1f);
      OnOtherThread(() => {
        PaintCache.Pen(Color.Navy, 1f);
        PaintCache.Clear();
        return true;
      });
      Assert.Equal(Color.Navy.ToArgb(), pen.Color.ToArgb());
      Assert.Same(pen, PaintCache.Pen(Color.Navy, 1f));
    }
  }
}
