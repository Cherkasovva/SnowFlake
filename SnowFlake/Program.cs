namespace SnowFlake
{
    using System;
    using System.Drawing;
    using System.Windows.Forms;

    public class SnowflakePatternForm : Form
    // главное окно приложения
    {
        private int figureCount = 10; // количество полигонов (снежинок)
        private int axes = 6; // Число осей симметрии (например, 6 для снежинки)
        private Random rand = new Random();
        private TrackBar trackFigures; // ползунок для изменения количества фигур
        private TrackBar trackAxes; // ползунок для изменения числа осей симметрии

        public SnowflakePatternForm() // конструктор для создания окна
        {
            this.Text = "Снежинка — Симметричные узоры";
            this.Width = 600;
            this.Height = 600;
            this.DoubleBuffered = true;

            trackFigures = new TrackBar
            {
                Minimum = 1,
                Maximum = 20,
                Value = figureCount,
                TickFrequency = 1, // шаг изменения
                Left = 10, // координата слева - х
                Top = 10, // координата сверху - у
                Width = 200
            };
            trackFigures.ValueChanged += (s, e) => { figureCount = trackFigures.Value; Invalidate(); };
            // реагирование на событие изменения значения ползунка

            trackAxes = new TrackBar
            {
                Minimum = 3,
                Maximum = 16,
                Value = axes,
                TickFrequency = 1,
                Left = 10,
                Top = 50,
                Width = 200
            };
            trackAxes.ValueChanged += (s, e) => { axes = trackAxes.Value; Invalidate(); };
            // реагирование на событие изменения значения ползунка

            Controls.Add(trackFigures);
            Controls.Add(trackAxes);
            // добавление ползунков на форму
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e); // вызов базового метода для стандартной отрисовки
            DrawSnowflake(e.Graphics, ClientRectangle);
        }

        private void DrawSnowflake(Graphics g, Rectangle rect)
        {
            g.Clear(Color.White);
            float cx = rect.Width / 2;
            float cy = rect.Height / 2;
            float minDim = Math.Min(rect.Width, rect.Height);
            // определяем меньшую из двух сторон окна,
            // чтобы снежинка не вышла за пределы окна
            float R = ((minDim - 100) / 2f) * 0.9f;

            for (int fig = 0; fig < figureCount; fig++)
            {
                // генерируем два радиуса: один покороче, другой подлиннее
                float r1 = (float)(R * (0.1 + 0.9 * rand.NextDouble()));
                float r2 = (float)(R * (0.1 + 0.9 * rand.NextDouble()));
                int sectors = axes * 2;
                // умножаем на 2, потому что у снежинки чередуются длинные и короткие лучи

                PointF[] points = new PointF[sectors];
                // массив точек для хранения координат вершин многоугольника
                for (int i = 0; i < sectors; i++)
                {
                    double angle = Math.PI * 2 * i / sectors;
                    float radius = (i % 2 == 0) ? r1 : r2;
                    float x = cx + radius * (float)Math.Cos(angle);
                    float y = cy + radius * (float)Math.Sin(angle);
                    points[i] = new PointF(x, y);
                }
                Color color = Color.FromArgb(200, 100 + rand.Next(156), 200 + rand.Next(56), 255);
                using (Pen pen = new Pen(color, 2))
                {
                    g.DrawPolygon(pen, points);

                    // Добавляем линии из центра к вершинам
                    for (int i = 0; i < sectors; i++)
                    {
                        g.DrawLine(pen, new PointF(cx, cy), points[i]);
                    }
                }
            }
        }

        [STAThread]
        public static void Main()
        {
            Application.EnableVisualStyles();
            Application.Run(new SnowflakePatternForm());
        }
    }
}