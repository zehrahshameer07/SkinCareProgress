using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace SkinCareProgress
{
    public class ProgressForm : Form
    {
        DataGridView table;
        Chart chart;

        Color primary = ColorTranslator.FromHtml("#008080");
        Color secondary = ColorTranslator.FromHtml("#B2D8D8");
        Color surface = ColorTranslator.FromHtml("#F4F7F6");
        Color accent = ColorTranslator.FromHtml("#00A8CC");
        Color textColor = ColorTranslator.FromHtml("#333333");

        public ProgressForm()
        {
            BuildUI();
            LoadData();
            SetupChart();
        }

        void BuildUI()
        {
            this.Text = "Sanalyzer";
            this.Size = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 10);

            // ROOT GRID
            TableLayoutPanel root = new TableLayoutPanel();
            root.Dock = DockStyle.Fill;
            root.ColumnCount = 2;
            root.RowCount = 2;
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 200));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            this.Controls.Add(root);

            // ===== SIDEBAR =====
            Panel sidebar = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = ColorTranslator.FromHtml("#E6F4F4"),
                Padding = new Padding(0, 20, 0, 0)
            };
            root.Controls.Add(sidebar, 0, 0);
            root.SetRowSpan(sidebar, 2);

            Label logo = new Label
            {
                Text = "SANALYZER",
                Font = new Font("Segoe UI Semibold", 15),
                ForeColor = primary,
                AutoSize = true,
                Location = new Point(25, 20)
            };
            sidebar.Controls.Add(logo);

            Panel line = new Panel
            {
                BackColor = secondary,
                Width = 160,
                Height = 1,
                Location = new Point(20, 55)
            };
            sidebar.Controls.Add(line);

            FlowLayoutPanel menu = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Location = new Point(10, 70),
                Size = new Size(180, 400)
            };
            sidebar.Controls.Add(menu);

            menu.Controls.Add(CreateSidebarButton("Dashboard", false));
            menu.Controls.Add(CreateSidebarButton("Scan Skin", false));
            menu.Controls.Add(CreateSidebarButton("Results", false));
            menu.Controls.Add(CreateSidebarButton("Progress", true));
            menu.Controls.Add(CreateSidebarButton("Profile", false));

            // ===== HEADER =====
            Panel header = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = secondary
            };
            root.Controls.Add(header, 1, 0);

            Label title = new Label
            {
                Text = "Skin Health Progress",
                Font = new Font("Segoe UI Semibold", 18),
                ForeColor = textColor,
                AutoSize = true,
                Location = new Point(20, 20)
            };
            header.Controls.Add(title);

            // ===== MAIN GRID =====
            TableLayoutPanel main = new TableLayoutPanel();
            main.Dock = DockStyle.Fill;
            main.ColumnCount = 2;
            main.RowCount = 3;
            main.Padding = new Padding(20);

            main.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70));
            main.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));

            main.RowStyles.Add(new RowStyle(SizeType.Absolute, 100));
            main.RowStyles.Add(new RowStyle(SizeType.Absolute, 200));
            main.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            root.Controls.Add(main, 1, 1);

            // ===== SCORE CARD =====
            Panel scoreCard = CreateCard();
            main.Controls.Add(scoreCard, 0, 0);

            scoreCard.Controls.Add(CreateTitle("Overall Skin Score"));

            Label scoreValue = new Label
            {
                Text = "85  ↑ Improving",
                Font = new Font("Segoe UI Semibold", 22),
                ForeColor = primary,
                Location = new Point(20, 40),
                AutoSize = true
            };
            scoreCard.Controls.Add(scoreValue);

            // ===== TIPS CARD =====
            Panel tipsCard = CreateCard();
            main.Controls.Add(tipsCard, 1, 0);
            main.SetRowSpan(tipsCard, 3);

            tipsCard.Controls.Add(CreateTitle("Daily Skincare Tips"));

            Label tipsText = new Label
            {
                Text =
                "✔ Drink enough water\n\n" +
                "✔ Use sunscreen daily\n\n" +
                "✔ Eat balanced diet\n\n" +
                "✔ Sleep well\n\n" +
                "✔ Cleanse gently",
                Location = new Point(20, 45),
                Size = new Size(220, 300),
                ForeColor = textColor
            };
            tipsCard.Controls.Add(tipsText);

            // ===== TABLE CARD =====
            Panel tableCard = CreateCard();
            main.Controls.Add(tableCard, 0, 1);

            tableCard.Controls.Add(CreateTitle("Scan History"));

            table = new DataGridView
            {
                Dock = DockStyle.Fill,
                Top = 40,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                EnableHeadersVisualStyles = false
            };

            table.ColumnHeadersDefaultCellStyle.BackColor = secondary;
            table.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10);

            table.Columns.Add("Date", "Date");
            table.Columns.Add("SkinType", "Skin Type");
            table.Columns.Add("Score", "Score");

            tableCard.Controls.Add(table);

            // ===== CHART CARD =====
            Panel chartCard = CreateCard();
            main.Controls.Add(chartCard, 0, 2);

            chartCard.Controls.Add(CreateTitle("Skin Score Trend"));

            chart = new Chart { Dock = DockStyle.Fill, Top = 40 };
            chartCard.Controls.Add(chart);
        }

        Panel CreateCard()
        {
            return new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = surface,
                Padding = new Padding(10),
                Margin = new Padding(10),
                BorderStyle = BorderStyle.FixedSingle
            };
        }

        Label CreateTitle(string text)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Segoe UI Semibold", 11),
                ForeColor = textColor,
                Location = new Point(10, 8),
                AutoSize = true
            };
        }

        Control CreateSidebarButton(string text, bool active)
        {
            Panel container = new Panel
            {
                Width = 170,
                Height = 45,
                Margin = new Padding(0, 5, 0, 5)
            };

            Panel indicator = new Panel
            {
                Width = 4,
                Dock = DockStyle.Left,
                BackColor = active ? primary : Color.Transparent
            };

            Button btn = new Button
            {
                Text = text,
                Dock = DockStyle.Fill,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = active ? primary : textColor,
                Font = new Font("Segoe UI", 10),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(15, 0, 0, 0)
            };

            btn.FlatAppearance.BorderSize = 0;

            btn.MouseEnter += (s, e) => btn.BackColor = secondary;
            btn.MouseLeave += (s, e) => btn.BackColor = Color.White;

            container.Controls.Add(btn);
            container.Controls.Add(indicator);

            return container;
        }

        void LoadData()
        {
            table.Rows.Add("12 Feb", "Oily", 68);
            table.Rows.Add("15 Feb", "Oily", 72);
            table.Rows.Add("18 Feb", "Normal", 80);
            table.Rows.Add("22 Feb", "Normal", 85);
        }

        void SetupChart()
        {
            ChartArea area = new ChartArea();
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisY.MajorGrid.LineColor = Color.LightGray;
            chart.ChartAreas.Add(area);

            Series s = new Series
            {
                ChartType = SeriesChartType.Line,
                BorderWidth = 4,
                Color = primary
            };

            s.Points.AddXY("12 Feb", 68);
            s.Points.AddXY("15 Feb", 72);
            s.Points.AddXY("18 Feb", 80);
            s.Points.AddXY("22 Feb", 85);

            chart.Series.Add(s);
        }
    }
}