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
        [CommandMethod("Bai1")]
        public void Bai1()
        {
            // 1. Lấy Document
            Document doc = Application.DocumentManager.MdiActiveDocument;

            // 2. Lấy Database
            Database db = doc.Database;

            // 3. Lấy Editor
            Editor ed = doc.Editor;

            // 4. Cho user chọn object
            PromptSelectionResult result = ed.GetSelection();

            // 5. Kiểm tra trạng thái chọn
            if (result.Status != PromptStatus.OK)
            {
                return;
            }
            // 6. Mở Transaction
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                // 7. Lấy SelectionSet
                SelectionSet ss = result.Value;
                // 8. Duyệt từng object
                foreach (SelectedObject obj in ss)
                {
                    // 9. Mở Entity ForRead
                    Entity ent = tr.GetObject(obj.ObjectId, OpenMode.ForRead) as Entity;
                    // 10. Kiểm tra null
                    if (ent == null)
                    {
                        continue;
                    }
                    // 11. In loại object
                    ed.WriteMessage($"\nLoại object là: {ent.GetType().Name}");
                }

                // 12. Commit
                tr.Commit();
            }
        }

    }
}
