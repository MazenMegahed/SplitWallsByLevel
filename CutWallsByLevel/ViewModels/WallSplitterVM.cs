using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace CutWallsByLevel.ViewModels
{
    [Transaction(TransactionMode.Manual)]
    public class WallSplitterVM : IExternalCommand

    {

        string waydirectionn; XYZ directionn;
        Document doc;
        UIDocument uidocument;

        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            uidocument = uidoc;
            doc = uidoc.Document;
            var allelements = new FilteredElementCollector(doc).WhereElementIsNotElementType();

            try
            {
                using (Transaction trans = new Transaction(doc, "Create Rebar Bending Details"))
                {
               
                    var selectedelementid = uidoc.Selection.PickObject(Autodesk.Revit.UI.Selection.ObjectType.Element).ElementId;
                    var selectedelement = doc.GetElement(selectedelementid);

                    if (selectedelement == null) return Result.Failed;

                    if (selectedelement.Category.BuiltInCategory == BuiltInCategory.OST_Walls)
                    {
                        var SelectedWall = selectedelement as Wall ;



                        var baselevel = SelectedWall.get_Parameter(BuiltInParameter.WALL_BASE_CONSTRAINT);
                        var toplevel = SelectedWall.get_Parameter(BuiltInParameter.WALL_HEIGHT_TYPE);

                        var baseoffset = SelectedWall.get_Parameter(BuiltInParameter.WALL_BASE_OFFSET);
                        var topoffset = SelectedWall.get_Parameter(BuiltInParameter.WALL_TOP_OFFSET);

                        var bottomlevelindex = 0; var toplevelindex = 0;

                        var orderedlevels=allelements.OfCategory(BuiltInCategory.OST_Levels).Cast<Level>(). OrderBy(level => level.Elevation).ToList();

                        if (toplevel.AsElementId().IntegerValue == -1)
                        {
                            trans.Start();

                            Level newlevel = SetTopLevelWithOffset(SelectedWall, orderedlevels).Key;
                            toplevel.Set(newlevel.Id);
                            double newoffset = SetTopLevelWithOffset(SelectedWall, orderedlevels).Value;
                            topoffset.Set(newoffset);


                            trans.Commit();
                        }

                        for (int i = 0; i < orderedlevels.Count; i++)
                        {
                            if (orderedlevels[i].Id == baselevel.AsElementId()) bottomlevelindex = i;

                            else if (orderedlevels[i].Id == toplevel.AsElementId()) toplevelindex = i;

                        }

                        int difference = toplevelindex - bottomlevelindex;
                        if (difference > 1)
                        {
                            trans.Start();
                            toplevel.Set(orderedlevels[bottomlevelindex + 1].Id);
                            Wall newwall = null;
                            

                            while (difference > 1)
                            {

                                var newwallid = ElementTransformUtils.CopyElement(doc, SelectedWall.Id, XYZ.Zero).FirstOrDefault();

                                newwall = doc.GetElement(newwallid) as Wall;
                                var newbaselevel = newwall.get_Parameter(BuiltInParameter.WALL_BASE_CONSTRAINT);
                                newbaselevel.Set(orderedlevels[bottomlevelindex + 1].Id);
                                var newtoplevel = newwall.get_Parameter(BuiltInParameter.WALL_HEIGHT_TYPE);
                                newtoplevel.Set(orderedlevels[bottomlevelindex + 2].Id);
                                var newtoppoffset = newwall.get_Parameter(BuiltInParameter.WALL_TOP_OFFSET);
                                newtoppoffset.Set(0);
                                var newbasepoffset = newwall.get_Parameter(BuiltInParameter.WALL_BASE_OFFSET);
                                newbasepoffset.Set(0);


                                bottomlevelindex++;
                                difference--;
                           
                            }
                            var finaloffset = topoffset.AsDouble();
                            topoffset.Set(0);
                            if (finaloffset > 0)
                            {
                                var sourcetoplevel = newwall.get_Parameter(BuiltInParameter.WALL_HEIGHT_TYPE);

                                var newwallid = ElementTransformUtils.CopyElement(doc, newwall.Id, XYZ.Zero).FirstOrDefault();

                                newwall = doc.GetElement(newwallid) as Wall;


                                var newbotlevel = newwall.get_Parameter(BuiltInParameter.WALL_BASE_CONSTRAINT);
                                newbotlevel.Set(sourcetoplevel.AsElementId());
                                var newtoppoffset = newwall.get_Parameter(BuiltInParameter.WALL_TOP_OFFSET);
                                newtoppoffset.Set(finaloffset);

                            }
                            if (baseoffset.AsDouble() < 0)
                            {
                                var sourcebaselevel = SelectedWall.get_Parameter(BuiltInParameter.WALL_BASE_CONSTRAINT);

                                var newwallid = ElementTransformUtils.CopyElement(doc, SelectedWall.Id, XYZ.Zero).FirstOrDefault();

                                newwall = doc.GetElement(newwallid) as Wall;


                                var newbotlevel = newwall.get_Parameter(BuiltInParameter.WALL_BASE_CONSTRAINT);
                                newbotlevel.Set(sourcebaselevel.AsElementId());

                                var newtoplevel = newwall.get_Parameter(BuiltInParameter.WALL_HEIGHT_TYPE);
                                newtoplevel.Set(sourcebaselevel.AsElementId());

                                var newtoppoffset = newwall.get_Parameter(BuiltInParameter.WALL_TOP_OFFSET);
                                newtoppoffset.Set(0);
                                var newbottoffset = newwall.get_Parameter(BuiltInParameter.WALL_BASE_OFFSET);
                                newbottoffset.Set(baseoffset.AsDouble());

                            }
                            baseoffset.Set(0);



                            //while (difference > 1)
                            //{

                            //    var newwallid = ElementTransformUtils.CopyElement(doc, SelectedWall.Id, XYZ.Zero).FirstOrDefault();

                            //     newwall = doc.GetElement(newwallid) as Wall;
                            //    var newbaselevel = newwall.get_Parameter(BuiltInParameter.WALL_BASE_CONSTRAINT);
                            //    newbaselevel.Set(orderedlevels[bottomlevelindex + 1].Id);
                            //    var newtoplevel = newwall.get_Parameter(BuiltInParameter.WALL_HEIGHT_TYPE);
                            //    newtoplevel.Set(orderedlevels[bottomlevelindex + 2].Id);
                            //    var newtoppoffset = newwall.get_Parameter(BuiltInParameter.WALL_TOP_OFFSET);
                            //    newtoppoffset.Set(0);


                            //    bottomlevelindex++;
                            //    difference--;
                            //}
                            //var newtopoffset = newwall.get_Parameter(BuiltInParameter.WALL_TOP_OFFSET);
                            //newtopoffset.Set(topoffset.AsDouble());
                            //topoffset.Set(0);

                            //if (newtopoffset.AsDouble() > 0)
                            //{
                            //    newtopoffset.Set(0);
                            //    var newwallid = ElementTransformUtils.CopyElement(doc, SelectedWall.Id, XYZ.Zero).FirstOrDefault();

                            //    newwall = doc.GetElement(newwallid) as Wall;
                            //    var newbaselevel = newwall.get_Parameter(BuiltInParameter.WALL_BASE_CONSTRAINT);
                            //    newbaselevel.Set(orderedlevels[bottomlevelindex + 1].Id);
                            //    var newtoplevel = newwall.get_Parameter(BuiltInParameter.WALL_HEIGHT_TYPE);
                            //    newtoplevel.Set(orderedlevels[bottomlevelindex + 2].Id);
                            //    var newtoppoffset = newwall.get_Parameter(BuiltInParameter.WALL_TOP_OFFSET);
                            //    newtoppoffset.Set(0);

                            //}

                            trans.Commit();

                        }
                        //Face lowerface = null; 




                    }
                    else TaskDialog.Show("Wrong Category", "Your Selection is not a Wall");


                   
                    
                }
                return Result.Succeeded;
            }

            catch (Exception ex)
            {
                message = ex.Message;
                TaskDialog.Show("error", message + " from " + ex.TargetSite);
                return Result.Failed;
            }

        }
        public KeyValuePair<Level,double> SetTopLevelWithOffset(Wall SelectedWall, List<Level> levels)
        {
            PlanarFace Upperface = null;
            var elemgeoms = SelectedWall.get_Geometry(new Options());
            foreach (var geo in elemgeoms)
            {
                if (geo is Solid solidp)
                {
                    List<Face> faces = new List<Face>();
                    foreach (Face face in solidp.Faces) faces.Add(face);


                    //lowerface= faces.Select(e=>e).Cast<PlanarFace>().OrderBy(s=>s.Origin.Z).FirstOrDefault();
                    Upperface = faces.Select(e => e).Cast<PlanarFace>().OrderByDescending(s => s.Origin.Z).FirstOrDefault();

                }
            }
            Level nearestlowerlevel = levels.OrderByDescending(e=>e.Elevation).FirstOrDefault(s=>s.Elevation <Upperface.Origin.Z);
            double distance = Upperface.Origin.Z-nearestlowerlevel.Elevation;

            return new KeyValuePair<Level, double> (nearestlowerlevel, distance);
        }

    }
}
