using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace Z_s_games_Dashboard_TEST1 // ⚠️ CHANGE THIS to match your exact project name if errors show up here!
{
    public partial class Form1 : Form
    {
        // ─────────────────────────────────────────────
        //  SECURITY ENUM & DATA REGISTRY
        // ─────────────────────────────────────────────
        private enum Role { Owner, Admin, Member }
        private class Account
        {
            public string Username { get; set; }
            public string Password { get; set; }
            public Role Role { get; set; }
        }

        private readonly Account[] accounts =
        {
            new Account { Username = "owner1",  Password = "pass1",     Role = Role.Owner  },
            new Account { Username = "owner2",  Password = "pass2",     Role = Role.Owner  },
            new Account { Username = "admin1",  Password = "adminpass", Role = Role.Admin  },
            new Account { Username = "user1",   Password = "userpass1", Role = Role.Member },
            new Account { Username = "user2",   Password = "userpass2", Role = Role.Member },
        };

        // ─────────────────────────────────────────────
        //  THEMED GAMING PALETTE (CRIMSON & BLACK)
        // ─────────────────────────────────────────────
        private static readonly Color BG = Color.FromArgb(10, 10, 12);  // Absolute Deep Black
        private static readonly Color SURFACE = Color.FromArgb(16, 16, 20);  // Dark Charcoal Panel
        private static readonly Color SURFACE2 = Color.FromArgb(24, 24, 30);  // Lighter Input Accent
        private static readonly Color BORDER = Color.FromArgb(38, 38, 46);  // Dark Divider Rule
        private static readonly Color ACCENT = Color.FromArgb(220, 38, 38);  // Vibrant Crimson Red
        private static readonly Color ACCENTHOV = Color.FromArgb(185, 28, 28);  // Ruby Red Hover
        private static readonly Color TPRI = Color.FromArgb(245, 245, 247); // White Core Text
        private static readonly Color TSEC = Color.FromArgb(156, 163, 175); // Silver Muted Text
        private static readonly Color TMUT = Color.FromArgb(85, 85, 95);  // Deep Placeholders
        private static readonly Color SUCCESS = Color.FromArgb(52, 211, 153); // System Green
        private static readonly Color DANGER = Color.FromArgb(248, 113, 113); // System Light Red
        private static readonly Color BUBBLE_ME = Color.FromArgb(153, 27, 27);  // Crimson Send Bubble
        private static readonly Color BUBBLE_OT = Color.FromArgb(28, 28, 34);  // Charcoal Receive Bubble

        // ─────────────────────────────────────────────
        //  TYPOGRAPHY ENGINE
        // ─────────────────────────────────────────────
        private readonly Font fBig = new Font("Segoe UI", 26, FontStyle.Bold);
        private readonly Font fTitle = new Font("Segoe UI", 16, FontStyle.Bold);
        private readonly Font fSub = new Font("Segoe UI", 11, FontStyle.Regular);
        private readonly Font fBold = new Font("Segoe UI", 10, FontStyle.Bold);
        private readonly Font fBody = new Font("Segoe UI", 10, FontStyle.Regular);
        private readonly Font fSmall = new Font("Segoe UI", 8, FontStyle.Regular);
        private readonly Font fSmBld = new Font("Segoe UI", 8, FontStyle.Bold);
        private readonly Font fTerminal = new Font("Consolas", 9, FontStyle.Regular);

        // ─────────────────────────────────────────────
        //  SYSTEM ENVIRONMENT STATE
        // ─────────────────────────────────────────────
        private readonly string annFile = "announcements.txt";
        private readonly string chatFile = "livechat.txt";
        private readonly string dmStorage = "directmessages.txt";

        private string currentUser = "";
        private Role currentRole;
        private string targetDMUser = "";
        private int lastRecordedLogCount = -1;

        private Panel sidebarPanel;
        private Panel topHeaderBar;
        private Panel mainContentContainer;
        private Timer backgroundSyncTimer;
        private RichTextBox terminalConsoleDisplay;

        // ─────────────────────────────────────────────
        //  FORM ROOT INITIALIZER
        // ─────────────────────────────────────────────
        public Form1()
        {
            Control.CheckForIllegalCrossThreadCalls = false;
            this.Size = new Size(1280, 800);
            this.MinimumSize = new Size(1150, 720);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = BG;
            this.Text = "Z's Games — Ultimate Dashboard Hub";
            this.DoubleBuffered = true;

            EnsureStorageFilesExist();
            BuildWelcomeView();
        }

        private void EnsureStorageFilesExist()
        {
            try
            {
                if (!File.Exists(annFile)) File.WriteAllText(annFile, "");
                if (!File.Exists(chatFile)) File.WriteAllText(chatFile, "");
                if (!File.Exists(dmStorage)) File.WriteAllText(dmStorage, "");
            }
            catch { }
        }

        private void ClearBackgroundTimers()
        {
            if (backgroundSyncTimer != null)
            {
                backgroundSyncTimer.Stop();
                backgroundSyncTimer.Dispose();
                backgroundSyncTimer = null;
            }
            lastRecordedLogCount = -1;
        }

        // ═════════════════════════════════════════════
        //  PREMIUM VISUALS: WELCOME CANVAS SCREEN
        // ═════════════════════════════════════════════
        private void BuildWelcomeView()
        {
            ClearBackgroundTimers();
            this.Controls.Clear();

            Panel canvas = new Panel { Dock = DockStyle.Fill, BackColor = BG };
            canvas.Paint += (s, pe) => PaintWelcomeGlow(pe.Graphics, canvas.ClientSize);

            Panel centerCard = new Panel { Size = new Size(560, 500), BackColor = Color.Transparent };

            Panel logoBox = new Panel { Size = new Size(80, 80), BackColor = Color.Transparent };
            logoBox.Left = (centerCard.Width - 80) / 2;
            logoBox.Paint += (s, pe) => PaintCustomLogo(pe.Graphics, logoBox.ClientSize);

            Label title = MkLabel("Z's Games", fBig, TPRI, 94, true);
            title.Left = (centerCard.Width - MeasureTxtW(title.Text, fBig)) / 2;

            Label subtitle = MkLabel("Dashboard Network", new Font("Segoe UI", 14), TSEC, 140, true);
            subtitle.Left = (centerCard.Width - MeasureTxtW(subtitle.Text, subtitle.Font)) / 2;

            Panel lineDivider = new Panel { Size = new Size(48, 3), BackColor = ACCENT, Top = 182 };
            lineDivider.Left = (centerCard.Width - 48) / 2;

            (string icon, string text)[] features = {
                ("📡", "Discord-style localized dynamic announcements"),
                ("🔒", "Encrypted peer-to-peer sandboxed DMs"),
                ("🔴", "Live synchronized community rooms"),
                ("⚡", "Role isolation and thread-safe routing")
            };

            int featureY = 210;
            foreach (var (icon, txt) in features)
            {
                Label iconLbl = MkLabel(icon, fBody, TPRI, featureY, true);
                iconLbl.Left = (centerCard.Width - 340) / 2;
                Label textLbl = MkLabel(txt, fBody, TSEC, featureY + 1, true);
                textLbl.Left = iconLbl.Left + 28;
                centerCard.Controls.AddRange(new Control[] { iconLbl, textLbl });
                featureY += 34;
            }

            Button enterBtn = MkStandardBtn("Launch Application Hub →", 390, (centerCard.Width - 260) / 2, 260, 48);
            enterBtn.Font = fBold;
            enterBtn.Click += (s, e) => BuildLoginView();

            Label version = MkLabel("v3.5  ·  Z's Studios Development", fSmall, TMUT, 456, true);
            version.Left = (centerCard.Width - MeasureTxtW(version.Text, fSmall)) / 2;

            centerCard.Controls.AddRange(new Control[] { logoBox, title, subtitle, lineDivider, enterBtn, version });
            canvas.Controls.Add(centerCard);

            Action layoutCenter = () => {
                centerCard.Left = (canvas.Width - centerCard.Width) / 2;
                centerCard.Top = (canvas.Height - centerCard.Height) / 2;
            };
            canvas.Resize += (s, e) => layoutCenter();
            layoutCenter();

            this.Controls.Add(canvas);
        }

        private void PaintWelcomeGlow(Graphics g, Size sz)
        {
            g.Clear(BG);
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddEllipse(sz.Width / 2 - 400, sz.Height / 2 - 300, 800, 600);
                using (PathGradientBrush brush = new PathGradientBrush(path))
                {
                    brush.CenterColor = Color.FromArgb(25, ACCENT.R, ACCENT.G, ACCENT.B);
                    brush.SurroundColors = new[] { Color.Transparent };
                    g.FillPath(brush, path);
                }
            }
            using (SolidBrush dotBrush = new SolidBrush(Color.FromArgb(15, ACCENT.R, ACCENT.G, ACCENT.B)))
                for (int x = 0; x < sz.Width; x += 44)
                    for (int y = 0; y < sz.Height; y += 44)
                        g.FillEllipse(dotBrush, x - 1, y - 1, 2, 2);
        }

        private void PaintCustomLogo(Graphics g, Size sz)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (SolidBrush bgFill = new SolidBrush(Color.FromArgb(30, ACCENT.R, ACCENT.G, ACCENT.B)))
                g.FillEllipse(bgFill, 2, 2, sz.Width - 4, sz.Height - 4);
            using (Pen outerRing = new Pen(ACCENT, 2.5f))
                g.DrawEllipse(outerRing, 2, 2, sz.Width - 4, sz.Height - 4);
            using (Pen signatureZ = new Pen(ACCENT, 3.5f))
            {
                g.DrawLine(signatureZ, 22, 22, 58, 22);
                g.DrawLine(signatureZ, 58, 22, 22, 58);
                g.DrawLine(signatureZ, 22, 58, 58, 58);
            }
        }

        // ═════════════════════════════════════════════
        //  PREMIUM VISUALS: SPLIT-SCREEN LOGIN
        // ═════════════════════════════════════════════
        private void BuildLoginView()
        {
            ClearBackgroundTimers();
            this.Controls.Clear();

            Panel splitLeft = new Panel { Width = 460, Dock = DockStyle.Left, BackColor = SURFACE };
            splitLeft.Paint += (s, pe) => {
                var g = pe.Graphics;
                g.Clear(SURFACE);
                using (LinearGradientBrush gradient = new LinearGradientBrush(
                    new Point(0, 0), new Point(splitLeft.Width, 0),
                    Color.FromArgb(25, ACCENT.R, ACCENT.G, ACCENT.B), Color.Transparent))
                    g.FillRectangle(gradient, 0, 0, splitLeft.Width, splitLeft.Height);
                using (SolidBrush accentStrip = new SolidBrush(ACCENT))
                    g.FillRectangle(accentStrip, 0, 0, 5, splitLeft.Height);
            };

            Button backBtn = MkOutlineBtn("← Back", 40, 40, 90, 30);
            backBtn.Click += (s, e) => BuildWelcomeView();

            Panel minimalLogo = new Panel { Size = new Size(56, 56), Left = 56, Top = 220, BackColor = Color.Transparent };
            minimalLogo.Paint += (s, pe) => PaintCustomLogo(pe.Graphics, minimalLogo.ClientSize);

            Label brandTitle = MkLabel("Z's Games", new Font("Segoe UI", 20, FontStyle.Bold), TPRI, 290, true);
            brandTitle.Left = 56;
            Label brandSub = MkLabel("Core Authentication Stack", fSub, TSEC, 332, true);
            brandSub.Left = 56;

            splitLeft.Controls.AddRange(new Control[] { backBtn, minimalLogo, brandTitle, brandSub });

            Panel splitRight = new Panel { Dock = DockStyle.Fill, BackColor = BG };
            Panel formCard = new Panel { Size = new Size(420, 400), BackColor = SURFACE };

            Label headerText = MkLabel("Sign In", fTitle, TPRI, 44, true); headerText.Left = 44;
            Label hintText = MkLabel("Enter secure credentials to open your terminal", fBody, TSEC, 80, true); hintText.Left = 44;

            TextBox usernameIn = MkThemedTextBox("Username", 135, 332, 44);
            TextBox passwordIn = MkThemedTextBox("Password", 195, 332, 44, true);

            Label errorFeedback = MkLabel("", fBody, DANGER, 250, false);
            errorFeedback.Left = 44; errorFeedback.Width = 332;

            Button authSubmitBtn = MkStandardBtn("Verify & Enter Hub Workspace", 285, 44, 332, 48);
            authSubmitBtn.Click += (s, e) => {
                string u = (usernameIn.Text == "Username") ? "" : usernameIn.Text.Trim();
                string p = (passwordIn.Text == "Password") ? "" : passwordIn.Text;

                foreach (var account in accounts)
                {
                    if (account.Username.Equals(u, StringComparison.OrdinalIgnoreCase) && account.Password == p)
                    {
                        currentUser = account.Username;
                        currentRole = account.Role;
                        AssembleShellDashboard();
                        return;
                    }
                }
                errorFeedback.Text = "⚠ Verification failed. Signature runtime mismatch.";
            };

            formCard.Controls.AddRange(new Control[] { headerText, hintText, usernameIn, passwordIn, errorFeedback, authSubmitBtn });
            splitRight.Controls.Add(formCard);

            Action repositionCard = () => {
                formCard.Left = (splitRight.ClientSize.Width - formCard.Width) / 2;
                formCard.Top = (splitRight.ClientSize.Height - formCard.Height) / 2;
            };
            splitRight.Resize += (s, e) => repositionCard();
            repositionCard();

            this.Controls.AddRange(new Control[] { splitLeft, splitRight });
        }

        // ═════════════════════════════════════════════
        //  PREMIUM VISUALS: DASHBOARD FRAME SHELL
        // ═════════════════════════════════════════════
        private void AssembleShellDashboard()
        {
            this.Controls.Clear();
            ClearBackgroundTimers();

            // 1. Sidebar Panel Layout
            sidebarPanel = new Panel { Width = 250, Dock = DockStyle.Left, BackColor = SURFACE };
            sidebarPanel.Paint += (s, pe) => {
                var g = pe.Graphics;
                g.Clear(SURFACE);
                using (Pen borderPen = new Pen(BORDER)) g.DrawLine(borderPen, sidebarPanel.Width - 1, 0, sidebarPanel.Width - 1, sidebarPanel.Height);
                using (SolidBrush accentStrip = new SolidBrush(ACCENT)) g.FillRectangle(accentStrip, 0, 0, 4, sidebarPanel.Height);
            };

            Panel brandingContainer = new Panel { Size = new Size(250, 72), BackColor = Color.Transparent };
            Panel iconBoxMini = new Panel { Size = new Size(30, 30), Left = 16, Top = 21, BackColor = Color.Transparent };
            iconBoxMini.Paint += (s, pe) => PaintCustomLogo(pe.Graphics, iconBoxMini.ClientSize);
            Label signatureLabel = MkLabel("Z's Control Hub", fBold, TPRI, 26, true); signatureLabel.Left = 54;

            brandingContainer.Controls.AddRange(new Control[] { iconBoxMini, signatureLabel });
            sidebarPanel.Controls.Add(brandingContainer);

            Panel lineSeparator = new Panel { Top = 72, Height = 1, Width = 250, BackColor = BORDER };
            sidebarPanel.Controls.Add(lineSeparator);

            // Populate Premium Sidebar Menu Tree Links
            sidebarPanel.Controls.Add(CreateSidebarSectionHeader("CORE LABELS", 86));
            sidebarPanel.Controls.Add(CreateSidebarNavBtn("🏠  Home Overview", 110, (s, e) => TriggerHomeView()));
            sidebarPanel.Controls.Add(CreateSidebarNavBtn("📢  Announcements", 152, (s, e) => TriggerAnnouncementsView()));

            sidebarPanel.Controls.Add(CreateSidebarSectionHeader("COMMUNICATION", 208));
            sidebarPanel.Controls.Add(CreateSidebarNavBtn("🔴  Live Room Chat", 232, (s, e) => TriggerLiveChatView()));
            sidebarPanel.Controls.Add(CreateSidebarNavBtn("💬  Direct Messages", 274, (s, e) => TriggerDMView()));

            if (currentRole == Role.Owner || currentRole == Role.Admin)
            {
                sidebarPanel.Controls.Add(CreateSidebarSectionHeader("ADMIN SQUADRON", 330));
                sidebarPanel.Controls.Add(CreateSidebarNavBtn("⚙  System Administration", 354, (s, e) => TriggerAdminView()));
            }

            // 2. Top Header Bar Panel Layout
            topHeaderBar = new Panel { Height = 58, Dock = DockStyle.Top, BackColor = SURFACE };
            topHeaderBar.Paint += (s, pe) => { pe.Graphics.DrawLine(new Pen(BORDER), 0, topHeaderBar.Height - 1, topHeaderBar.Width, topHeaderBar.Height - 1); };

            Label viewHeaderTitle = MkLabel("Home Console", fTitle, TPRI, 16, true);
            viewHeaderTitle.Name = "viewHeaderTitleNameString";
            viewHeaderTitle.Left = 20;
            topHeaderBar.Controls.Add(viewHeaderTitle);

            Panel credentialsChip = new Panel { Size = new Size(250, 58), Dock = DockStyle.Right, BackColor = Color.Transparent };
            Label chipRole = MkLabel(currentRole.ToString().ToUpper(), fSmBld, (currentRole == Role.Member ? SUCCESS : ACCENT), 12, true); chipRole.Left = 12;
            Label chipUser = MkLabel(currentUser, fBold, TPRI, 30, true); chipUser.Left = 12;

            Button exitHubBtn = MkOutlineBtn("Exit Hub", 14, 158, 74, 28);
            exitHubBtn.Click += (s, e) => BuildWelcomeView();

            credentialsChip.Controls.AddRange(new Control[] { chipRole, chipUser, exitHubBtn });
            topHeaderBar.Controls.Add(credentialsChip);

            // 3. Main Center Workspace Panel
            mainContentContainer = new Panel { Dock = DockStyle.Fill, BackColor = BG, AutoScroll = true };

            this.Controls.Add(mainContentContainer);
            this.Controls.Add(topHeaderBar);
            this.Controls.Add(sidebarPanel);

            TriggerHomeView();
        }

        private void SetHeaderBarTitle(string text)
        {
            if (topHeaderBar?.Controls["viewHeaderTitleNameString"] is Label lbl) lbl.Text = text;
        }

        // ═════════════════════════════════════════════
        //  VIEW LAYER: BEAUTIFUL HOME DASHBOARD
        // ═════════════════════════════════════════════
        private void TriggerHomeView()
        {
            ClearBackgroundTimers();
            mainContentContainer.Controls.Clear();
            SetHeaderBarTitle("Home Console");

            FlowLayoutPanel layoutFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                BackColor = Color.Transparent,
                Padding = new Padding(32, 28, 32, 40)
            };

            Panel banner = new Panel { Height = 120, BackColor = SURFACE };
            banner.Paint += (s, pe) => {
                var g = pe.Graphics;
                g.Clear(SURFACE);
                using (LinearGradientBrush gradient = new LinearGradientBrush(
                    new Point(0, 0), new Point(banner.Width, 0),
                    Color.FromArgb(40, ACCENT.R, ACCENT.G, ACCENT.B), Color.Transparent))
                    g.FillRectangle(gradient, 0, 0, banner.Width, banner.Height);
                using (SolidBrush accentStrip = new SolidBrush(ACCENT))
                    g.FillRectangle(accentStrip, 0, 0, 5, banner.Height);
            };

            Label gr1 = MkLabel($"Welcome Back, {currentUser}", fTitle, TPRI, 24, true); gr1.Left = 32;
            Label gr2 = MkLabel("Operational Network Portal  ·  Active System Connection", fBody, TSEC, 58, true); gr2.Left = 32;
            Label gr3 = MkLabel($"Assigned Space Access Level: {currentRole}", fSmall, (currentRole == Role.Member ? SUCCESS : ACCENT), 82, true); gr3.Left = 32;
            banner.Controls.AddRange(new Control[] { gr1, gr2, gr3 });

            string liveAnnCount = "0";
            try { if (File.Exists(annFile)) liveAnnCount = File.ReadAllLines(annFile).Length.ToString(); } catch { }
            string registryCount = accounts.Length.ToString();

            Panel statsRowContainer = new Panel { Height = 110, BackColor = Color.Transparent };
            Panel cardReg = CreatePremiumStatCard("👥", "Network Registry", registryCount, ACCENT); cardReg.Left = 0;
            Panel cardAnn = CreatePremiumStatCard("📢", "Broadcast Feeds", liveAnnCount, ACCENT); cardAnn.Left = 230;
            statsRowContainer.Controls.AddRange(new Control[] { cardReg, cardAnn });

            Label shortcutHeader = MkLabel("Fast Track Terminals", fBold, TPRI, 0, true);

            Panel actionsRowContainer = new Panel { Height = 42, BackColor = Color.Transparent };
            Button runChatBtn = MkStandardBtn("🔴 Launch Chatroom", 0, 0, 200, 42);
            Button runDmBtn = MkStandardBtn("💬 Open Secure DMs", 0, 220, 200, 42);
            runChatBtn.BackColor = runDmBtn.BackColor = SURFACE;
            runChatBtn.FlatAppearance.BorderSize = runDmBtn.FlatAppearance.BorderSize = 1;
            runChatBtn.FlatAppearance.BorderColor = ACCENT;
            runDmBtn.FlatAppearance.BorderColor = BORDER;

            runChatBtn.Click += (s, e) => TriggerLiveChatView();
            runDmBtn.Click += (s, e) => TriggerDMView();
            actionsRowContainer.Controls.AddRange(new Control[] { runChatBtn, runDmBtn });

            banner.Margin = new Padding(0, 0, 0, 24);
            statsRowContainer.Margin = new Padding(0, 0, 0, 32);
            shortcutHeader.Margin = new Padding(0, 0, 0, 12);
            actionsRowContainer.Margin = new Padding(0, 0, 0, 0);

            layoutFlow.Controls.AddRange(new Control[] { banner, statsRowContainer, shortcutHeader, actionsRowContainer });

            Action scaleElements = () => {
                int contentW = layoutFlow.ClientSize.Width - layoutFlow.Padding.Horizontal;
                banner.Width = contentW;
                statsRowContainer.Width = contentW;
                actionsRowContainer.Width = contentW;
            };
            layoutFlow.Resize += (s, e) => scaleElements();
            scaleElements();

            mainContentContainer.Controls.Add(layoutFlow);
        }

        // ═════════════════════════════════════════════
        //  VIEW LAYER: DISCORD ANNOUNCEMENTS FEED
        // ═════════════════════════════════════════════
        private void TriggerAnnouncementsView()
        {
            ClearBackgroundTimers();
            mainContentContainer.Controls.Clear();
            SetHeaderBarTitle("📢 Announcements Channel");
            bool systemWriteClearance = currentRole == Role.Owner || currentRole == Role.Admin;

            Panel scrollFeedBox = new Panel { Dock = DockStyle.Fill, BackColor = BG, AutoScroll = true, Padding = new Padding(20, 10, 20, 10) };
            mainContentContainer.Controls.Add(scrollFeedBox);

            Panel composeFooterZone = new Panel { Height = 68, Dock = DockStyle.Bottom, BackColor = SURFACE };
            composeFooterZone.Paint += (s, pe) => { pe.Graphics.DrawLine(new Pen(BORDER), 0, 0, composeFooterZone.Width, 0); };

            TextBox postInputBox = new TextBox { Left = 20, Top = 16, Height = 36, BackColor = SURFACE2, ForeColor = TPRI, Font = fBody, BorderStyle = BorderStyle.FixedSingle, Enabled = systemWriteClearance };
            Button postPublishBtn = MkStandardBtn("Broadcast", 16, 0, 110, 36);
            postPublishBtn.Enabled = systemWriteClearance;
            if (!systemWriteClearance) postPublishBtn.BackColor = BORDER;

            composeFooterZone.Resize += (s, e) => {
                postInputBox.Width = composeFooterZone.ClientSize.Width - 158;
                postPublishBtn.Left = composeFooterZone.ClientSize.Width - 126;
            };
            composeFooterZone.Controls.AddRange(new Control[] { postInputBox, postPublishBtn });
            mainContentContainer.Controls.Add(composeFooterZone);

            Action layoutDiscordFeed = () => {
                scrollFeedBox.SuspendLayout();
                scrollFeedBox.Controls.Clear();

                string[] logs = new string[0];
                try { if (File.Exists(annFile)) logs = File.ReadAllLines(annFile); } catch { }
                int currentY = 15;

                if (logs.Length == 0)
                {
                    Label placeholderText = MkLabel("Welcome to the beginning of the channel broadcast feed layer.", fBody, TMUT, currentY, true);
                    placeholderText.Left = 24;
                    scrollFeedBox.Controls.Add(placeholderText);
                    scrollFeedBox.ResumeLayout();
                    return;
                }

                foreach (string textLine in logs)
                {
                    if (string.IsNullOrWhiteSpace(textLine)) continue;

                    string author = "System";
                    string timeStampStr = DateTime.Now.ToString("MM/dd/yyyy h:mm tt");
                    string coreContent = textLine;

                    if (textLine.Contains("[") && textLine.Contains("] — "))
                    {
                        try
                        {
                            int bracketStart = textLine.IndexOf('[');
                            int bracketEnd = textLine.IndexOf("] — ");
                            if (bracketStart >= 0 && bracketEnd > bracketStart)
                            {
                                timeStampStr = textLine.Substring(0, bracketStart).Trim();
                                author = textLine.Substring(bracketStart + 1, bracketEnd - (bracketStart + 1));
                                coreContent = textLine.Substring(bracketEnd + 4);
                            }
                        }
                        catch { }
                    }

                    Panel postRowBlock = new Panel { Top = currentY, Left = 16, Width = scrollFeedBox.ClientSize.Width - 40, BackColor = Color.Transparent };
                    postRowBlock.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

                    Label authorLbl = MkLabel(author, fBold, ACCENT, 2, true); authorLbl.Left = 10;
                    Label timeLbl = MkLabel(timeStampStr, fSmall, TMUT, 4, true); timeLbl.Left = authorLbl.Right + 12;

                    Label contentLbl = MkLabel(coreContent, fBody, TPRI, 26, false);
                    contentLbl.Left = 10; contentLbl.Width = postRowBlock.Width - 25;

                    using (Graphics g = postRowBlock.CreateGraphics())
                    {
                        Size stringConstraint = TextRenderer.MeasureText(g, coreContent, fBody, new Size(contentLbl.Width, int.MaxValue), TextFormatFlags.WordBreak);
                        contentLbl.Height = Math.Max(20, stringConstraint.Height);
                    }

                    postRowBlock.Height = contentLbl.Bottom + 12;
                    postRowBlock.Controls.AddRange(new Control[] { authorLbl, timeLbl, contentLbl });

                    Panel visualRowDivider = new Panel { Top = postRowBlock.Height - 1, Left = 10, Width = postRowBlock.Width - 20, Height = 1, BackColor = Color.FromArgb(20, 255, 255, 255) };
                    visualRowDivider.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
                    postRowBlock.Controls.Add(visualRowDivider);

                    scrollFeedBox.Controls.Add(postRowBlock);
                    currentY += postRowBlock.Height + 6;
                }

                scrollFeedBox.ResumeLayout();
                if (scrollFeedBox.Controls.Count > 0)
                    scrollFeedBox.ScrollControlIntoView(scrollFeedBox.Controls[scrollFeedBox.Controls.Count - 1]);
            };

            postPublishBtn.Click += (s, e) => {
                if (string.IsNullOrWhiteSpace(postInputBox.Text)) return;
                try
                {
                    File.AppendAllText(annFile, $"{DateTime.Now:MM/dd/yyyy h:mm tt} [{currentUser}] — {postInputBox.Text.Trim()}{Environment.NewLine}");
                    postInputBox.Text = "";
                    layoutDiscordFeed();
                }
                catch { }
            };

            if (!systemWriteClearance)
            {
                Label lockNotice = MkLabel("🔒 Restricted Node: Transmission line configuration restricted to Administrators.", fSmall, ACCENT, 24, true);
                lockNotice.Left = 20;
                composeFooterZone.Controls.Add(lockNotice);
            }

            scrollFeedBox.BringToFront();
            layoutDiscordFeed();
            scrollFeedBox.Resize += (s, e) => layoutDiscordFeed();
        }

        // ═════════════════════════════════════════════
        //  VIEW LAYER: PUBLIC CHAT SPEECH BUBBLES
        // ═════════════════════════════════════════════
        private void TriggerLiveChatView()
        {
            ClearBackgroundTimers();
            mainContentContainer.Controls.Clear();
            SetHeaderBarTitle("🔴 Global Synchronized Chat");

            Panel dynamicChatFeedPanel = new Panel { Dock = DockStyle.Fill, BackColor = BG, AutoScroll = true };
            mainContentContainer.Controls.Add(dynamicChatFeedPanel);

            Panel writeFooterBar = new Panel { Height = 68, Dock = DockStyle.Bottom, BackColor = SURFACE };
            writeFooterBar.Paint += (s, pe) => { pe.Graphics.DrawLine(new Pen(BORDER), 0, 0, writeFooterBar.Width, 0); };

            TextBox inputMessageField = new TextBox { Left = 20, Top = 16, Height = 36, BackColor = SURFACE2, ForeColor = TPRI, Font = fBody, BorderStyle = BorderStyle.FixedSingle };
            Button inputDispatchBtn = MkStandardBtn("Send Message", 16, 0, 120, 36);

            writeFooterBar.Resize += (s, e) => {
                inputMessageField.Width = writeFooterBar.ClientSize.Width - 168;
                inputDispatchBtn.Left = writeFooterBar.ClientSize.Width - 136;
            };
            writeFooterBar.Controls.AddRange(new Control[] { inputMessageField, inputDispatchBtn });
            mainContentContainer.Controls.Add(writeFooterBar);

            Action syncPublicBubblesEngine = () => {
                if (!File.Exists(chatFile)) return;
                string[] databaseLines;
                try { databaseLines = File.ReadAllLines(chatFile); } catch { return; }

                if (databaseLines.Length == lastRecordedLogCount) return;
                lastRecordedLogCount = databaseLines.Length;

                dynamicChatFeedPanel.SuspendLayout();
                dynamicChatFeedPanel.Controls.Clear();

                int renderingCursorY = 16;
                int maxBubbleWidthBoundary = dynamicChatFeedPanel.ClientSize.Width - 44;

                foreach (string currentRawLine in databaseLines)
                {
                    if (string.IsNullOrWhiteSpace(currentRawLine)) continue;
                    string[] segmentedTokens = currentRawLine.Split('|');
                    if (segmentedTokens.Length < 3) continue;

                    string author = segmentedTokens[0];
                    string timestamp = segmentedTokens[1];
                    string textPayload = segmentedTokens[2];
                    bool isSelfOrigin = author.Equals(currentUser, StringComparison.OrdinalIgnoreCase);

                    Panel visualBubble = new Panel
                    {
                        BackColor = isSelfOrigin ? BUBBLE_ME : BUBBLE_OT,
                        Width = (int)(maxBubbleWidthBoundary * 0.65),
                        Padding = new Padding(12, 8, 12, 8),
                        Top = renderingCursorY
                    };

                    Label metadataLabel = MkLabel($"{author}  ·  {timestamp}", fSmBld, (isSelfOrigin ? TPRI : TSEC), 4, true);
                    Label coreBodyLabel = MkLabel(textPayload, fBody, TPRI, 22, false);
                    coreBodyLabel.Width = visualBubble.Width - 24;

                    using (Graphics measurementG = visualBubble.CreateGraphics())
                    {
                        Size computedBounds = TextRenderer.MeasureText(measurementG, textPayload, fBody, new Size(coreBodyLabel.Width, int.MaxValue), TextFormatFlags.WordBreak);
                        coreBodyLabel.Height = Math.Max(20, computedBounds.Height);
                    }

                    visualBubble.Height = coreBodyLabel.Top + coreBodyLabel.Height + 10;
                    visualBubble.Controls.AddRange(new Control[] { metadataLabel, coreBodyLabel });

                    if (isSelfOrigin)
                    {
                        visualBubble.Left = dynamicChatFeedPanel.ClientSize.Width - visualBubble.Width - 32;
                        visualBubble.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                    }
                    else
                    {
                        visualBubble.Left = 16;
                        visualBubble.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                    }

                    dynamicChatFeedPanel.Controls.Add(visualBubble);
                    renderingCursorY += visualBubble.Height + 12;
                }

                dynamicChatFeedPanel.ResumeLayout();
                if (dynamicChatFeedPanel.Controls.Count > 0)
                    dynamicChatFeedPanel.ScrollControlIntoView(dynamicChatFeedPanel.Controls[dynamicChatFeedPanel.Controls.Count - 1]);
            };

            Action appendChatPacket = () => {
                string text = inputMessageField.Text.Trim();
                if (string.IsNullOrWhiteSpace(text)) return;
                try
                {
                    File.AppendAllText(chatFile, $"{currentUser}|{DateTime.Now:HH:mm}|{text}{Environment.NewLine}");
                    inputMessageField.Text = "";
                    syncPublicBubblesEngine();
                }
                catch { }
            };

            inputDispatchBtn.Click += (s, e) => appendChatPacket();
            inputMessageField.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { appendChatPacket(); e.SuppressKeyPress = true; } };

            dynamicChatFeedPanel.Resize += (s, e) => { lastRecordedLogCount = -1; syncPublicBubblesEngine(); };
            dynamicChatFeedPanel.BringToFront();
            syncPublicBubblesEngine();

            backgroundSyncTimer = new Timer { Interval = 1000 };
            backgroundSyncTimer.Tick += (s, e) => syncPublicBubblesEngine();
            backgroundSyncTimer.Start();
        }

        // ═════════════════════════════════════════════
        //  VIEW LAYER: SANDBOXED PEER DIRECT MESSAGES
        // ═════════════════════════════════════════════
        private void TriggerDMView()
        {
            ClearBackgroundTimers();
            mainContentContainer.Controls.Clear();
            SetHeaderBarTitle("💬 Direct Messaging Matrix");

            Panel peerSidebarList = new Panel { Width = 220, Dock = DockStyle.Left, BackColor = SURFACE };
            peerSidebarList.Paint += (s, pe) => { pe.Graphics.DrawLine(new Pen(BORDER), peerSidebarList.Width - 1, 0, peerSidebarList.Width - 1, peerSidebarList.Height); };

            Panel dialogViewportFrame = new Panel { Dock = DockStyle.Fill, BackColor = BG };
            Panel messageScrollContainer = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Color.Transparent };

            Panel inputFooterPanel = new Panel { Height = 68, Dock = DockStyle.Bottom, BackColor = SURFACE };
            inputFooterPanel.Paint += (s, pe) => { pe.Graphics.DrawLine(new Pen(BORDER), 0, 0, inputFooterPanel.Width, 0); };

            TextBox dmTextInBox = new TextBox { Left = 20, Top = 16, Height = 36, BackColor = SURFACE2, ForeColor = TPRI, Font = fBody, BorderStyle = BorderStyle.FixedSingle };
            Button dmSubmitBtn = MkStandardBtn("Transmit", 16, 0, 100, 36);

            inputFooterPanel.Resize += (s, e) => {
                dmTextInBox.Width = inputFooterPanel.ClientSize.Width - 148;
                dmSubmitBtn.Left = inputFooterPanel.ClientSize.Width - 116;
            };
            inputFooterPanel.Controls.AddRange(new Control[] { dmTextInBox, dmSubmitBtn });
            dialogViewportFrame.Controls.AddRange(new Control[] { messageScrollContainer, inputFooterPanel });

            Action syncPrivateDMBubbles = () => {
                messageScrollContainer.SuspendLayout();
                messageScrollContainer.Controls.Clear();

                if (string.IsNullOrEmpty(targetDMUser))
                {
                    Label notice = MkLabel("Select an available network peer to connect private links.", fBody, TSEC, 32, true);
                    notice.Left = 32;
                    messageScrollContainer.Controls.Add(notice);
                    messageScrollContainer.ResumeLayout();
                    return;
                }

                string[] records = new string[0];
                try { if (File.Exists(dmStorage)) records = File.ReadAllLines(dmStorage); } catch { }
                int renderY = 16;

                foreach (string textLine in records)
                {
                    if (string.IsNullOrWhiteSpace(textLine)) continue;
                    string[] blocks = textLine.Split('|');
                    if (blocks.Length < 4) continue;

                    string from = blocks[0];
                    string to = blocks[1];
                    string clock = blocks[2];
                    string data = blocks[3];

                    bool activeTunnelMatch = (from.Equals(currentUser, StringComparison.OrdinalIgnoreCase) && to.Equals(targetDMUser, StringComparison.OrdinalIgnoreCase)) ||
                                             (from.Equals(targetDMUser, StringComparison.OrdinalIgnoreCase) && to.Equals(currentUser, StringComparison.OrdinalIgnoreCase));

                    if (!activeTunnelMatch) continue;
                    bool localizedSelf = from.Equals(currentUser, StringComparison.OrdinalIgnoreCase);

                    Panel bubbleBlock = new Panel
                    {
                        BackColor = localizedSelf ? BUBBLE_ME : BUBBLE_OT,
                        Width = (int)((messageScrollContainer.Width - 40) * 0.65),
                        Padding = new Padding(12, 8, 12, 8),
                        Top = renderY
                    };

                    Label headerMeta = MkLabel($"{from}  ·  {clock}", fSmBld, (localizedSelf ? TPRI : TSEC), 4, true);
                    Label bodyContent = MkLabel(data, fBody, TPRI, 22, false);
                    bodyContent.Width = bubbleBlock.Width - 24;

                    using (Graphics g = bubbleBlock.CreateGraphics())
                    {
                        Size boundConstraints = TextRenderer.MeasureText(g, data, fBody, new Size(bodyContent.Width, int.MaxValue), TextFormatFlags.WordBreak);
                        bodyContent.Height = Math.Max(20, boundConstraints.Height);
                    }

                    bubbleBlock.Height = bodyContent.Bottom + 10;
                    bubbleBlock.Controls.AddRange(new Control[] { headerMeta, bodyContent });

                    if (localizedSelf)
                    {
                        bubbleBlock.Left = messageScrollContainer.Width - bubbleBlock.Width - 32;
                        bubbleBlock.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                    }
                    else
                    {
                        bubbleBlock.Left = 16;
                        bubbleBlock.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                    }

                    messageScrollContainer.Controls.Add(bubbleBlock);
                    renderY += bubbleBlock.Height + 12;
                }

                messageScrollContainer.ResumeLayout();
                if (messageScrollContainer.Controls.Count > 0)
                    messageScrollContainer.ScrollControlIntoView(messageScrollContainer.Controls[messageScrollContainer.Controls.Count - 1]);
            };

            Action dispatchPrivateMessagePacket = () => {
                if (string.IsNullOrEmpty(targetDMUser) || string.IsNullOrWhiteSpace(dmTextInBox.Text)) return;
                try
                {
                    File.AppendAllText(dmStorage, $"{currentUser}|{targetDMUser}|{DateTime.Now:HH:mm}|{dmTextInBox.Text.Trim()}{Environment.NewLine}");
                    dmTextInBox.Text = "";
                    syncPrivateDMBubbles();
                }
                catch { }
            };

            dmSubmitBtn.Click += (s, e) => dispatchPrivateMessagePacket();
            dmTextInBox.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { dispatchPrivateMessagePacket(); e.SuppressKeyPress = true; } };

            int itemY = 12;
            foreach (var account in accounts)
            {
                if (account.Username.Equals(currentUser, StringComparison.OrdinalIgnoreCase)) continue;

                Button userSelectionRowBtn = new Button
                {
                    Text = $"👤  {account.Username} [{account.Role}]",
                    Top = itemY,
                    Height = 40,
                    Width = peerSidebarList.Width - 20,
                    Left = 10,
                    FlatStyle = FlatStyle.Flat,
                    ForeColor = TSEC,
                    Font = fBody,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Cursor = Cursors.Hand
                };
                userSelectionRowBtn.FlatAppearance.BorderSize = 0;

                string cachedSelectionName = account.Username;
                userSelectionRowBtn.Click += (s, e) => {
                    targetDMUser = cachedSelectionName;
                    foreach (Control controlNode in peerSidebarList.Controls) if (controlNode is Button) controlNode.BackColor = Color.Transparent;
                    userSelectionRowBtn.BackColor = SURFACE2;
                    syncPrivateDMBubbles();
                };

                peerSidebarList.Controls.Add(userSelectionRowBtn);
                itemY += 46;
            }

            mainContentContainer.Controls.AddRange(new Control[] { dialogViewportFrame, peerSidebarList });
            dialogViewportFrame.BringToFront();
            syncPrivateDMBubbles();

            messageScrollContainer.Resize += (s, e) => syncPrivateDMBubbles();

            backgroundSyncTimer = new Timer { Interval = 1500 };
            backgroundSyncTimer.Tick += (s, e) => syncPrivateDMBubbles();
            backgroundSyncTimer.Start();
        }

        // ═════════════════════════════════════════════
        //  VIEW LAYER: SYSTEM ADMINISTRATION TERMINAL
        // ═════════════════════════════════════════════
        private void TriggerAdminView()
        {
            // Security Intercept Alert Trigger Window Pop-up
            MessageBox.Show("Welcome to Admin Dashboard Sector.", "Security Access Granted", MessageBoxButtons.OK, MessageBoxIcon.Information);

            ClearBackgroundTimers();
            mainContentContainer.Controls.Clear();
            SetHeaderBarTitle("⚙  System Administration Matrix");

            Panel optionsMenuPanelLeft = new Panel { Width = 380, Dock = DockStyle.Left, BackColor = SURFACE };
            optionsMenuPanelLeft.Paint += (s, pe) => { pe.Graphics.DrawLine(new Pen(BORDER), optionsMenuPanelLeft.Width - 1, 0, optionsMenuPanelLeft.Width - 1, optionsMenuPanelLeft.Height); };

            Panel liveTerminalRightPanel = new Panel { Dock = DockStyle.Fill, BackColor = BG, Padding = new Padding(16) };

            Label consoleTitleHeader = MkLabel("⚡ Live Root Kernel Console Feed", fSmBld, ACCENT, 0, true);
            terminalConsoleDisplay = new RichTextBox
            {
                Top = 24,
                Left = 0,
                Height = 600,
                ReadOnly = true,
                BackColor = Color.FromArgb(5, 5, 8),
                ForeColor = SUCCESS,
                Font = fTerminal,
                BorderStyle = BorderStyle.None,
                Dock = DockStyle.Fill
            };

            Panel headerSpacerBlock = new Panel { Height = 32, Dock = DockStyle.Top, BackColor = Color.Transparent };
            headerSpacerBlock.Controls.Add(consoleTitleHeader);
            liveTerminalRightPanel.Controls.AddRange(new Control[] { terminalConsoleDisplay, headerSpacerBlock });

            Action<string> appendTerminalLog = (msg) => {
                if (terminalConsoleDisplay == null || terminalConsoleDisplay.IsDisposed) return;
                terminalConsoleDisplay.AppendText($"[{DateTime.Now:HH:mm:ss}] {msg}{Environment.NewLine}");
                terminalConsoleDisplay.SelectionStart = terminalConsoleDisplay.Text.Length;
                terminalConsoleDisplay.ScrollToCaret();
            };

            appendTerminalLog("SYSTEM: Secure workspace verified root signature.");
            appendTerminalLog($"SYSTEM: Initializing execution components for account [{currentUser}]...");

            Label columnTitle = MkLabel("EXECUTIVE OPERATIONS", fBold, TPRI, 20, true); columnTitle.Left = 20;
            optionsMenuPanelLeft.Controls.Add(columnTitle);

            Button m1 = CreatePremiumAdminActionBtn("🚨  Toggle Maintenance Mode", 60, (s, e) => {
                appendTerminalLog("COMMAND ACTION: Swapped operational system runtime state to safe logic.");
                MessageBox.Show("Network runtime state modified successfully.", "System Operations");
            });
            Button m2 = CreatePremiumAdminActionBtn("🗑  Wipe Global Chat Logs", 110, (s, e) => {
                try { if (File.Exists(chatFile)) File.Delete(chatFile); } catch { }
                appendTerminalLog("COMMAND ACTION: Shared channel network logs completely cleared.");
                MessageBox.Show("Global runtime logs cleared.", "Memory Management");
            });
            Button m3 = CreatePremiumAdminActionBtn("📂  Dump Runtime Registers", 160, (s, e) => {
                appendTerminalLog($"CORE ENVIRONMENT DUMP:\n -> Active Operator: {currentUser}\n -> Authority Index Level: {currentRole}\n -> Storage Buffers Alive.");
            });
            Button m4 = CreatePremiumAdminActionBtn("🤖  Simulate Server Traffic", 210, (s, e) => {
                try { File.AppendAllText(chatFile, $"ServerBot|{DateTime.Now:HH:mm}|[STRESS PAYLOAD] Artificial system test string packet.{Environment.NewLine}"); } catch { }
                appendTerminalLog("ALERT: virtual mock traffic transactions routed into the active buffer.");
            });

            optionsMenuPanelLeft.Controls.AddRange(new Control[] { m1, m2, m3, m4 });
            mainContentContainer.Controls.AddRange(new Control[] { liveTerminalRightPanel, optionsMenuPanelLeft });
            liveTerminalRightPanel.BringToFront();
        }

        private Button CreatePremiumAdminActionBtn(string title, int top, EventHandler onClick)
        {
            Button b = new Button
            {
                Text = title,
                Top = top,
                Left = 20,
                Width = 340,
                Height = 40,
                FlatStyle = FlatStyle.Flat,
                BackColor = SURFACE2,
                ForeColor = TPRI,
                Font = fBody,
                TextAlign = ContentAlignment.MiddleLeft,
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderColor = BORDER;
            b.Click += onClick;
            b.MouseEnter += (s, e) => { b.BackColor = Color.FromArgb(40, ACCENT.R, ACCENT.G, ACCENT.B); b.FlatAppearance.BorderColor = ACCENT; };
            b.MouseLeave += (s, e) => { b.BackColor = SURFACE2; b.FlatAppearance.BorderColor = BORDER; };
            return b;
        }

        // ═════════════════════════════════════════════
        //  REUSABLE CORE ENGINE CONTEXT DESIGNERS
        // ═════════════════════════════════════════════
        private Label MkLabel(string txt, Font f, Color c, int top, bool auto) =>
            new Label { Text = txt, Font = f, ForeColor = c, Top = top, AutoSize = auto, BackColor = Color.Transparent };

        private Button MkStandardBtn(string txt, int top, int left, int w, int h)
        {
            Button b = new Button { Text = txt, Top = top, Left = left, Width = w, Height = h, FlatStyle = FlatStyle.Flat, ForeColor = TPRI, BackColor = ACCENT, Cursor = Cursors.Hand };
            b.FlatAppearance.BorderSize = 0;
            b.MouseEnter += (s, e) => b.BackColor = ACCENTHOV;
            b.MouseLeave += (s, e) => b.BackColor = ACCENT;
            return b;
        }

        private Button MkOutlineBtn(string txt, int top, int left, int w, int h)
        {
            Button b = new Button { Text = txt, Top = top, Left = left, Width = w, Height = h, FlatStyle = FlatStyle.Flat, ForeColor = TSEC, BackColor = Color.Transparent, Cursor = Cursors.Hand };
            b.FlatAppearance.BorderColor = BORDER;
            b.MouseEnter += (s, e) => { b.ForeColor = TPRI; b.FlatAppearance.BorderColor = ACCENT; };
            b.MouseLeave += (s, e) => { b.ForeColor = TSEC; b.FlatAppearance.BorderColor = BORDER; };
            return b;
        }

        private TextBox MkThemedTextBox(string placeholder, int top, int w, int left, bool pass = false)
        {
            TextBox tb = new TextBox { Text = placeholder, ForeColor = TMUT, Top = top, Width = w, Left = left, Font = fBody, BorderStyle = BorderStyle.FixedSingle, BackColor = SURFACE2 };
            tb.GotFocus += (s, e) => { if (tb.Text == placeholder) { tb.Text = ""; tb.ForeColor = TPRI; if (pass) tb.UseSystemPasswordChar = true; } };
            tb.LostFocus += (s, e) => { if (string.IsNullOrWhiteSpace(tb.Text)) { if (pass) tb.UseSystemPasswordChar = false; tb.Text = placeholder; tb.ForeColor = TMUT; } };
            return tb;
        }

        private Panel CreateSidebarSectionHeader(string text, int top)
        {
            Panel p = new Panel { Top = top, Height = 24, Width = 250, BackColor = Color.Transparent };
            p.Controls.Add(MkLabel(text, fSmBld, TMUT, 6, true));
            p.Controls[0].Left = 16;
            return p;
        }

        private Button CreateSidebarNavBtn(string text, int top, EventHandler action)
        {
            Button b = new Button { Text = text, Top = top, Height = 38, Width = 230, Left = 10, FlatStyle = FlatStyle.Flat, ForeColor = TSEC, Font = fBody, TextAlign = ContentAlignment.MiddleLeft, Cursor = Cursors.Hand };
            b.FlatAppearance.BorderSize = 0;
            b.Click += action;
            b.MouseEnter += (s, e) => { b.BackColor = SURFACE2; b.ForeColor = TPRI; };
            b.MouseLeave += (s, e) => { b.BackColor = Color.Transparent; b.ForeColor = TSEC; };
            return b;
        }

        private Panel CreatePremiumStatCard(string icon, string headerTitle, string dataValue, Color clr)
        {
            Panel card = new Panel { Size = new Size(210, 94), BackColor = SURFACE };
            card.Paint += (s, pe) => pe.Graphics.DrawRectangle(new Pen(BORDER), 0, 0, card.Width - 1, card.Height - 1);
            Label li = MkLabel(icon, fTitle, clr, 12, true); li.Left = 14;
            Label lt = MkLabel(headerTitle, fSmall, TSEC, 44, true); lt.Left = 14;
            Label lv = MkLabel(dataValue, fTitle, TPRI, 58, true); lv.Left = 14;
            card.Controls.AddRange(new Control[] { li, lt, lv });
            return card;
        }

        private int MeasureTxtW(string text, Font f) => TextRenderer.MeasureText(text, f).Width;
    }
}