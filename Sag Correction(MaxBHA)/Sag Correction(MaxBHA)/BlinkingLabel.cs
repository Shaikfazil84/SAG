using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace Sag_Correction_MaxBHA
{
    public partial class BlinkingLabel : Label
    {
        System.Windows.Forms.Timer _timer;
        bool _originalVisible;

        public int Interval
        {
            get
            {
                return _timer.Interval;
            }
            set
            {
                _timer.Interval = value;
            }
        }

        public bool Visible
        {
            get
            {
                return base.Visible;
            }
            set
            {
                base.Visible = _originalVisible = value;
            }
        }

        public BlinkingLabel()
        {
            _timer = new System.Windows.Forms.Timer();
            _timer.Interval = 1000;
            _timer.Tick += new EventHandler(timer_Tick);
        }

        void timer_Tick(object sender, EventArgs e)
        {
            if (_originalVisible)
            {
                base.Visible = !base.Visible;
            }
        }

        public void Start()
        {
            _originalVisible = base.Visible;

            _timer.Start();
        }

        public void Stop()
        {
            base.Visible = _originalVisible;

            _timer.Stop();
        }
    }
}
