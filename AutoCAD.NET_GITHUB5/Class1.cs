using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.Colors;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Internal;
using Autodesk.AutoCAD.Runtime;
using System;
using System.Runtime.ConstrainedExecution;

namespace AutoCAD.NET_GITHUB5
{
    public class Class1
    {
        [CommandMethod("Bai9")]
        public void Bai9()
        {

            // 1. Lấy Document
            Document doc = Application.DocumentManager.MdiActiveDocument;

            // 2. Lấy Database
            Database db = doc.Database;

            // 3. Lấy Editor
            Editor ed = doc.Editor;

            TypedValue[] values =
            {
                new TypedValue((int)DxfCode.Start,"LWPOLYLINE")
            };
            // 5. Gọi GetSelection(filter)
            SelectionFilter filter = new SelectionFilter(values);
            PromptSelectionResult res = ed.GetSelection(filter);
            if (res.Status != PromptStatus.OK)
            {
                ed.WriteMessage("\nKhông chọn object nào");
                return;
            }

            using (Transaction tr =
                db.TransactionManager.StartTransaction())
            {
                // 7. SelectionSet
                SelectionSet ss = res.Value;
                // 8. foreach
                foreach (SelectedObject obj in ss)
                {
                    // 9. Mở Polyline
                    Polyline pl = tr.GetObject(obj.ObjectId, OpenMode.ForRead) as Polyline;
                    // 10. Kiểm tra null
                    if (pl == null)
                    {
                        continue;
                    }
                    // 11. Lấy Area
                    double Area = pl.Area;
                    // 12. In kết quả
                    ed.WriteMessage($"\nArea : {Area}");
                }
            }

        }
    }
}
