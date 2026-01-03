using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Aspose.Cells;
using Aspose.Cells.Drawing;

namespace Api.Helpers.Utilities
{
    public static class AsposeUtility
    {
        public static void Install()
        {
            try
            {
                Aspose.Cells.License cellLicense = new Aspose.Cells.License();

                // Sử dụng BaseDirectory để luôn trỏ đúng thư mục bin hoặc thư mục gốc chạy app
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;

                // Path.Combine tự động xử lý các dấu gạch chéo chuẩn xác
                string filePath = Path.Combine(baseDir, "Resources", "Aspose.Total.lic");

                if (File.Exists(filePath))
                {
                    cellLicense.SetLicense(filePath);
                }
                else
                {
                    // Log cảnh báo nếu không tìm thấy License để tránh App bị crash đột ngột
                    Console.WriteLine($"[Aspose] License file not found at: {filePath}. Application will run in evaluation mode.");
                }
            }
            catch (Exception ex)
            {
                // Ném lỗi chi tiết hơn để dễ debug
                throw new Exception($"Failed to set Aspose License: {ex.Message}", ex);
            }
        }

        public static Style SetAllBorders(this Style style)
        {
            style.Borders[BorderType.BottomBorder].LineStyle = CellBorderType.Thin;
            style.Borders[BorderType.TopBorder].LineStyle = CellBorderType.Thin;
            style.Borders[BorderType.LeftBorder].LineStyle = CellBorderType.Thin;
            style.Borders[BorderType.RightBorder].LineStyle = CellBorderType.Thin;
            return style;
        }

        public static Style SetAlignCenter(this Style style)
        {
            style.IsTextWrapped = true;
            style.HorizontalAlignment = TextAlignmentType.Center;
            style.VerticalAlignment = TextAlignmentType.Center;
            return style;
        }

        public static Picture SetPictureSize(this Picture picture)
        {
            var originWidth = picture.Width;
            var originHeight = picture.Height;
            var customWidth = 100;
            var customHeight = (int)(originHeight * customWidth / originWidth);

            picture.Top = 5;
            picture.Left = 5;
            picture.Width = customWidth;
            picture.Height = customHeight;

            return picture;
        }
    }
}