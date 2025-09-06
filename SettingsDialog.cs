/*
 * This file is part of FRPTray project: a lightweight 
 * Windows tray app for managing FRP (frpc) tunnels
 * 
 * https://github.com/sensboston/FRPTray
 *
 * Copyright (c) 2013-2025 SeNSSoFT
 * SPDX-License-Identifier: MIT
 *
 */

using System;
using System.Drawing;
using System.Windows.Forms;

namespace FRPTray
{
    internal sealed class SettingsDialog : Form
    {
        public SettingsDialog()
        {
            AutoScaleMode = AutoScaleMode.Dpi;

            float dpiScale = 1.0f;
            using (var g = CreateGraphics())
            {
                dpiScale = g.DpiX / 96f;
            }

            int Scale(int value) => (int)(value * dpiScale);

            Text = "Settings";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(Scale(340), Scale(340));
            MaximizeBox = false; MinimizeBox = false; ShowInTaskbar = false;

            var lblLocal = new Label { Text = "Local port (1-65535):", AutoSize = true, Location = new Point(Scale(10), Scale(10)) };
            var txtLocal = new TextBox { Location = new Point(Scale(10), Scale(30)), Width = Scale(300), Text = Properties.Settings.Default.LocalPort ?? "" };

            var lblSubdomain = new Label { Text = "Subdomain (API Key):", AutoSize = true, Location = new Point(Scale(10), Scale(60)) };
            var txtSubdomain = new TextBox { Location = new Point(Scale(10), Scale(80)), Width = Scale(300), Text = Properties.Settings.Default.ApiKey ?? "" };

            var lblServer = new Label { Text = "Server (IP or host):", AutoSize = true, Location = new Point(Scale(10), Scale(110)) };
            var txtServer = new TextBox { Location = new Point(Scale(10), Scale(130)), Width = Scale(300), Text = Properties.Settings.Default.Server ?? "" };

            var lblServerPort = new Label { Text = "Server port:", AutoSize = true, Location = new Point(Scale(10), Scale(160)) };
            var txtServerPort = new TextBox { Location = new Point(Scale(10), Scale(180)), Width = Scale(300), Text = Properties.Settings.Default.ServerPort ?? "" };

            var lblToken = new Label { Text = "Token:", AutoSize = true, Location = new Point(Scale(10), Scale(210)) };
            var txtToken = new TextBox { Location = new Point(Scale(10), Scale(230)), Width = Scale(300), Text = Properties.Settings.Default.Token ?? "" };

            var chkRunStartup = new CheckBox { Text = "Run on Windows startup", AutoSize = true, Location = new Point(Scale(10), Scale(260)), Checked = Properties.Settings.Default.RunOnStartup };
            var chkStartOnRun = new CheckBox { Text = "Start tunnel on run", AutoSize = true, Location = new Point(Scale(10), Scale(283)), Checked = Properties.Settings.Default.StartTunnelOnRun };

            var btnOk = new Button { Text = "OK", DialogResult = DialogResult.OK, Location = new Point(Scale(170), Scale(310)), Size = new Size(Scale(75), Scale(23)) };
            var btnCancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new Point(Scale(250), Scale(310)), Size = new Size(Scale(75), Scale(23)) };

            Controls.AddRange(new Control[]
            {
                lblLocal, txtLocal,
                lblSubdomain, txtSubdomain,
                lblServer, txtServer,
                lblServerPort, txtServerPort,
                lblToken, txtToken,
                chkRunStartup, chkStartOnRun,
                btnOk, btnCancel
            });

            AcceptButton = btnOk;
            CancelButton = btnCancel;

            btnOk.Click += (s, e) =>
            {
                int localPort;
                try
                {
                    var localPortText = (txtLocal.Text ?? "").Trim();
                    if (string.IsNullOrEmpty(localPortText) || !int.TryParse(localPortText, out localPort) || localPort < 1 || localPort > 65535)
                    {
                        MessageBox.Show("Local port must be a valid number between 1 and 65535.");
                        DialogResult = DialogResult.None; return;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    DialogResult = DialogResult.None; return;
                }

                var newServer = (txtServer.Text ?? "").Trim();
                if (string.IsNullOrEmpty(newServer))
                {
                    MessageBox.Show("Server cannot be empty.");
                    DialogResult = DialogResult.None; return;
                }

                var newServerPort = (txtServerPort.Text ?? "").Trim();
                if (string.IsNullOrEmpty(newServerPort))
                {
                    MessageBox.Show("Server port cannot be empty.");
                    DialogResult = DialogResult.None; return;
                }

                var newToken = (txtToken.Text ?? "").Trim();
                if (string.IsNullOrEmpty(newToken))
                {
                    MessageBox.Show("Token cannot be empty.");
                    DialogResult = DialogResult.None; return;
                }

                var newSubdomain = (txtSubdomain.Text ?? "").Trim();
                if (string.IsNullOrEmpty(newSubdomain))
                {
                    MessageBox.Show("Subdomain cannot be empty.");
                    DialogResult = DialogResult.None; return;
                }

                if (newSubdomain.Length < 3)
                {
                    MessageBox.Show("Subdomain must be at least 3 characters long.");
                    DialogResult = DialogResult.None; return;
                }

                // Basic subdomain validation (alphanumeric and hyphens, but not starting/ending with hyphen)
                if (!System.Text.RegularExpressions.Regex.IsMatch(newSubdomain, @"^[a-zA-Z0-9][a-zA-Z0-9\-]*[a-zA-Z0-9]$"))
                {
                    MessageBox.Show("Subdomain must contain only letters, numbers, and hyphens (cannot start or end with hyphen).");
                    DialogResult = DialogResult.None; return;
                }

                Properties.Settings.Default.LocalPort = localPort.ToString();
                Properties.Settings.Default.RemotePort = ""; // No longer used
                Properties.Settings.Default.Server = newServer;
                Properties.Settings.Default.ServerPort = newServerPort;
                Properties.Settings.Default.Token = newToken;
                Properties.Settings.Default.ApiKey = newSubdomain;
                Properties.Settings.Default.RunOnStartup = chkRunStartup.Checked;
                Properties.Settings.Default.StartTunnelOnRun = chkStartOnRun.Checked;
                Properties.Settings.Default.Save();
            };
        }
    }
}
