/*
 * Copyright (C) 2013 Colin Mackie.
 * This software is distributed under the terms of the GNU General Public License.
 *
 * This program is free software: you can redistribute it and/or modify
 * it under the terms of the GNU General Public License as published by
 * the Free Software Foundation, either version 3 of the License, or
 * (at your option) any later version.
 *
 * This program is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
 * GNU General Public License for more details.
 *
 * You should have received a copy of the GNU General Public License
 * along with this program.  If not, see <http://www.gnu.org/licenses/>.
 */

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Security;
using System.Security.Cryptography;
using System.Windows.Forms;
using System.Xml;

namespace WinAuth
{
	/// <summary>
	/// General error report form
	/// </summary>
	public partial class DiagnosticForm : WinAuth.ResourceForm
	{
		/// <summary>
		/// Current Winauth config settings
		/// </summary>
		public WinAuthConfig Config { get; set; }

		/// <summary>
		/// Winauth config file
		/// </summary>
		public string ConfigFileContents { get; set; }

		/// <summary>
		/// Exception that caused the error report
		/// </summary>
		public Exception ErrorException { get; set; }

		/// <summary>
		/// Create the  Form
		/// </summary>
		public DiagnosticForm()
		{
			InitializeComponent();
		}

		/// <summary>
		/// Load the error report form
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void ErrorReportForm_Load(object sender, EventArgs e)
		{
			// build data and keep it local; nothing is encrypted for or sent to anyone
			try
			{
				dataText.Text = WinAuthHelper.BuildDiagnostics(this.Config, ErrorException, ConfigFileContents);
			}
			catch (Exception ex)
			{
				dataText.Text = string.Format("{0}\n\n{1}", ex.Message, new System.Diagnostics.StackTrace(ex).ToString());
			}
		}


	}
}
