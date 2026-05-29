using System;
using System.Drawing;
using System.Windows.Forms;
using CyberSecurityAwernessBot11.Services;

namespace CyberSecurityAwernessBot11
{
    public partial class MainForm : Form
    {
        // Core Interactive Layout Components
        private RichTextBox rtbDisplay;
        private TextBox txtInput;
        private Button btnSend;
        private Button btnClear;
        private Button btnExport;

        // Structural Layout Containers & Labels
        private Panel pnlLeftSidebar;
        private Panel pnlRightWorkspace;
        private Panel pnlBottomInputArea; // NEW: Keeps the bottom console elements cleanly structurally grouped
        private Label lblHeader;
        private Label lblHelpTopic;
        private Label lblStatusIndicator;
        private Panel pnlDivider;

        private readonly ChatbotService _botService;
        private string _currentTopicContext = "";
        private readonly Func<string, string> _urgentAlertFormatter;

        public MainForm()
        {
            _botService = new ChatbotService();
            _urgentAlertFormatter = (rawText) => $"⚠️ [CRITICAL ALERT]: {rawText.ToUpper()}";

            InitializeComponentLayout();
        }

        private void InitializeComponentLayout()
        {
            // 1. Main Window Form Canvas Properties (1024x768 Desktop Baseline)
            this.Text = "National Cyber Security Awareness Command Center";
            this.Size = new Size(1024, 768);
            this.MinimumSize = new Size(1024, 768);
            this.MaximumSize = new Size(1920, 1080);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(18, 22, 28);
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = true;

            // Handle High-DPI Auto-scaling configurations gracefully
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;

            // 2. LEFT SIDEBAR PANEL: Anchored Top, Bottom, and Left
            pnlLeftSidebar = new Panel
            {
                Size = new Size(320, 705),
                Location = new Point(12, 12),
                BackColor = Color.FromArgb(28, 34, 46),
                BorderStyle = BorderStyle.None,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left
            };

            lblHeader = new Label
            {
                Text = "  _ \n | |__   ___  _ _   \n | '_ \\ / _ \\| __|  \n | |_) | (_) | |_   \n |_.__/ \\___/ \\__|  \n\nNATIONAL CYBER AWARENESS\nCOMMAND CENTER ENGINE",
                Font = new Font("Consolas", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(46, 204, 113),
                BackColor = Color.FromArgb(22, 27, 36),
                Size = new Size(296, 150),
                Location = new Point(12, 12),
                TextAlign = ContentAlignment.MiddleCenter,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            lblStatusIndicator = new Label
            {
                Text = "● CORE ENGINE STATUS: ONLINE\n● PORTAL ACCESS: SECURE\n● NETWORK INTRUSION FILTER: ACTIVE",
                Font = new Font("Segoe UI Semibold", 9, FontStyle.Regular),
                ForeColor = Color.FromArgb(160, 175, 190),
                Size = new Size(296, 70),
                Location = new Point(12, 180),
                TextAlign = ContentAlignment.MiddleLeft,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            lblHelpTopic = new Label
            {
                Text = "💡 SYSTEM FOCUS MODULES:\nType keywords below to parse threat models:\n\n• [password] - Access credential rules\n• [phishing] - Mail vector verification\n• [scam]     - Financial fraud validation\n• [privacy]  - Public asset controls\n• [wifi]     - Open architecture safety\n\n🛠️ LIVE ASSESSMENT SUITE:\n• Type [quiz] to start verification\n• Type [check password] to validate text\n• Type [simulate breach] for triage training",
                Size = new Size(296, 250),
                Location = new Point(12, 265),
                Font = new Font("Consolas", 10, FontStyle.Regular),
                ForeColor = Color.FromArgb(180, 195, 210),
                TextAlign = ContentAlignment.MiddleLeft,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            btnExport = new Button
            {
                Text = "💾 EXPORT SESSION LOGS",
                Size = new Size(296, 40),
                Location = new Point(12, 653),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(230, 126, 34),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            btnExport.FlatAppearance.BorderSize = 0;
            btnExport.Click += BtnExport_Click;

            pnlLeftSidebar.Controls.AddRange(new Control[] { lblHeader, lblStatusIndicator, lblHelpTopic, btnExport });

            // 3. RIGHT MAIN FEED PANEL: Anchored to ALL edges so it stretches seamlessly
            pnlRightWorkspace = new Panel
            {
                Size = new Size(664, 705),
                Location = new Point(344, 12),
                BackColor = Color.FromArgb(24, 28, 36),
                BorderStyle = BorderStyle.None,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            rtbDisplay = new RichTextBox
            {
                Size = new Size(640, 580),
                Location = new Point(12, 12),
                ReadOnly = true,
                BackColor = Color.FromArgb(14, 17, 22),
                ForeColor = Color.FromArgb(240, 240, 240),
                BorderStyle = BorderStyle.None,
                ScrollBars = RichTextBoxScrollBars.Vertical,
                Font = new Font("Segoe UI", 11.5F),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            pnlDivider = new Panel
            {
                Size = new Size(640, 2),
                Location = new Point(12, 605),
                BackColor = Color.FromArgb(46, 204, 113),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            // NEW ADAPTIVE APPROACH: An auto-docking sub-panel specifically for text entry & button flow
            pnlBottomInputArea = new Panel
            {
                Height = 40,
                Location = new Point(12, 617),
                Size = new Size(640, 40),
                BackColor = Color.Transparent,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            btnClear = new Button
            {
                Text = "RESET FEED",
                Size = new Size(110, 34),
                Location = new Point(530, 3), // Docked beautifully inside the container's zero-line offset
                Font = new Font("Segoe UI Semibold", 9.5F),
                BackColor = Color.FromArgb(52, 73, 94),
                ForeColor = Color.FromArgb(220, 225, 230),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Top | AnchorStyles.Right // Sticks strictly to the nested right container edge
            };
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.Click += BtnClear_Click;

            btnSend = new Button
            {
                Text = "SEND CMD",
                Size = new Size(100, 34),
                Location = new Point(425, 3),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.FromArgb(24, 28, 36),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Top | AnchorStyles.Right // Rides alongside the reset button flawlessly
            };
            btnSend.FlatAppearance.BorderSize = 0;
            btnSend.Click += BtnSend_Click;

            txtInput = new TextBox
            {
                Location = new Point(0, 3),
                Size = new Size(420, 34),
                Font = new Font("Segoe UI", 13),
                BackColor = Color.FromArgb(33, 41, 54),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right // Will scale perfectly horizontally without shifting buttons
            };
            txtInput.KeyDown += TxtInput_KeyDown;

            // Wire everything up sequentially
            pnlBottomInputArea.Controls.AddRange(new Control[] { txtInput, btnSend, btnClear });
            pnlRightWorkspace.Controls.AddRange(new Control[] { rtbDisplay, pnlDivider, pnlBottomInputArea });

            // 4. Register containers onto the form surface
            this.Controls.AddRange(new Control[] { pnlLeftSidebar, pnlRightWorkspace });

            // Dynamic layout adjustments triggered on window structural change events
            this.Resize += MainForm_Resize;
        }

        private void MainForm_Resize(object sender, EventArgs e)
        {
            // Dynamically recalculate text box width to ensure it perfectly respects button thresholds during extreme resizing
            int reservedSpaceForButtons = btnSend.Width + btnClear.Width + 25;
            txtInput.Width = pnlBottomInputArea.Width - reservedSpaceForButtons;

            // Adjust button positions relative to container bounds to guarantee zero clipping
            btnSend.Left = txtInput.Right + 5;
            btnClear.Left = btnSend.Right + 5;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            AudioPlayer.PlayGreeting();

            AppendBotMessage("CORE SOFTWARE INFRASTRUCTURE INITIALIZED...");
            AppendBotMessage("Welcome to the National Cyber Security Campaign Hub. Enterprise tracking console is active.");
            AppendBotMessage("To configure your identity mapping profile, please input your full name below:");
        }

        private void BtnSend_Click(object sender, EventArgs e)
        {
            SendMessagePipeline();
        }

        private void TxtInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SendMessagePipeline();
                e.SuppressKeyPress = true;
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            rtbDisplay.Clear();
            _currentTopicContext = "";
            AppendBotMessage("Display outputs refreshed. Ready to receive next threat profile directive.");
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            string exportLogMessage = _botService.ExportSessionReport();
            MessageBox.Show(exportLogMessage, "System Report Utility", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void SendMessagePipeline()
        {
            string userRawText = txtInput.Text;
            if (string.IsNullOrWhiteSpace(userRawText)) return;

            rtbDisplay.SelectionStart = rtbDisplay.TextLength;
            rtbDisplay.SelectionColor = Color.FromArgb(52, 152, 219); // Royal Cyber Blue
            rtbDisplay.AppendText($"👤 You: {userRawText}{Environment.NewLine}");

            txtInput.Clear();

            string response = _botService.ProcessInput(userRawText, ref _currentTopicContext);

            if (userRawText.Contains("stolen") || userRawText.Contains("hacked"))
            {
                response = _urgentAlertFormatter(response);
            }

            AppendBotMessage(response);
            txtInput.Focus();
        }

        private void AppendBotMessage(string message)
        {
            rtbDisplay.SelectionStart = rtbDisplay.TextLength;

            if (message.Contains("SIMULATION STATUS ACTIVE") || message.Contains("INCIDENT ALERT"))
            {
                rtbDisplay.SelectionColor = Color.FromArgb(231, 76, 60); // Critical Red
            }
            else if (message.Contains("SUCCESS!"))
            {
                rtbDisplay.SelectionColor = Color.FromArgb(52, 152, 219); // Cyber Blue
            }
            else if (message.Contains("INITIALIZED") || message.Contains("STATUS"))
            {
                rtbDisplay.SelectionColor = Color.FromArgb(241, 196, 15); // Warn Gold
            }
            else
            {
                rtbDisplay.SelectionColor = Color.FromArgb(46, 204, 113); // Corporate Console Green
            }

            rtbDisplay.AppendText($"🤖 Assistant: {message}{Environment.NewLine}{Environment.NewLine}");
            rtbDisplay.ScrollToCaret();
        }
    }
}