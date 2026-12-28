using ScottPlot;
using ScottPlot.DataSources;
using ScottPlot.Plottables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gyro2.Graph
{
    class ScottScatter : Scatter
    {
        private List<double> _xs = new List<double>();
        private List<double> _ys = new List<double>();

        private ISignalSource _dataSource;
        public string Label { get; set; }
        public Color Color { get; set; }
        public LinePattern LinePattern { get; set; }
        public float LineWidth { get; set; }

        public string Unit { get; set; }

        public ScottScatter() : base(null)
        {
            this.Color = Colors.Red;
            this.LineWidth = 1f;
            this.LinePattern = LinePattern.Solid;
            this.LegendText = "Series";
        }
        public ScottScatter(double[] xs, double[] ys)
            : this()
        {
            if (xs.Length != ys.Length)
                throw new ArgumentException("Разная длина ");

            _xs.AddRange(xs);
            _ys.AddRange(ys);

            UpdateDataSource();
        }

        public void AddPoint(double x, double y)
        {
            _xs.Add(x);
            _ys.Add(y);
            
            //UpdateDataSource();
        }

        public void Clear()
        {
            _xs.Clear();
            _ys.Clear();

            UpdateDataSource();
        }

        public void UpdateDataSource()
        {            
            //base.Data = new ScatterSourceDoubleArray(_xs.ToArray(), _ys.ToArray());
            _xs.Clear();
            _ys.Clear();
        }
    
    
    }
}
