/*
 * YOGEME.exe, All-in-one Mission Editor for the X-wing series, XW through XWA
 * Copyright (C) 2007-2027 Michael Gaisser (mjgaisser@gmail.com)
 * Licensed under the MPL v2.0 or later
 * 
 * VERSION: 1.19.2
 * 
 * CHANGELOG
 * v1.19.2, 270101
 * [NEW #148] XWA ability to re-sort on Active Sequence
 * v1.18, 260711
 * [NEW #137] FormScaler implemented
 * v1.3, 170107
 * [NEW] Dialog created [JB]
 */

using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Idmr.Yogeme
{
    public partial class GoalSummaryDialog : Form
    {
        readonly FormScaler _scaler;
		readonly string _displayText;
		readonly string _activeSequenceText;

        public GoalSummaryDialog(string displayText)
        {
            InitializeComponent();
            txtSummary.Text = displayText;
            txtSummary.Select(0, 0);
            _scaler = new FormScaler(this);
        }

        /// <summary>Create the dialog with the ability to re-sort the lines according to ActiveSquence order.</summary>
        public GoalSummaryDialog(string displayText, bool isXwa) : this(displayText)
        {
            if (!isXwa) return;

            _displayText = displayText;
            chkActiveSequence.Visible = true;
            var lines = txtSummary.Lines;
            int start = 0, offset = 0;
            string[] sectionHeaders = new string[] { "GLOBAL PRIMARY", "GLOBAL PREVENT", "GLOBAL SECONDARY", "PRIMARY", "SECONDARY", "BONUS" };
            string[] prefixes = new string[] { "GP", "GV", "GS", "P", "S", "B" };
            bool adding = false;

            List<string> sorted = new List<string>();
            for (int t = 0; t < 10 && start < lines.Length; t++)
            {
                if (!lines[start].StartsWith($"TEAM #{t + 1}:")) continue;

                sorted.Add(lines[start]);
                sorted.Add("");
                start += 2;
                for (int s = 0; s < 8; s++) // active sequence values
                {
                    offset = 0;
                    for (int h = 0; h < 6; h++) // goal sections
                    {
                        if (!lines[start + offset].StartsWith(sectionHeaders[h])) continue;

                        offset++;
                        for (; lines[start + offset] != ""; offset++)
                        {
                            if (adding && lines[start + offset].StartsWith("  "))
                            {
                                if (lines[start + offset].StartsWith("  (")) adding = false;
                                else sorted.Add(lines[start + offset]);
                                continue;
                            }
                            else adding = false;
                            if (s == 0 && lines[start + offset].StartsWith("#") ||
                                (s > 0 && !lines[start + offset].StartsWith("#" + s)) ||
                                lines[start + offset].StartsWith("  ")) continue;

                            sorted.Add($"({prefixes[h]}) {lines[start + offset]}");
                            if (h < 3) adding = true;
                        }
                        offset++;
                    }
                }
                sorted.Add("");
                if (lines[start + offset].StartsWith("Total")) offset += 2;
                sorted.Add(lines[start + offset]);
                start += 1 + offset;
            }
            _activeSequenceText = string.Join("\r\n", sorted.ToArray());
        }

        void cmdClose_Click(object sender, EventArgs e) => Close();

		void chkActiveSequence_CheckedChanged(object sender, EventArgs e) => txtSummary.Text = chkActiveSequence.Checked ? _activeSequenceText : _displayText;
	}
}