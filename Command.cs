using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Winforms.Walls;

namespace Wall.Winforms
{
    [Transaction(TransactionMode.Manual)]

    public class Coomand : IExternalCommand
    {

        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {

            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = uidoc.Document;


            try
            {
                if (uidoc == null)
                {
                    message = "No active document.";
                    return Result.Failed;
                }

                // Launch the MVVM form modally
                // Application.Run ensures the form runs on the main thread (required by Revit)
                Application.Run(new MainForm(uidoc));

                return Result.Succeeded;

            }

            catch (Exception ex)
            {
                message = ex.Message;
            }



            return Result.Succeeded;


        }


    }
}
