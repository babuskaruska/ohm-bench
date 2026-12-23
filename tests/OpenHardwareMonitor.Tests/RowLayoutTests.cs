/*

  This Source Code Form is subject to the terms of the Mozilla Public
  License, v. 2.0. If a copy of the MPL was not distributed with this
  file, You can obtain one at http://mozilla.org/MPL/2.0/.

  Copyright (C) 2026 Open Hardware Monitor contributors

*/

#nullable enable

using OpenHardwareMonitor.GUI.Modern;
using Xunit;

namespace OpenHardwareMonitor.Tests {

  /// <summary>
  /// Long translations: in "Before maintenance" the Polish choices covered
  /// the row's title and lost the start of the first one.
  /// </summary>
  public class RowLayoutTests {

    [Theory]
    [InlineData(528, 200, 90, true, false)]  // room for everything
    [InlineData(528, 492, 32, false, true)]  // "Work" beside four choices
    [InlineData(528, 570, 40, false, true)]  // wider than the row
    [InlineData(528, 380, 60, true, true)]   // the explanation would get 124 pixels
    [InlineData(528, 380, 60, false, false)] // no explanation: the title fits
    [InlineData(528, 0, 900, true, false)]   // no control
    public void TheControlGoesUnderATextThatDoesNotFitBesideIt(int row, int editor, int title, bool description,
      bool stacked) {
      Assert.Equal(stacked, RowLayout.Stacked(row, editor, 24, title, description, 130));
    }

    [Fact]
    public void ChoicesMoveCloserOnlyWhenTheBarIsTooNarrow() {
      Assert.Equal(14, RowLayout.ChoicePadding(14, 5, 512, 400, 4));
      Assert.Equal(10, RowLayout.ChoicePadding(14, 5, 480, 400, 4));
      Assert.Equal(5, RowLayout.ChoicePadding(14, 5, 410, 400, 4));
      Assert.Equal(14, RowLayout.ChoicePadding(14, 5, 0, 400, 4));
    }
  }
}
