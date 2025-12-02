using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Media3D;
using Wall.Winforms.Data;
using Wall.Winforms.Model;

namespace Wall.Winforms.ViewModel
{
    public class WallViewModel : ViewModelBase
    {
        private readonly WallModel _model;
        private readonly IWallDataProvider _wallDataProvider;

        public WallViewModel(WallModel model,IWallDataProvider wallDataProvider)
        {
            this._model = model;
            this._wallDataProvider = wallDataProvider;
        }

        public string? Id => _model.Id;
        public string? Name
        {
            get => _model.Name;
            set { _model.Name = value; RaisePropertyChanged(); }
        }

        public string? Kind
        {

            get => _model.Kind;
            set { _model.Kind = value; RaisePropertyChanged(); }
        }

        public double Thickness
        {
            get => _model.Thickness;


            set
            {
                _model.Thickness = value;

                RaisePropertyChanged();
            }
        }

        public double Height
        {
            get => _model.Height;
            set
            {
                _model.Height = value;

                RaisePropertyChanged();
            }
        }

        public string? CrossSectionType
        {

            get => _model.CrossSectionType;

            set
            {
                _model.CrossSectionType = value;
                RaisePropertyChanged(nameof(CrossSectionType));
            }
        }

        public double? AngleFromVertical
        {
            get => _model.AngleFromVertical;

            set { _model.AngleFromVertical = value; RaisePropertyChanged(); }
        }

        public bool? EnableAngleOverrides
        {
            get => _model.EnableAngleOverrides;

            set { _model.EnableAngleOverrides = value; RaisePropertyChanged(); }
        }


        public double? ExteriorAngle
        {
            get => _model.ExteriorAngle;
            set
            {
                _model.ExteriorAngle = value;
                RaisePropertyChanged();
            }
        }

        public double? InteriorAngle
        {
            get => _model?.InteriorAngle;
            set
            {
                _model.InteriorAngle = value;
                RaisePropertyChanged();
            }
        }

        public Point3D? StartPoint
        {
            get => _model.StartPoint;
            set { _model.StartPoint = value; RaisePropertyChanged(); }
        }

        public Point3D? EndPoint
        {
            get => _model.EndPoint;
            set { _model.EndPoint = value; RaisePropertyChanged(); }
        }

    }
}
