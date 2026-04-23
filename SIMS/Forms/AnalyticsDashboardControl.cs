using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using SIMS.Helpers;
using SIMS.Models;
using SIMS.Services;

using SIMS.Services.Interfaces;

namespace SIMS.Forms
{
    public class AnalyticsDashboardControl : UserControl
    {
        private IAnalyticsService _analyticsService;
        private AnalyticsData? _data;
        private TableLayoutPanel mainLayout = null!;
        private Panel topSellingPanel = null!;
        private Panel revenueTrendPanel = null!;
        private Panel lowStockPanel = null!;
        private Panel paymentMethodPanel = null!;

        public AnalyticsDashboardControl()
        {
            _analyticsService = new AnalyticsService();
            InitializeComponent();
            LoadAnalyticsData();
        }

        private void InitializeComponent()
        {
            this.mainLayout = new TableLayoutPanel();
            this.SuspendLayout();

            // Main Layout
            this.mainLayout.ColumnCount = 2;
            this.mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.mainLayout.RowCount = 2;
            this.mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            this.mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            this.mainLayout.Dock = DockStyle.Fill;
            this.mainLayout.Padding = new Padding(10);
            this.mainLayout.BackColor = UIHelper.BackgroundColor;

            // Panels
            topSellingPanel = CreateCard("Top-Selling Products (Top 5)");
            revenueTrendPanel = CreateCard("Revenue Trends (Last 7 Days)");
            lowStockPanel = CreateCard("Low-Stock Alerts");
            paymentMethodPanel = CreateCard("Payment Method Breakdown");

            this.mainLayout.Controls.Add(topSellingPanel, 0, 0);
            this.mainLayout.Controls.Add(revenueTrendPanel, 1, 0);
            this.mainLayout.Controls.Add(lowStockPanel, 0, 1);
            this.mainLayout.Controls.Add(paymentMethodPanel, 1, 1);

            this.Controls.Add(this.mainLayout);
            this.Name = "AnalyticsDashboardControl";
            this.Size = new Size(900, 600);
            this.ResumeLayout(false);
        }

        private Panel CreateCard(string title)
        {
            var panel = new Panel();
            panel.Dock = DockStyle.Fill;
            panel.Margin = new Padding(10);
            panel.BackColor = Color.White;
            panel.Padding = new Padding(15);
            
            // Add shadow-like border effect (simulated)
            panel.Paint += (s, e) => {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var pen = new Pen(Color.FromArgb(230, 230, 230), 2))
                {
                    g.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
                }
            };

            var lblTitle = new Label();
            lblTitle.Text = title;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitle.ForeColor = UIHelper.PrimaryColor;
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Height = 35;
            panel.Controls.Add(lblTitle);

            var contentPanel = new Panel();
            contentPanel.Name = "ContentPanel";
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.Padding = new Padding(0, 10, 0, 0);
            panel.Controls.Add(contentPanel);

            return panel;
        }

        public void LoadAnalyticsData()
        {
            _data = _analyticsService.GetDashboardData();
            UpdateUI();
        }

        private void UpdateUI()
        {
            if (_data == null) return;

            PopulateTopSelling();
            PopulateRevenueTrends();
            PopulateLowStock();
            PopulatePaymentBreakdown();
        }

        private void PopulateTopSelling()
        {
            var content = topSellingPanel.Controls.Find("ContentPanel", false).FirstOrDefault();
            if (content == null) return;
            content.Controls.Clear();

            int y = 0;
            int maxQty = _data!.TopSellingProducts.Count > 0 ? _data.TopSellingProducts.Max(p => p.TotalQuantity) : 1;
            if (maxQty == 0) maxQty = 1;

            foreach (var p in _data.TopSellingProducts)
            {
                var row = new Panel { Dock = DockStyle.Top, Height = 45, Padding = new Padding(0, 5, 0, 5) };
                
                var lblName = new Label { Text = p.ProductName, Location = new Point(0, 5), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Regular) };
                var lblQty = new Label { Text = p.TotalQuantity.ToString(), Location = new Point(content.Width - 40, 5), Anchor = AnchorStyles.Top | AnchorStyles.Right, AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
                
                var bar = new Panel { 
                    Location = new Point(0, 25), 
                    Height = 8, 
                    Width = (int)((double)p.TotalQuantity / maxQty * (content.Width - 20)),
                    BackColor = UIHelper.PrimaryColor 
                };
                
                row.Controls.Add(lblName);
                row.Controls.Add(lblQty);
                row.Controls.Add(bar);
                content.Controls.Add(row);
                y += 50;
            }

            if (!_data.TopSellingProducts.Any())
            {
                content.Controls.Add(new Label { Text = "No sales data available.", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter });
            }
        }

        private void PopulateRevenueTrends()
        {
            var content = revenueTrendPanel.Controls.Find("ContentPanel", false).FirstOrDefault();
            if (content == null) return;
            content.Controls.Clear();

            // Custom drawing panel for line graph
            var graphPanel = new Panel { Dock = DockStyle.Fill };
            graphPanel.Paint += (s, e) => {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                
                if (_data?.RevenueTrends == null || !_data.RevenueTrends.Any()) return;

                float padding = 30;
                float width = graphPanel.Width - padding * 2;
                float height = graphPanel.Height - padding * 2;
                decimal maxRev = _data.RevenueTrends.Max(r => r.DailyRevenue);
                if (maxRev == 0) maxRev = 1000;

                var points = new List<PointF>();
                float xStep = width / (_data.RevenueTrends.Count - 1);

                for (int i = 0; i < _data.RevenueTrends.Count; i++)
                {
                    float x = padding + (i * xStep);
                    float ratio = (float)(_data.RevenueTrends[i].DailyRevenue / maxRev);
                    float y = padding + height - (ratio * height);
                    points.Add(new PointF(x, y));
                }

                // Draw Axes
                using (var axisPen = new Pen(Color.LightGray, 1))
                {
                    g.DrawLine(axisPen, padding, padding, padding, padding + height); // Y
                    g.DrawLine(axisPen, padding, padding + height, padding + width, padding + height); // X
                }

                // Draw Area
                if (points.Count > 1)
                {
                    var areaPath = new GraphicsPath();
                    areaPath.AddLine(points[0].X, padding + height, points[0].X, points[0].Y);
                    for (int i = 1; i < points.Count; i++) areaPath.AddLine(points[i - 1], points[i]);
                    areaPath.AddLine(points.Last().X, points.Last().Y, points.Last().X, padding + height);
                    areaPath.CloseFigure();
                    
                    using (var brush = new LinearGradientBrush(new PointF(0, padding), new PointF(0, padding + height), Color.FromArgb(100, UIHelper.PrimaryColor), Color.Transparent))
                    {
                        g.FillPath(brush, areaPath);
                    }
                }

                // Draw Line
                using (var pen = new Pen(UIHelper.PrimaryColor, 3))
                {
                    if (points.Count > 1) g.DrawLines(pen, points.ToArray());
                }

                // Draw Data Points
                foreach (var p in points)
                {
                    g.FillEllipse(Brushes.White, p.X - 4, p.Y - 4, 8, 8);
                    using (var dotPen = new Pen(UIHelper.PrimaryColor, 2))
                    {
                        g.DrawEllipse(dotPen, p.X - 4, p.Y - 4, 8, 8);
                    }
                }

                // Labels
                using (var font = new Font("Segoe UI", 7F))
                {
                    for (int i = 0; i < _data.RevenueTrends.Count; i++)
                    {
                        var text = _data.RevenueTrends[i].Date.ToString("MM/dd");
                        var size = g.MeasureString(text, font);
                        g.DrawString(text, font, Brushes.Gray, points[i].X - size.Width / 2, padding + height + 5);
                    }
                }
            };

            content.Controls.Add(graphPanel);
        }

        private void PopulateLowStock()
        {
            var content = lowStockPanel.Controls.Find("ContentPanel", false).FirstOrDefault();
            if (content == null) return;
            content.Controls.Clear();

            var grid = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, RowHeadersVisible = false };
            UIHelper.StyleGrid(grid);
            grid.DataSource = _data!.LowStockProducts.Select(p => new { p.Name, p.SKU, Stock = p.StockQuantity }).ToList();
            
            if (!_data.LowStockProducts.Any())
            {
                content.Controls.Add(new Label { Text = "All products are well-stocked!", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, ForeColor = Color.Green, Font = new Font("Segoe UI", 10F, FontStyle.Italic) });
            }
            else
            {
                content.Controls.Add(grid);
            }
        }

        private void PopulatePaymentBreakdown()
        {
            var content = paymentMethodPanel.Controls.Find("ContentPanel", false).FirstOrDefault();
            if (content == null) return;
            content.Controls.Clear();

            var piePanel = new Panel { Dock = DockStyle.Fill };
            piePanel.Paint += (s, e) => {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                if (_data?.PaymentMethodBreakdown == null || !_data.PaymentMethodBreakdown.Any()) return;

                int diameter = Math.Min(piePanel.Width, piePanel.Height) - 80;
                var rect = new Rectangle((piePanel.Width - diameter) / 2 - 40, (piePanel.Height - diameter) / 2, diameter, diameter);

                float startAngle = 0;
                var colors = new[] { UIHelper.PrimaryColor, Color.LightSeaGreen, Color.Coral, Color.MediumOrchid, Color.Goldenrod };
                int colorIndex = 0;

                int legendY = 20;
                foreach (var item in _data.PaymentMethodBreakdown)
                {
                    float sweepAngle = (float)(item.Percentage / 100 * 360);
                    var color = colors[colorIndex % colors.Length];
                    
                    using (var brush = new SolidBrush(color))
                    {
                        g.FillPie(brush, rect, startAngle, sweepAngle);
                    }

                    // Legend
                    var legendColorRect = new Rectangle(piePanel.Width - 120, legendY, 15, 15);
                    using (var brush = new SolidBrush(color)) g.FillRectangle(brush, legendColorRect);
                    g.DrawString($"{item.Method} ({item.Percentage:N1}%)", new Font("Segoe UI", 8F), Brushes.Black, piePanel.Width - 100, legendY);

                    startAngle += sweepAngle;
                    colorIndex++;
                    legendY += 25;
                }
            };

            content.Controls.Add(piePanel);
            
            if (_data == null || _data.PaymentMethodBreakdown == null || !_data.PaymentMethodBreakdown.Any())
            {
                content.Controls.Clear();
                content.Controls.Add(new Label { Text = "No payment data available.", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter });
            }
        }
    }
}
