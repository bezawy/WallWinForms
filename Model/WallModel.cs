using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Media3D;

namespace Wall.Winforms.Model
{
    public class WallModel
    {
        public string? Id { get; set; } // Use string to avoid Revit types in model
        public string? Name { get; set; }
        public string? Kind { get; set; }
        public double Thickness { get; set; }
        public double Height { get; set; }

        // Cross-section
        public string? CrossSectionType { get; set; }
        public double? AngleFromVertical { get; set; }
        public bool? EnableAngleOverrides { get; set; }
        public double? ExteriorAngle { get; set; }
        public double? InteriorAngle { get; set; }

        public Point3D? StartPoint { get; set; }
        public Point3D? EndPoint { get; set; }

    }
}
