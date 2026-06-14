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
        [CommandMethod("Bai4")]
        public void Bai4()
        {
            // 1. Document
            Document doc = Application.DocumentManager.MdiActiveDocument;

            // 2. Database
            Database db = doc.Database;

            // 3. Editor
            Editor ed = doc.Editor;
            // 4. Tạo filter chỉ chọn Circle

            TypedValue[] values =
            {
                new TypedValue((int)DxfCode.Start,"CIRCLE")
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

                // 8. Đếm số lượng
                int count = ss.Count;
                // 9. In kết quả
                ed.WriteMessage($"\nSố lượng circle trong bản vẽ: {count}");
            }

        }
    }
}
