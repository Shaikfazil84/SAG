using Sperry.MxS.Core.Common.Models;

namespace Sperry.MxS.Processor.Odisseus.Models
{   
    public class Uncert : DataModelBase
    {

        #region Fields


        private double _depth;
        private double _sigmaN;
        private double _sigmaE;
        private double _sigmaV;
        private double _biasN;
        private double _biasE;
        private double _biasV;
        private double _sigmaH;
        private double _sigmaL;
        private double _sigmaA;
        private double _biasH;
        private double _biasL;
        private double _biasA;
        private double _corrHL;
        private double _corrHA;
        private double _corrLA;
        private double _hMajSA;
        private double _hMinSA;
        private double _rotAng;
        private double _semiAx1;
        private double _semiAx2;
        private double _semiAx3;
        private double _covNN;
        private double _covNE;
        private double _covNV;
        private double _covEE;
        private double _covEV;
        private double _covVV;


        #endregion

        #region Properties


        public double Depth
        {
            get { return _depth; }
            set
            {
                if (value != _depth)
                {
                    _depth = value;
                }
            }
        }
        public double SigmaN
        {
            get { return _sigmaN; }
            set
            {
                if (value != _sigmaN)
                {
                    _sigmaN = value;
                }
            }
        }
        public double SigmaE
        {
            get { return _sigmaE; }
            set
            {
                if (value != _sigmaE)
                {
                    _sigmaE = value;
                }
            }
        }
        public double SigmaV
        {
            get { return _sigmaV; }
            set
            {
                if (value != _sigmaV)
                {
                    _sigmaV = value;
                }
            }
        }
        public double BiasN
        {
            get { return _biasN; }
            set
            {
                if (value != _biasN)
                {
                    _biasN = value;
                }
            }
        }
        public double BiasE
        {
            get { return _biasE; }
            set
            {
                if (value != _biasE)
                {
                    _biasE = value;
                }
            }
        }
        public double BiasV
        {
            get { return _biasV; }
            set
            {
                if (value != _biasV)
                {
                    _biasV = value;
                }
            }
        }
        public double SigmaH
        {
            get { return _sigmaH; }
            set
            {
                if (value != _sigmaH)
                {
                    _sigmaH = value;
                }
            }
        }
        public double SigmaL
        {
            get { return _sigmaL; }
            set
            {
                if (value != _sigmaL)
                {
                    _sigmaL = value;
                }
            }
        }
        public double SigmaA
        {
            get { return _sigmaA; }
            set
            {
                if (value != _sigmaA)
                {
                    _sigmaA = value;
                }
            }
        }
        public double BiasH
        {
            get { return _biasH; }
            set
            {
                if (value != _biasH)
                {
                    _biasH = value;
                }
            }
        }
        public double BiasL
        {
            get { return _biasL; }
            set
            {
                if (value != _biasL)
                {
                    _biasL = value;
                }
            }
        }
        public double BiasA
        {
            get { return _biasA; }
            set
            {
                if (value != _biasA)
                {
                    _biasA = value;
                }
            }
        }
        public double CorrHL
        {
            get { return _corrHL; }
            set
            {
                if (value != _corrHL)
                {
                    _corrHL = value;
                }
            }
        }
        public double CorrHA
        {
            get { return _corrHA; }
            set
            {
                if (value != _corrHA)
                {
                    _corrHA = value;
                }
            }
        }
        public double CorrLA
        {
            get { return _corrLA; }
            set
            {
                if (value != _corrLA)
                {
                    _corrLA = value;
                }
            }
        }
        public double HMajSA
        {
            get { return _hMajSA; }
            set
            {
                if (value != _hMajSA)
                {
                    _hMajSA = value;
                }
            }
        }
        public double HMinSA
        {
            get { return _hMinSA; }
            set
            {
                if (value != _hMinSA)
                {
                    _hMinSA = value;
                }
            }
        }
        public double RotAng
        {
            get { return _rotAng; }
            set
            {
                if (value != _rotAng)
                {
                    _rotAng = value;
                }
            }
        }
        public double SemiAx1
        {
            get { return _semiAx1; }
            set
            {
                if (value != _semiAx1)
                {
                    _semiAx1 = value;
                }
            }
        }
        public double SemiAx2
        {
            get { return _semiAx2; }
            set
            {
                if (value != _semiAx2)
                {
                    _semiAx2 = value;
                }
            }
        }
        public double SemiAx3
        {
            get { return _semiAx3; }
            set
            {
                if (value != _semiAx3)
                {
                    _semiAx3 = value;
                }
            }
        }
        public double CovNN
        {
            get { return _covNN; }
            set
            {
                if (value != _covNN)
                {
                    _covNN = value;
                }
            }
        }
        public double CovNE
        {
            get { return _covNE; }
            set
            {
                if (value != _covNE)
                {
                    _covNE = value;
                }
            }
        }
        public double CovNV
        {
            get { return _covNV; }
            set
            {
                if (value != _covNV)
                {
                    _covNV = value;
                }
            }
        }
        public double CovEE
        {
            get { return _covEE; }
            set
            {
                if (value != _covEE)
                {
                    _covEE = value;
                }
            }
        }
        public double CovEV
        {
            get { return _covEV; }
            set
            {
                if (value != _covEV)
                {
                    _covEV = value;
                }
            }
        }
        public double CovVV
        {
            get { return _covVV; }
            set
            {
                if (value != _covVV)
                {
                    _covVV = value;
                }
            }
        }



        #endregion
    }
}
