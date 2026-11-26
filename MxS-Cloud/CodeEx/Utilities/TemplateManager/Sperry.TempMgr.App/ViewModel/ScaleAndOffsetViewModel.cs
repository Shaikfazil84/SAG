using System.ComponentModel.Composition;
using System.Windows;
using System.Windows.Input;
using Sperry.TempMgr.App.Views;
using MaxSurvey.Core.Common.Constants;
using MaxSurvey.Core.Common.Enums;
using Microsoft.Practices.Prism.ViewModel;
using MaxSurvey.Client.Common.Models;

namespace Sperry.TempMgr.App.ViewModels
{
    [Export, PartCreationPolicy(CreationPolicy.NonShared)]

    public class ScaleAndOffsetViewModel : NotificationObjectExtended
    {
        private readonly IScaleAndOffsetView _view;
        public object View { get; private set; }

        [ImportingConstructor]
        public ScaleAndOffsetViewModel(IScaleAndOffsetView view)
        {
            _view = view;
            _view.DataContext = this;
            View = _view;
            SetDefaultType();
        }

        public void SetDefaultType()
        {
            SelectedScale = ScaleAndOffsetType.None;
            ScaleVisibility = Visibility.Hidden;
            OffsetSignVisibility = Visibility.Hidden;
            ColumnHeaderVisibility = Visibility.Visible;
            ScaleSignVisibility = Visibility.Hidden;
            OffsetVisibility = Visibility.Hidden;
            _view.Visibility = Visibility.Hidden;
            ExpressionColumnHeaderVisibility = Visibility.Hidden;
            Scale = string.Empty;
            Offset = string.Empty;
        }

        public void Show()
        {
            if (_view.Visibility == Visibility.Hidden)
            {
                _view.Visibility = Visibility.Visible;
            }
        }

        public void Close()
        {
            if (_view.Visibility == Visibility.Visible)
            {
                _view.Visibility = Visibility.Hidden;
            }
        }

        public ICommand OkCommand { get; set; }
        public ICommand CancelCommand { get; set; }
        public ICommand SelectScaleCommand { get; set; }

        private ScaleAndOffsetType _selectedScale;

        public ScaleAndOffsetType SelectedScale
        {
            get { return _selectedScale; }
            set
            {
                if (_selectedScale != value)
                {
                    _selectedScale = value;
                    RaisePropertyChanged(() => this.SelectedScale);
                }
            }
        }

        private string _scale;

        public string Scale
        {
            get { return _scale; }
            set
            {
                if (_scale != value)
                {
                    _scale = value;
                    RaisePropertyChanged(() => this.Scale);
                }
            }
        }

        private string _offset;

        public string Offset
        {
            get { return _offset; }
            set
            {
                if (_offset != value)
                {
                    _offset = value;
                    RaisePropertyChanged(() => this.Offset);
                }
            }
        }

        private string _columnHeader;

        public string ColumnHeader
        {
            get { return _columnHeader; }
            set
            {
                if (_columnHeader != value)
                {
                    _columnHeader = value;
                    RaisePropertyChanged(() => this.ColumnHeader);
                }
            }
        }


        private Visibility _scaleVisibility;

        public Visibility ScaleVisibility
        {
            get { return _scaleVisibility; }
            set
            {
                if (_scaleVisibility != value)
                {
                    _scaleVisibility = value;
                    RaisePropertyChanged(() => this.ScaleVisibility);
                }
            }
        }


        private Visibility _scaleSignVisibility;

        public Visibility ScaleSignVisibility
        {
            get { return _scaleSignVisibility; }
            set
            {
                if (_scaleSignVisibility != value)
                {
                    _scaleSignVisibility = value;
                    RaisePropertyChanged(() => this.ScaleSignVisibility);
                }
            }
        }


        private Visibility _columnHeaderVisibility;

        public Visibility ColumnHeaderVisibility
        {
            get { return _columnHeaderVisibility; }
            set
            {
                if (_columnHeaderVisibility != value)
                {
                    _columnHeaderVisibility = value;
                    RaisePropertyChanged(() => this.ColumnHeaderVisibility);
                }
            }
        }


        private Visibility _expressionColumnHeaderVisibility;

        public Visibility ExpressionColumnHeaderVisibility
        {
            get { return _expressionColumnHeaderVisibility; }
            set
            {
                if (_expressionColumnHeaderVisibility != value)
                {
                    _expressionColumnHeaderVisibility = value;
                    RaisePropertyChanged(() => this.ExpressionColumnHeaderVisibility);
                }
            }
        }

        private Visibility _OffsetSignVisibility;

        public Visibility OffsetSignVisibility
        {
            get { return _OffsetSignVisibility; }
            set
            {
                if (_OffsetSignVisibility != value)
                {
                    _OffsetSignVisibility = value;
                    RaisePropertyChanged(() => this.OffsetSignVisibility);
                }
            }
        }


        private Visibility _offsetVisibility;

        public Visibility OffsetVisibility
        {
            get { return _offsetVisibility; }
            set
            {
                if (_offsetVisibility != value)
                {
                    _offsetVisibility = value;
                    RaisePropertyChanged(() => this.OffsetVisibility);
                }
            }
        }

        private bool _enableScale;

        public bool EnableScale
        {
            get { return _enableScale; }
            set
            {
                if (_enableScale != value)
                {
                    _enableScale = value;
                    RaisePropertyChanged(() => this.EnableScale);
                }
            }
        }

        public void SelectScale(ScaleAndOffsetType scaleSelection)
        {
            if (scaleSelection == ScaleAndOffsetType.ReversePolarity)
            {
                ScaleVisibility = Visibility.Visible;
                Scale = "-1";
                EnableScale = false;
                ScaleSignVisibility = Visibility.Visible;
                ExpressionColumnHeaderVisibility = Visibility.Visible;
                OffsetSignVisibility = Visibility.Hidden;
                OffsetVisibility = Visibility.Hidden;
            }

            else if (scaleSelection == ScaleAndOffsetType.Offset)
            {
                ScaleVisibility = Visibility.Collapsed;
                ScaleSignVisibility = Visibility.Collapsed;
                ExpressionColumnHeaderVisibility = Visibility.Visible;
                OffsetSignVisibility = Visibility.Visible;
                OffsetVisibility = Visibility.Visible;
                Offset = string.Empty;
            }

            else if (scaleSelection == ScaleAndOffsetType.Scale)
            {
                ScaleVisibility = Visibility.Visible;
                Scale = string.Empty;
                EnableScale = true;
                ScaleSignVisibility = Visibility.Visible;
                ExpressionColumnHeaderVisibility = Visibility.Visible;
                OffsetSignVisibility = Visibility.Hidden;
                OffsetVisibility = Visibility.Hidden;
            }

            else if (scaleSelection == ScaleAndOffsetType.ScaleandOffset)
            {
                ScaleVisibility = Visibility.Visible;
                Scale = string.Empty;
                EnableScale = true;
                OffsetSignVisibility = Visibility.Visible;
                ExpressionColumnHeaderVisibility = Visibility.Visible;
                ScaleSignVisibility = Visibility.Visible;
                OffsetVisibility = Visibility.Visible;
                Offset = string.Empty;
            }

            else
            {
                ScaleVisibility = Visibility.Hidden;
                OffsetSignVisibility = Visibility.Hidden;
                ExpressionColumnHeaderVisibility = Visibility.Hidden;
                ScaleSignVisibility = Visibility.Hidden;
                OffsetVisibility = Visibility.Hidden;
            }
        }

        public string ComputeExpression()
        {
            var expression = string.Empty;

            if (SelectedScale == ScaleAndOffsetType.ReversePolarity)
            {
                expression = Scale + TemplateConstant.ScaleSign + ColumnHeader;
            }

            else if (SelectedScale == ScaleAndOffsetType.Offset)
            {
                expression = ColumnHeader + TemplateConstant.OffsetSign + Offset;
            }

            else if (SelectedScale == ScaleAndOffsetType.Scale)
            {
                expression = Scale + TemplateConstant.ScaleSign + ColumnHeader;
            }

            else if (SelectedScale == ScaleAndOffsetType.ScaleandOffset)
            {
                expression = Scale + TemplateConstant.ScaleSign + ColumnHeader + TemplateConstant.OffsetSign + Offset;
            }

            else
            {
                expression = TemplateConstant.DefaultConversion;
            }

            return expression;
        }
    }
}
