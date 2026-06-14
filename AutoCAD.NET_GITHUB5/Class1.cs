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
        [CommandMethod("Bai2")]
        public void Bai2()
        {
            // 1. Document
            Document doc = Application.DocumentManager.MdiActiveDocument;

            // 2. Database
            Database db = doc.Database;

            // 3. Editor
            Editor ed = doc.Editor;

            // 4. Tạo filter chỉ chọn Line

            TypedValue[] values =
            {
                new TypedValue((int)DxfCode.Start,"LINE")
            };
            // 5. Gọi GetSelection(filter)
            SelectionFilter filter = new SelectionFilter(values);
            PromptSelectionResult res = ed.GetSelection(filter);
            if (res.Status != PromptStatus.OK)
            {
                ed.WriteMessage("\nKhông chọn object nào");
                return;
            }    


            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                // 7. Lấy SelectionSet
                SelectionSet ss = res.Value;
                // 8. Duyệt từng object
                foreach (SelectedObject obj in ss)
                {
                    Line line = tr.GetObject(obj.ObjectId, OpenMode.ForRead) as Line;
                    if (line == null) { continue; }
                    double lenght = line.Length;
                    ed.WriteMessage($"\nChiều dài của Line {lenght}");
                }

                tr.Commit();
            }
        }

    }
}
