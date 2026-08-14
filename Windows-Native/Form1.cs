using System;
using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Diagnostics;

namespace CloudflareCachePurge
{
    public class Form1 : Form
    {
        // Config Controls
        private Label lblHeader, lblDomain, lblZoneId, lblToken;
        private TextBox txtDomain, txtZoneId, txtApiToken;
        private CheckBox chkShowToken;
        private AnimatedButton btnSaveConfig, btnCancelConfig;

        // Run Controls
        private Label lblProjectHeader, lblUrl;
        private ComboBox cmbProjects;
        private AnimatedButton btnAddProject, btnDeleteProject;
        
        private TextBox txtUrl;
        private AnimatedButton btnCheckCache, btnPurgeCache, btnPurgeEverything, btnClear, btnOpenBrowser;
        
        // Output Controls
        private Label lblOutputHeader;
        private ProgressBar progressBar;
        private TextBox txtOutput;

        private List<CloudflareConfig> savedConfigs = new List<CloudflareConfig>();
        private CloudflareConfig currentConfig = null;

        private Timer fadeTimer;

        public Form1()
        {
            // Initial Fade setup
            this.Opacity = 0;
            fadeTimer = new Timer();
            fadeTimer.Interval = 10;
            fadeTimer.Tick += FadeTimer_Tick;

            InitializeComponent();
            LoadSavedConfigs();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            fadeTimer.Start();
        }

        private void FadeTimer_Tick(object sender, EventArgs e)
        {
            if (this.Opacity < 1.0)
            {
                this.Opacity += 0.05;
            }
            else
            {
                fadeTimer.Stop();
            }
        }

        private void InitializeComponent()
        {
            this.Text = "Cloudflare Cache Purge Utility";
            try { this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
            this.Size = new Size(620, 750);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(250, 250, 250);
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular);

            int currentY = 20;
            int labelOffsetX = 25;
            int controlWidth = 550;

            // ---- CONFIG SECTION ----
            lblHeader = new Label() { Text = "Add New Configuration", Location = new Point(labelOffsetX, currentY), AutoSize = true, Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold), ForeColor = Color.FromArgb(29, 53, 87) };
            this.Controls.Add(lblHeader);
            currentY += 35;

            lblDomain = new Label() { Text = "Domain (e.g. example.com):", Location = new Point(labelOffsetX, currentY), AutoSize = true };
            this.Controls.Add(lblDomain);
            currentY += 25;
            txtDomain = new TextBox() { Location = new Point(labelOffsetX, currentY), Width = controlWidth, BorderStyle = BorderStyle.FixedSingle };
            this.Controls.Add(txtDomain);
            currentY += 35;

            lblZoneId = new Label() { Text = "Zone ID:", Location = new Point(labelOffsetX, currentY), AutoSize = true };
            this.Controls.Add(lblZoneId);
            currentY += 25;
            txtZoneId = new TextBox() { Location = new Point(labelOffsetX, currentY), Width = controlWidth, BorderStyle = BorderStyle.FixedSingle };
            this.Controls.Add(txtZoneId);
            currentY += 35;

            lblToken = new Label() { Text = "API Token:", Location = new Point(labelOffsetX, currentY), AutoSize = true };
            this.Controls.Add(lblToken);
            currentY += 25;
            txtApiToken = new TextBox() { Location = new Point(labelOffsetX, currentY), Width = controlWidth, UseSystemPasswordChar = true, BorderStyle = BorderStyle.FixedSingle };
            this.Controls.Add(txtApiToken);
            currentY += 30;
            chkShowToken = new CheckBox() { Text = "Show Token", Location = new Point(labelOffsetX, currentY), AutoSize = true, Font = new Font("Segoe UI", 9F) };
            chkShowToken.CheckedChanged += (s, e) => { txtApiToken.UseSystemPasswordChar = !chkShowToken.Checked; };
            this.Controls.Add(chkShowToken);
            currentY += 40;

            btnSaveConfig = new AnimatedButton() { Text = "Save Configuration", Location = new Point(labelOffsetX, currentY), Size = new Size(160, 35) };
            btnSaveConfig.Click += OnSaveConfig;
            this.Controls.Add(btnSaveConfig);
            
            btnCancelConfig = new AnimatedButton() { Text = "Cancel", Location = new Point(btnSaveConfig.Right + 10, currentY), Size = new Size(100, 35) };
            btnCancelConfig.Click += (s, e) => { SetMode(configMode: false); };
            this.Controls.Add(btnCancelConfig);


            // ---- RUN SECTION (Simplified Mode) ----
            int runY = 20;

            lblProjectHeader = new Label() { Text = "Select Domain:", Location = new Point(labelOffsetX, runY), AutoSize = true, Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold), ForeColor = Color.FromArgb(29, 53, 87) };
            this.Controls.Add(lblProjectHeader);
            runY += 35;

            cmbProjects = new ComboBox() { Location = new Point(labelOffsetX, runY), Width = 370, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };
            cmbProjects.SelectedIndexChanged += OnProjectSelectionChanged;
            this.Controls.Add(cmbProjects);

            btnAddProject = new AnimatedButton() { Text = "+ Add", Location = new Point(cmbProjects.Right + 10, runY - 3), Size = new Size(55, 30) };
            btnAddProject.Click += (s, e) => { 
                txtDomain.Clear(); txtZoneId.Clear(); txtApiToken.Clear();
                SetMode(configMode: true); 
            };
            this.Controls.Add(btnAddProject);

            btnDeleteProject = new AnimatedButton() { Text = "Del", Location = new Point(btnAddProject.Right + 10, runY - 3), Size = new Size(45, 30) };
            btnDeleteProject.Click += OnDeleteProject;
            this.Controls.Add(btnDeleteProject);

            runY += 45;

            lblUrl = new Label() { Text = "URL to Purge:", Location = new Point(labelOffsetX, runY), AutoSize = true, Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold) };
            this.Controls.Add(lblUrl);
            runY += 30;
            
            txtUrl = new TextBox() { Location = new Point(labelOffsetX, runY), Width = controlWidth, BorderStyle = BorderStyle.FixedSingle };
            txtUrl.Enter += (s, e) => { txtUrl.BackColor = Color.FromArgb(255, 250, 240); };
            txtUrl.Leave += (s, e) => { txtUrl.BackColor = Color.White; };
            this.Controls.Add(txtUrl);
            runY += 40;

            // Buttons row 1
            btnCheckCache = new AnimatedButton() { Text = "Get Cache Header", Location = new Point(labelOffsetX, runY), Size = new Size(140, 35) };
            btnCheckCache.Click += async (s, e) => await OnCheckCache();
            this.Controls.Add(btnCheckCache);

            btnPurgeCache = new AnimatedButton() { Text = "Purge Single URL", Location = new Point(btnCheckCache.Right + 10, runY), Size = new Size(140, 35) };
            btnPurgeCache.Click += async (s, e) => await OnPurgeCache();
            this.Controls.Add(btnPurgeCache);

            btnOpenBrowser = new AnimatedButton() { Text = "Open in Browser", Location = new Point(btnPurgeCache.Right + 10, runY), Size = new Size(130, 35) };
            btnOpenBrowser.Click += OnOpenBrowser;
            this.Controls.Add(btnOpenBrowser);
            
            btnClear = new AnimatedButton() { Text = "Clear Status", Location = new Point(btnOpenBrowser.Right + 10, runY), Size = new Size(110, 35) };
            btnClear.Click += OnClear;
            this.Controls.Add(btnClear);

            runY += 45;

            // Buttons row 2 (Danger zone)
            btnPurgeEverything = new AnimatedButton() { Text = "Purge Entire Domain", Location = new Point(labelOffsetX, runY), Size = new Size(controlWidth, 35) };
            btnPurgeEverything.Click += async (s, e) => await OnPurgeEverything();
            this.Controls.Add(btnPurgeEverything);


            // Loader
            progressBar = new ProgressBar() { Location = new Point(labelOffsetX, 290), Width = controlWidth, Height = 4, Style = ProgressBarStyle.Marquee, Visible = false, MarqueeAnimationSpeed = 30 };
            this.Controls.Add(progressBar);
            
            // Output Window
            lblOutputHeader = new Label() { Text = "Status & Results", Location = new Point(labelOffsetX, 300), AutoSize = true, Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold), ForeColor = Color.FromArgb(29, 53, 87) };
            this.Controls.Add(lblOutputHeader);
            
            txtOutput = new TextBox() { Location = new Point(labelOffsetX, 330), Width = controlWidth, Height = 350, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, Font = new Font("Consolas", 10F), BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            this.Controls.Add(txtOutput);
            
            SetMode(configMode: true);
        }

        private void SetMode(bool configMode)
        {
            if (!configMode && savedConfigs.Count == 0)
            {
                configMode = true;
            }

            // Config visibility
            lblHeader.Visible = configMode;
            lblDomain.Visible = configMode;
            txtDomain.Visible = configMode;
            lblZoneId.Visible = configMode;
            txtZoneId.Visible = configMode;
            lblToken.Visible = configMode;
            txtApiToken.Visible = configMode;
            chkShowToken.Visible = configMode;
            btnSaveConfig.Visible = configMode;
            btnCancelConfig.Visible = configMode && savedConfigs.Count > 0;

            // Run visibility
            lblProjectHeader.Visible = !configMode;
            cmbProjects.Visible = !configMode;
            btnAddProject.Visible = !configMode;
            btnDeleteProject.Visible = !configMode;
            lblUrl.Visible = !configMode;
            txtUrl.Visible = !configMode;
            btnCheckCache.Visible = !configMode;
            btnPurgeCache.Visible = !configMode;
            btnPurgeEverything.Visible = !configMode;
            btnOpenBrowser.Visible = !configMode;
            btnClear.Visible = !configMode;

            int outputYStart = configMode ? 390 : 300;
            int outputHeight = configMode ? 290 : 370;
            int loaderYStart = configMode ? 380 : 290;
            
            // Animate output window slide slightly
            lblOutputHeader.Location = new Point(25, outputYStart);
            txtOutput.Location = new Point(25, outputYStart + 30);
            progressBar.Location = new Point(25, loaderYStart);
            txtOutput.Height = outputHeight;
        }

        private void LoadSavedConfigs()
        {
            savedConfigs = ConfigManager.LoadConfigs();
            UpdateProjectDropdown();

            if (savedConfigs.Count > 0)
            {
                SetMode(configMode: false);
                Log("INFO: Loaded securely stored Configurations from desktop DPAPI cache.");
            }
            else
            {
                SetMode(configMode: true);
            }
        }

        private void UpdateProjectDropdown()
        {
            cmbProjects.Items.Clear();
            foreach (var cfg in savedConfigs)
            {
                cmbProjects.Items.Add(cfg.Domain);
            }
            if (cmbProjects.Items.Count > 0)
            {
                cmbProjects.SelectedIndex = 0;
            }
            else
            {
                currentConfig = null;
            }
        }

        private void OnProjectSelectionChanged(object sender, EventArgs e)
        {
            if (cmbProjects.SelectedIndex >= 0 && cmbProjects.SelectedIndex < savedConfigs.Count)
            {
                currentConfig = savedConfigs[cmbProjects.SelectedIndex];
            }
        }

        private void OnSaveConfig(object sender, EventArgs e)
        {
            var newConfig = new CloudflareConfig
            {
                Domain = txtDomain.Text.Trim(),
                ZoneId = txtZoneId.Text.Trim(),
                ApiToken = txtApiToken.Text.Trim()
            };

            if (!newConfig.IsValid())
            {
                MessageBox.Show("Please fill out all configuration fields (Domain, Zone ID, and Token).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int existingIndex = savedConfigs.FindIndex(c => c.Domain.Equals(newConfig.Domain, StringComparison.OrdinalIgnoreCase));
            if (existingIndex >= 0)
            {
                savedConfigs[existingIndex] = newConfig;
                Log(string.Format("INFO: Configuration for {0} updated.", newConfig.Domain), clear: true);
            }
            else
            {
                savedConfigs.Add(newConfig);
                Log(string.Format("INFO: Configuration for {0} added.", newConfig.Domain), clear: true);
            }

            ConfigManager.SaveConfigs(savedConfigs);
            UpdateProjectDropdown();
            
            cmbProjects.SelectedIndex = savedConfigs.FindIndex(c => c.Domain.Equals(newConfig.Domain, StringComparison.OrdinalIgnoreCase));
            SetMode(configMode: false);
        }

        private void OnDeleteProject(object sender, EventArgs e)
        {
            if (currentConfig == null) return;

            if (MessageBox.Show(string.Format("Are you sure you want to delete the configuration for '{0}'?", currentConfig.Domain), "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                savedConfigs.Remove(currentConfig);
                ConfigManager.SaveConfigs(savedConfigs);
                UpdateProjectDropdown();

                if (savedConfigs.Count == 0)
                {
                    Log("INFO: All configurations deleted.", clear: true);
                    SetMode(configMode: true);
                }
                else
                {
                    Log(string.Format("INFO: Configuration for '{0}' deleted.", currentConfig.Domain), clear: true);
                }
            }
        }

        private void Log(string message, bool clear = false)
        {
            if (clear) txtOutput.Clear();
            txtOutput.AppendText(message + Environment.NewLine);
        }

        private void OnClear(object sender, EventArgs e)
        {
            txtUrl.Clear();
            txtOutput.Clear();
        }

        private void SetButtonsEnabled(bool enabled)
        {
            btnCheckCache.Enabled = enabled;
            btnPurgeCache.Enabled = enabled;
            btnPurgeEverything.Enabled = enabled;
            btnOpenBrowser.Enabled = enabled;
            btnClear.Enabled = enabled;
            btnAddProject.Enabled = enabled;
            btnDeleteProject.Enabled = enabled;
            cmbProjects.Enabled = enabled;
            progressBar.Visible = !enabled; // Show loading bar when disabled
        }

        private async Task OnCheckCache()
        {
            string url = txtUrl.Text.Trim();
            if (string.IsNullOrEmpty(url))
            {
                MessageBox.Show("Please enter a URL.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            SetButtonsEnabled(false);
            Log("CHECKING CACHE...", clear: true);

            var result = await CloudflareApi.CheckCacheAsync(url);
            
            Log("CACHE STATUS\n", clear: true);
            if (result.Success)
            {
                Log(string.Format("HTTP Status:      {0}", result.StatusCode));
                if (result.Headers.Count > 0)
                {
                    foreach(var kvp in result.Headers)
                    {
                        Log(string.Format("{0,-17} {1}", kvp.Key, kvp.Value));
                    }
                }
                else
                {
                    Log("No Cloudflare cache headers found in response.");
                }
            }
            else
            {
                Log("✗ CHECK FAILED\n");
                Log(string.Format("Error: {0}", result.ErrorMessage));
            }

            SetButtonsEnabled(true);
        }

        private async Task OnPurgeCache()
        {
            if (currentConfig == null || !currentConfig.IsValid())
            {
                MessageBox.Show("No active configuration selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string url = txtUrl.Text.Trim();
            if (string.IsNullOrEmpty(url))
            {
                MessageBox.Show("Please enter a URL.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show(string.Format("Are you sure you want to purge this URL on domain {0}?\n\n{1}", currentConfig.Domain, url), "Confirm Purge", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            SetButtonsEnabled(false);
            Log("PURGING SINGLE URL...", clear: true);

            var result = await CloudflareApi.PurgeCacheAsync(currentConfig.ZoneId, currentConfig.ApiToken, url);

            if (result.Success)
            {
                Log("✓ PURGE ACCEPTED\n", clear: true);
                Log(string.Format("HTTP Status: {0}", result.StatusCode));
                Log("Cloudflare Success: true");
                Log(string.Format("Purge Request ID: {0}\n", result.RequestId));

                Log("POST-PURGE CACHE OBSERVATION (waiting 2s...)");
                
                await Task.Delay(2000); // 2 second delay
                
                var checkResult = await CloudflareApi.CheckCacheAsync(url);
                Log("\nPOST-PURGE CACHE OBSERVATION\n");
                
                if (checkResult.Success)
                {
                    Log(string.Format("HTTP Status: {0}", checkResult.StatusCode));
                    foreach(var kvp in checkResult.Headers)
                        Log(string.Format("{0}: {1}", kvp.Key, kvp.Value));
                }
                else
                {
                    Log("✗ POST-PURGE CHECK FAILED");
                    Log(string.Format("Error: {0}", checkResult.ErrorMessage));
                }
            }
            else
            {
                Log("✗ PURGE FAILED\n", clear: true);
                Log(string.Format("HTTP Status: {0}\n", result.StatusCode));
                if (!string.IsNullOrEmpty(result.RetryAfter)) Log(string.Format("Retry-After: {0}", result.RetryAfter));
                Log("Cloudflare Error:");
                if (!string.IsNullOrEmpty(result.ErrorCode)) Log(result.ErrorCode);
                if (!string.IsNullOrEmpty(result.ErrorMessage)) Log(result.ErrorMessage);
            }

            SetButtonsEnabled(true);
        }

        private async Task OnPurgeEverything()
        {
            if (currentConfig == null || !currentConfig.IsValid())
            {
                MessageBox.Show("No active configuration selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult res = MessageBox.Show(string.Format("WARNING!\n\nYou are about to purge the ENTIRE cache for the domain:\n{0}\n\nThis may result in a massive spike in traffic to your origin server.\n\nAre you absolutely sure?", currentConfig.Domain), "Confirm Purge Everything", MessageBoxButtons.YesNo, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button2);
            if (res != DialogResult.Yes)
                return;

            SetButtonsEnabled(false);
            Log("PURGING ENTIRE DOMAIN...", clear: true);

            var result = await CloudflareApi.PurgeEverythingAsync(currentConfig.ZoneId, currentConfig.ApiToken);

            if (result.Success)
            {
                Log("✓ PURGE EVERYTHING ACCEPTED\n", clear: true);
                Log(string.Format("HTTP Status: {0}", result.StatusCode));
                Log("Cloudflare Success: true");
                Log(string.Format("Purge Request ID: {0}\n", result.RequestId));
                Log("Note: It may take a few seconds for the purge to propagate globally.");
            }
            else
            {
                Log("✗ PURGE EVERYTHING FAILED\n", clear: true);
                Log(string.Format("HTTP Status: {0}\n", result.StatusCode));
                if (!string.IsNullOrEmpty(result.RetryAfter)) Log(string.Format("Retry-After: {0}", result.RetryAfter));
                Log("Cloudflare Error:");
                if (!string.IsNullOrEmpty(result.ErrorCode)) Log(result.ErrorCode);
                if (!string.IsNullOrEmpty(result.ErrorMessage)) Log(result.ErrorMessage);
            }

            SetButtonsEnabled(true);
        }

        private void OnOpenBrowser(object sender, EventArgs e)
        {
            string url = txtUrl.Text.Trim();
            if (string.IsNullOrEmpty(url))
            {
                MessageBox.Show("Please enter a URL first.", "Missing URL", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!url.StartsWith("http://") && !url.StartsWith("https://"))
            {
                url = "http://" + url;
            }

            try
            {
                Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to open browser: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
