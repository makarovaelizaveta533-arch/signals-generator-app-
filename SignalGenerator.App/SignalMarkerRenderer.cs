using System;
using System.Collections.Generic;
using ScottPlot;
using ScottPlot.Plottables;

namespace SignalGenerator.App
{
    /// <summary>
    /// Отображает маркеры пересечений на графике ScottPlot и хранит ссылки на созданные объекты.
    /// О пороге ничего не знает: координаты и цвет задаёт вызывающий код.
    /// </summary>
    public sealed class SignalMarkerRenderer
    {
        private const float MarkerSize = 9;

        private readonly Plot plot;
        private readonly List<Marker> markers = new List<Marker>();

        /// <summary>
        /// Создаёт рендерер для указанного графика.
        /// </summary>
        /// <param name="plot">График, на который будут добавляться маркеры.</param>
        /// <exception cref="ArgumentNullException">plot равен null.</exception>
        public SignalMarkerRenderer(Plot plot)
        {
            if (plot == null)
                throw new ArgumentNullException(nameof(plot));

            this.plot = plot;
        }

        /// <summary>
        /// Добавляет маркер в точку (time, value) заданного цвета и запоминает его.
        /// </summary>
        /// <param name="time">Время отсчёта, с (координата X, как у кривых).</param>
        /// <param name="value">Значение сигнала (координата Y).</param>
        /// <param name="color">Цвет маркера.</param>
        public void AddMarker(float time, float value, Color color)
        {
            Marker marker = plot.Add.Marker(
                time, value, MarkerShape.FilledCircle, MarkerSize, color);

            markers.Add(marker);
        }

        /// <summary>
        /// Удаляет с графика только маркеры, добавленные этим рендерером.
        /// Кривые сигналов не затрагиваются.
        /// </summary>
        public void ClearMarkers()
        {
            foreach (Marker marker in markers)
                plot.Remove(marker);

            markers.Clear();
        }
    }
}
