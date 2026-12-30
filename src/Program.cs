// ================================================================
//  Ujjawal बालमित्र — Windows देसी (Native) ऐप · नमूना v1.0
//  उज्ज्वल बालमित्र · Ujjawal Computer Lab
//  "Giving wings to Balmitra dreams"
//
//  • असली Windows प्रोग्राम (WinForms) — अंदर कोई ब्राउज़र इंजन नहीं
//  • .NET Framework 4.x पर चलता है — Windows 10/11 में पहले से मौजूद,
//    कुछ स्थापित नहीं करना पड़ता
//  • सक्रियण कोड अनिवार्य — कोड डाले बिना ऐप खुलेगा ही नहीं
//  • पूरी तरह offline — कोई इंटरनेट नहीं चाहिए
// ================================================================
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace UjjawalBalmitra
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            if (!ActivationStore.IsActivated())
            {
                Application.Run(new ActivationForm());
                if (!ActivationStore.IsActivated()) return;   // कोड नहीं डाला → बंद
            }
            Application.Run(new MainForm());
        }
    }

    // ----------------------------------------------------------------
    // सक्रियण — कोड जाँच (offline, गुप्त नमक सहित)
    // ----------------------------------------------------------------
    static class Activation
    {
        private const string Alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
        // गुप्त नमक — build के समय गुप्त (secret) से आता है, स्रोत में नहीं लिखा
        private static string Salt { get { return ActivationSalt.VALUE; } }

        public static string Checksum(string part)
        {
            int s = 0;
            string salted = part.ToUpper() + "|" + Salt;
            for (int i = 0; i < salted.Length; i++)
            {
                s += (salted[i] * (i + 3)) % 97;
            }
            var sb = new StringBuilder();
            for (int k = 0; k < 4; k++)
            {
                sb.Append(Alphabet[s % Alphabet.Length]);
                s = (s * 7 + 11) % 997;
            }
            return sb.ToString();
        }

        public static bool IsValid(string code)
        {
            string c = (code ?? "").Trim().ToUpper().Replace(" ", "");
            Match m = Regex.Match(c, "^UJ-([A-Z0-9]{4})-([A-Z0-9]{4})$");
            if (!m.Success) return false;
            return Checksum(m.Groups[1].Value) == m.Groups[2].Value;
        }

        public static string MakeCode(string centreName)
        {
            string raw = Regex.Replace((centreName ?? "UJJAWAL").ToUpper(), "[^A-Z0-9]", "");
            raw = (raw + "XXXX");
            if (raw.Length > 4) raw = raw.Substring(0, 4);
            var sb = new StringBuilder();
            foreach (char ch in raw)
            {
                sb.Append(Alphabet.IndexOf(ch) >= 0 ? ch : Alphabet[ch % Alphabet.Length]);
            }
            string part = sb.ToString();
            return "UJ-" + part + "-" + Checksum(part);
        }
    }

    static class ActivationStore
    {
        private static string Dir
        {
            get
            {
                string d = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "UjjawalBalmitra");
                if (!Directory.Exists(d)) Directory.CreateDirectory(d);
                return d;
            }
        }
        private static string FilePath { get { return Path.Combine(Dir, "activation.txt"); } }

        public static bool IsActivated()
        {
            try { return File.Exists(FilePath) && File.ReadAllText(FilePath).Trim().Length > 0; }
            catch { return false; }
        }
        public static void Save(string code)
        {
            try { File.WriteAllText(FilePath, code); } catch { }
        }
        public static string CurrentCode()
        {
            try { return File.Exists(FilePath) ? File.ReadAllText(FilePath).Trim() : "-"; }
            catch { return "-"; }
        }
    }

    // ----------------------------------------------------------------
    // सक्रियण स्क्रीन
    // ----------------------------------------------------------------
    class ActivationForm : Form
    {
        TextBox codeBox;
        Label msg;
        Button goBtn;

        public ActivationForm()
        {
            Text = "Ujjawal बालमित्र — सक्रियण";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(560, 470);
            BackColor = Color.FromArgb(255, 248, 238);
            Font = new Font("Nirmala UI", 10F);

            var brand = new Label
            {
                Text = "Ujjawal बालमित्र",
                Font = new Font("Nirmala UI", 20F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 58, 138),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(20, 24),
                Size = new Size(520, 44)
            };
            var sub = new Label
            {
                Text = "उज्ज्वल बालमित्र · Ujjawal Computer Lab\nGiving wings to Balmitra dreams",
                Font = new Font("Nirmala UI", 9.5F),
                ForeColor = Color.FromArgb(85, 96, 122),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(20, 66),
                Size = new Size(520, 40)
            };
            var head = new Label
            {
                Text = "सॉफ़्टवेयर सक्रिय करें (Activate)",
                Font = new Font("Nirmala UI", 13F, FontStyle.Bold),
                ForeColor = Color.FromArgb(184, 134, 11),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(20, 116),
                Size = new Size(520, 30)
            };
            var info = new Label
            {
                Text = "यह सॉफ़्टवेयर पूर्णतः ऑफ़लाइन है। चलाने के लिए अपने केंद्र का सक्रियण कोड डालें।",
                Font = new Font("Nirmala UI", 9.5F),
                ForeColor = Color.FromArgb(55, 65, 81),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(40, 152),
                Size = new Size(480, 44)
            };
            var lbl = new Label
            {
                Text = "सक्रियण कोड (Activation Code)",
                Font = new Font("Nirmala UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(55, 65, 81),
                AutoSize = false,
                Location = new Point(60, 206),
                Size = new Size(440, 22)
            };
            codeBox = new TextBox
            {
                Font = new Font("Consolas", 15F, FontStyle.Bold),
                TextAlign = HorizontalAlignment.Center,
                CharacterCasing = CharacterCasing.Upper,
                MaxLength = 13,
                Location = new Point(60, 232),
                Size = new Size(440, 36),
                BorderStyle = BorderStyle.FixedSingle
            };
            goBtn = new Button
            {
                Text = "सक्रिय करें (Activate)",
                Font = new Font("Nirmala UI", 11F, FontStyle.Bold),
                BackColor = Color.FromArgb(255, 138, 61),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(60, 282),
                Size = new Size(440, 46)
            };
            goBtn.FlatAppearance.BorderSize = 0;
            goBtn.Click += (s, e) => DoActivate();

            msg = new Label
            {
                Font = new Font("Nirmala UI", 9.5F),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(60, 336),
                Size = new Size(440, 46)
            };
            var note = new Label
            {
                Text = "कोड कहाँ से मिलेगा? अपने केंद्र व्यवस्थापक / Dr Deepa Shukla से प्राप्त करें।\nएक बार सक्रिय होने के बाद इस कंप्यूटर पर दोबारा नहीं माँगा जाएगा।",
                Font = new Font("Nirmala UI", 8.5F),
                ForeColor = Color.FromArgb(146, 64, 14),
                BackColor = Color.FromArgb(255, 251, 235),
                BorderStyle = BorderStyle.FixedSingle,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(60, 390),
                Size = new Size(440, 56)
            };

            Controls.AddRange(new Control[] { brand, sub, head, info, lbl, codeBox, goBtn, msg, note });
            AcceptButton = goBtn;
            Shown += (s, e) => codeBox.Focus();
        }

        void DoActivate()
        {
            string c = codeBox.Text.Trim();
            if (c.Length == 0)
            {
                Show("कृपया सक्रियण कोड लिखें।", false);
                return;
            }
            if (!Activation.IsValid(c))
            {
                Show("यह कोड सही नहीं है। कृपया अपने केंद्र का सही सक्रियण कोड लिखें (प्रारूप: UJ-XXXX-XXXX)।", false);
                codeBox.Focus(); codeBox.SelectAll();
                return;
            }
            ActivationStore.Save(c.ToUpper());
            Show("सक्रिय हो गया! ऐप खुल रहा है…", true);
            var t = new Timer { Interval = 700 };
            t.Tick += (s, e) => { t.Stop(); Close(); };
            t.Start();
        }

        void Show(string text, bool ok)
        {
            msg.Text = text;
            msg.ForeColor = ok ? Color.FromArgb(22, 101, 52) : Color.FromArgb(153, 27, 27);
        }
    }

    // ----------------------------------------------------------------
    // मुख्य विंडो (नमूना) — असली native Windows प्रोग्राम
    // ----------------------------------------------------------------
    class MainForm : Form
    {
        public MainForm()
        {
            Text = "Ujjawal बालमित्र — हर बच्चे का डिजिटल दोस्त";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1000, 680);
            MinimumSize = new Size(900, 600);
            BackColor = Color.FromArgb(255, 248, 238);
            Font = new Font("Nirmala UI", 10F);

            var panel = new Panel { Dock = DockStyle.Top, Height = 96, BackColor = Color.White };
            var brand = new Label
            {
                Text = "Ujjawal बालमित्र",
                Font = new Font("Nirmala UI", 20F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 58, 138),
                AutoSize = true,
                Location = new Point(28, 18)
            };
            var sub = new Label
            {
                Text = "उज्ज्वल बालमित्र · Ujjawal Computer Lab · Giving wings to Balmitra dreams",
                Font = new Font("Nirmala UI", 9.5F),
                ForeColor = Color.FromArgb(85, 96, 122),
                AutoSize = true,
                Location = new Point(30, 58)
            };
            panel.Controls.Add(brand);
            panel.Controls.Add(sub);

            var ok = new Label
            {
                Text = "✓ सक्रिय · यह असली Windows प्रोग्राम है — अंदर कोई ब्राउज़र इंजन नहीं",
                Font = new Font("Nirmala UI", 10.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(22, 101, 52),
                BackColor = Color.FromArgb(240, 253, 244),
                BorderStyle = BorderStyle.FixedSingle,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Location = new Point(28, 120),
                Size = new Size(944, 44),
                Padding = new Padding(12, 0, 0, 0)
            };

            var info = new Label
            {
                Text = "यह नमूना है। सक्रियण कोड के बिना ऐप नहीं खुलता — और यह किसी भी Windows 10/11 पर\n" +
                       "बिना कुछ स्थापित किए चलता है, क्योंकि .NET Framework पहले से मौजूद होता है।\n\n" +
                       "आपका सक्रियण कोड: " + (ActivationStore.CurrentCode()),
                Font = new Font("Nirmala UI", 10F),
                ForeColor = Color.FromArgb(55, 65, 81),
                AutoSize = false,
                Location = new Point(28, 186),
                Size = new Size(944, 120)
            };

            var modules = new FlowLayoutPanel
            {
                Location = new Point(28, 320),
                Size = new Size(944, 150),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false
            };
            string[] names = { "कंप्यूटर की दुनिया", "मोबाइल मेरा साथी", "डिजिटल सुरक्षा की समझ" };
            Color[] cols = { Color.FromArgb(30, 58, 138), Color.FromArgb(109, 40, 217), Color.FromArgb(21, 128, 61) };
            for (int i = 0; i < 3; i++)
            {
                var card = new Panel
                {
                    Size = new Size(300, 140),
                    BackColor = Color.White,
                    Margin = new Padding(0, 0, 22, 0),
                    BorderStyle = BorderStyle.FixedSingle
                };
                card.Controls.Add(new Label
                {
                    Text = names[i],
                    Font = new Font("Nirmala UI", 12F, FontStyle.Bold),
                    ForeColor = cols[i],
                    AutoSize = false,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Location = new Point(10, 30),
                    Size = new Size(280, 40)
                });
                card.Controls.Add(new Label
                {
                    Text = "नमूना मॉड्यूल कार्ड",
                    Font = new Font("Nirmala UI", 9F),
                    ForeColor = Color.Gray,
                    AutoSize = false,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Location = new Point(10, 80),
                    Size = new Size(280, 30)
                });
                modules.Controls.Add(card);
            }

            Controls.Add(panel);
            Controls.Add(ok);
            Controls.Add(info);
            Controls.Add(modules);
        }
    }
}
