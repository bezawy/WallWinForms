using AGSUtily.Revit;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Media3D;
using Wall.Winforms.Model;

namespace Wall.Winforms.Data
{
    public interface IWallDataProvider
    {
        List<WallModel> LoadWalls();

        void ExtractPoints();

        void WallFaces();

        public class WallDataProvider : IWallDataProvider
        {
            private readonly UIDocument _uidoc;
            private readonly Document _doc;

            public WallDataProvider(UIDocument uidoc)
            {
                _uidoc = uidoc;
                _doc = _uidoc.Document;
            }


            #region Walls Data

            public List<WallModel> LoadWalls()
            {
                var models = new List<WallModel>();

                IList<Reference> refs = _uidoc.Selection.
                    PickObjects(ObjectType.Element, new wallSelectionFilter(), "Select Walls");

                foreach (var r in refs)
                {
                    if (_doc.GetElement(r) is Autodesk.Revit.DB.Wall wall)
                    {
                        models.Add(BuildWallModel(wall));
                    }

                }

                return models;

            }



            private WallModel BuildWallModel(Autodesk.Revit.DB.Wall wall)
            {
                var wt = wall.WallType;
                var model = new WallModel
                {
                    Id = wall.Id.ToString(),
                    Name = wall.Name,
                    Kind = wt.Kind.ToString(),
                    Thickness = wall.Width,

                };

                //Height 
                var hParam = wall.get_Parameter(BuiltInParameter.WALL_USER_HEIGHT_PARAM);
                model.Height = hParam?.HasValue == true ? hParam.AsDouble() : 0;

                //  GET START & END POINTS
                if (wall.Location is LocationCurve locCurve && locCurve.Curve !=null)
                {
                    var curve = locCurve.Curve;
                    if (curve.IsBound)
                    {
                        XYZ start = curve.GetEndPoint(0);
                        XYZ end = curve.GetEndPoint(1);
                        model.StartPoint = new Point3D(start.X, start.Y, start.Z);
                        model.EndPoint = new Point3D(end.X, end.Y, end.Z);
                    }

                }
                // Now ecurved walls (Arc, Ellipse), you’d use curve.GetEndPoint(0) and curve.GetEndPoint(1) — same API! 


                //Cross-Section
                if (wt.Kind != WallKind.Basic)
                {
                    model.CrossSectionType = "not a Basic Wall";
                }

                else
                {
                    var csParam = wall.get_Parameter(BuiltInParameter.WALL_CROSS_SECTION);
                    if (csParam == null || !csParam.HasValue)
                    {
                        model.CrossSectionType = "Undefined";
                    }

                    else
                    {
                        model.CrossSectionType = csParam.AsValueString(); // Get name like "Tapered"
                        int csValue = csParam.AsInteger();
                        switch (csValue)
                        {
                            case 0: //Slanted
                                var Slant = wall.get_Parameter(BuiltInParameter.WALL_SINGLE_SLANT_ANGLE_FROM_VERTICAL);
                                model.AngleFromVertical = Slant?.HasValue == true ? RadiansToDegrees(Slant.AsDouble())
                                : null;
                                break;
                            case 2: // Tapered
                                var useInst = wall.get_Parameter(BuiltInParameter.WALL_TAPERED_USE_INSTANCE_ANGLES);
                                bool overrides = useInst?.AsInteger() == 1;
                                model.EnableAngleOverrides = overrides;
                                if (overrides)
                                {
                                    model.ExteriorAngle = GetAngle(wall, BuiltInParameter.WALL_TAPERED_EXTERIOR_INWARD_ANGLE);
                                    model.InteriorAngle = GetAngle(wall, BuiltInParameter.WALL_TAPERED_INTERIOR_INWARD_ANGLE);
                                }
                                else
                                {
                                    model.ExteriorAngle = GetAngle(wt, BuiltInParameter.WALL_TYPE_DEFAULT_TAPERED_EXTERIOR_INWARD_ANGLE);
                                    model.InteriorAngle = GetAngle(wt, BuiltInParameter.WALL_TYPE_DEFAULT_TAPERED_INTERIOR_INWARD_ANGLE);
                                }
                                break;
                            case 1: // vertical
                                break;


                        }
                    }


                }

                return model;

            }

            private double? GetAngle(Element e, BuiltInParameter p) =>
            e.get_Parameter(p)?.HasValue == true
                ? RadiansToDegrees(e.get_Parameter(p).AsDouble())
                : null;

            private double RadiansToDegrees(double rad) => rad * (180.0 / System.Math.PI);

            private double DegreesToRadians(double d) => d * (Math.PI / 180.0);

            #endregion

            #region ExtractPoints
            public void ExtractPoints()
            {
                // 1. USER SELECTS WALLS (fresh selection)
                IList<Reference> references = _uidoc.Selection.PickObjects(
                    ObjectType.Element,
                    new wallSelectionFilter(),
                    "Please select walls for point extraction");

                // 2. CONVERT TO WALL LIST
                var walls = references
                    .Select(r => _doc.GetElement(r) as Autodesk.Revit.DB.Wall)
                    .Where(w => w != null)
                    .ToList();

                if (walls.Count == 0) return;

                // 3. YOUR EXACT GEOMETRY LOGIC BELOW

                Options options = new Options();
                List<Curve> allCurves = new List<Curve>();

                // Get all edges from all faces of the selected walls
                foreach (Autodesk.Revit.DB.Wall? wall in walls)
                {
                    if (wall == null) continue; // <-- ADD THIS LINE
                    GeometryElement geometry = wall.get_Geometry(options);
                    if (geometry == null) continue;

                    foreach (GeometryObject geometryObject in geometry)
                    {
                        if (geometryObject is Solid solid)
                        {
                            foreach (Face face in solid.Faces)
                            {
                                foreach (EdgeArray edgeArray in face.EdgeLoops)
                                {
                                    foreach (Edge edge in edgeArray)
                                    {
                                        Curve curve = edge.AsCurve();
                                        if (curve != null) // <-- ADD THIS CHECK
                                        {
                                            allCurves.Add(curve);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                // 3. Find the shortest curves from the list
                List<Curve> shortestCurve = allCurves.OrderBy(c => c.Length).ToList();

                List<List<Curve>> Groupcurves = shortestCurve.OfType<Line>() // This filters for 'Line' AND casts it
            .GroupBy(line => AGSGeneralMethods.Round(Math.Abs(line.Direction.X)))
            .Select(g => g.Cast<Curve>().ToList()).ToList();
                // Cast the group back to List<Curve>


                if (Groupcurves.Count > 0)
                {
                    List<XYZ> midpoints = Groupcurves[0].Select(c => c.Evaluate(0.5, true)).ToList();
                    foreach (XYZ point in midpoints)
                    {
                        AGSExtensionMethods.CreatePoint(_doc, point);
                    }
                }
            }


            #endregion

            #region WallFaces
            public void WallFaces()
            {
                /// Select Walls
                var references = _uidoc.Selection.
                    PickObjects(ObjectType.Element, new wallSelectionFilter(), "Select Walls to Export Faces");

                var walls = references.Select(r => _doc.GetElement(r) as Autodesk.Revit.DB.Wall)
                    .Where(w => w != null).ToList();
                if (walls.Count == 0) return;
                using (Transaction tx = new Transaction(_doc, "Export Walls by Faces"))
                {
                    tx.Start();

                    // Call your existing method
                    AGSCurveExtensions.ExportWallsByFaces(_doc, walls);

                    tx.Commit();
                }

            }
            #endregion


        }

    }

    public class wallSelectionFilter : ISelectionFilter
    {
        public bool AllowElement(Element e) => e is Autodesk.Revit.DB.Wall;



        public bool AllowReference(Reference reference, XYZ position) => true;

    }
}
