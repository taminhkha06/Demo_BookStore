using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Lab06
{
    public partial class DanhMucSach : System.Web.UI.Page
    {
        private const int PageSize = 12; // Số sách mỗi trang

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindBooksByCategory();
            }
        }

        private int CurrentPage
        {
            get
            {
                int page = 1;
                if (Request.QueryString["page"] != null)
                {
                    int.TryParse(Request.QueryString["page"], out page);
                }
                return page > 0 ? page : 1;
            }
        }

        private class Book
        {
            public string Id { get; set; }
            public string Title { get; set; }
            public decimal Price { get; set; }
            public string ImageUrl { get; set; }
            public string DetailUrl { get; set; }
        }

        private void BindBooksByCategory()
        {
            var categoryId = Request.QueryString["MaCD"];
            string categoryName = null;

            // Lấy tên chủ đề trước nếu có categoryId
            if (!string.IsNullOrWhiteSpace(categoryId))
            {
                categoryName = GetCategoryName(categoryId);
            }

            // Set tên chủ đề
            if (string.IsNullOrWhiteSpace(categoryId))
            {
                litCategoryName.Text = "Tất cả sách";
            }
            else
            {
                litCategoryName.Text = string.IsNullOrWhiteSpace(categoryName) 
                    ? $"Chủ đề (Mã: {categoryId})" 
                    : $"Chủ đề: {categoryName}";
            }

            // Lấy tổng số sách
            int totalBooks = GetTotalBooksCount(categoryId);
            
            if (totalBooks == 0)
            {
                dlBooks.Visible = false;
                litEmpty.Visible = true;
                litEmpty.Text = "<div class='alert alert-warning'>Chưa có sách trong chủ đề này.</div>";
                pagerContainer.Visible = false;
                return;
            }

            dlBooks.Visible = true;
            litEmpty.Visible = false;
            pagerContainer.Visible = true;

            // Lấy sách với phân trang
            var books = GetBooks(categoryId, CurrentPage, PageSize);
            dlBooks.DataSource = books;
            dlBooks.DataBind();

            // Bind phân trang
            BindPager(categoryId, totalBooks);
        }

        private void BindPager(string categoryId, int totalBooks)
        {
            int totalPages = (int)Math.Ceiling((double)totalBooks / PageSize);
            
            if (totalPages <= 1)
            {
                pagerContainer.Visible = false;
                return;
            }

            pagerContainer.Visible = true;
            litPagerInfo.Text = $"Trang {CurrentPage} / {totalPages} ({totalBooks} sách)";

            var pagerHtml = new System.Text.StringBuilder();
            pagerHtml.Append("<nav aria-label='Page navigation'><ul class='pagination justify-content-center'>");

            // Nút điều hướng trang 
            if (CurrentPage > 1)
            {
                int prevPage = CurrentPage - 1;
                string prevUrl = BuildPageUrl(categoryId, prevPage);
                pagerHtml.Append($"<li class='page-item'><a class='page-link' href='{prevUrl}'><i class='fas fa-chevron-left'></i> Trước</a></li>");
            }
            else
            {
                pagerHtml.Append("<li class='page-item disabled'><span class='page-link'><i class='fas fa-chevron-left'></i> Trước</span></li>");
            }

            // Hiển thị số trang 
            int startPage = Math.Max(1, CurrentPage - 2);
            int endPage = Math.Min(totalPages, CurrentPage + 2);

            if (startPage > 1)
            {
                pagerHtml.Append($"<li class='page-item'><a class='page-link' href='{BuildPageUrl(categoryId, 1)}'>1</a></li>");
                if (startPage > 2)
                {
                    pagerHtml.Append("<li class='page-item disabled'><span class='page-link'>...</span></li>");
                }
            }

            for (int i = startPage; i <= endPage; i++)
            {
                if (i == CurrentPage)
                {
                    pagerHtml.Append($"<li class='page-item active'><span class='page-link'>{i}</span></li>");
                }
                else
                {
                    pagerHtml.Append($"<li class='page-item'><a class='page-link' href='{BuildPageUrl(categoryId, i)}'>{i}</a></li>");
                }
            }

            if (endPage < totalPages)
            {
                if (endPage < totalPages - 1)
                {
                    pagerHtml.Append("<li class='page-item disabled'><span class='page-link'>...</span></li>");
                }
                pagerHtml.Append($"<li class='page-item'><a class='page-link' href='{BuildPageUrl(categoryId, totalPages)}'>{totalPages}</a></li>");
            }

            // điều hướng trang 
            if (CurrentPage < totalPages)
            {
                int nextPage = CurrentPage + 1;
                string nextUrl = BuildPageUrl(categoryId, nextPage);
                pagerHtml.Append($"<li class='page-item'><a class='page-link' href='{nextUrl}'>Sau <i class='fas fa-chevron-right'></i></a></li>");
            }
            else
            {
                pagerHtml.Append("<li class='page-item disabled'><span class='page-link'>Sau <i class='fas fa-chevron-right'></i></span></li>");
            }

            pagerHtml.Append("</ul></nav>");
            litPager.Text = pagerHtml.ToString();
        }

        private string BuildPageUrl(string categoryId, int page)
        {
            if (string.IsNullOrWhiteSpace(categoryId))
            {
                return page == 1 ? "DanhMucSach.aspx" : $"DanhMucSach.aspx?page={page}";
            }
            return $"DanhMucSach.aspx?MaCD={categoryId}&page={page}";
        }

        private int GetTotalBooksCount(string categoryId)
        {
            var connectionString = ConfigurationManager.ConnectionStrings["BookStoreDb"]?.ConnectionString;
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                return 0;
            }

            string sql;
            SqlParameter param = null;

            if (string.IsNullOrWhiteSpace(categoryId))
            {
                sql = "SELECT COUNT(*) FROM Sach";
            }
            else
            {
                if (int.TryParse(categoryId, out int intCategoryId))
                {
                    sql = "SELECT COUNT(*) FROM Sach WHERE MaCD = @MaCD";
                    param = new SqlParameter("@MaCD", SqlDbType.Int) { Value = intCategoryId };
                }
                else
                {
                    sql = "SELECT COUNT(*) FROM Sach WHERE CAST(MaCD AS NVARCHAR(20)) = @MaCD";
                    param = new SqlParameter("@MaCD", SqlDbType.NVarChar, 20) { Value = categoryId };
                }
            }

            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (param != null)
                {
                    cmd.Parameters.Add(param);
                }

                conn.Open();
                var result = cmd.ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : 0;
            }
        }

        private string GetCategoryName(string categoryId)
        {
            var connectionString = ConfigurationManager.ConnectionStrings["BookStoreDb"]?.ConnectionString;
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                return null;
            }

            
            string sql;
            SqlParameter param;
            
            if (int.TryParse(categoryId, out int intCategoryId))
            {
                
                sql = @"SELECT TOP 1 TenChuDe FROM CHUDE WHERE MaCD = @MaCD";
                param = new SqlParameter("@MaCD", SqlDbType.Int) { Value = intCategoryId };
            }
            else
            {
                
                sql = @"SELECT TOP 1 TenChuDe FROM CHUDE WHERE CAST(MaCD AS NVARCHAR(20)) = @MaCD";
                param = new SqlParameter("@MaCD", SqlDbType.NVarChar, 20) { Value = categoryId };
            }

            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add(param);
                conn.Open();

                var result = cmd.ExecuteScalar();
                return result?.ToString();
            }
        }

        private IList<Book> GetBooks(string categoryId, int page = 1, int pageSize = 12)
        {
            var result = new List<Book>();
            var connectionString = ConfigurationManager.ConnectionStrings["BookStoreDb"]?.ConnectionString;
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                return result;
            }

            int offset = (page - 1) * pageSize;
            string sql;
            SqlParameter param = null;

            if (string.IsNullOrWhiteSpace(categoryId))
            {
                // Lấy tất cả sách với phân trang
                sql = @"
                    SELECT s.MaSach,
                           s.TenSach,
                           s.Dongia AS GiaBan,
                           s.Anhbia AS AnhBia,
                           s.Ngaycapnhat AS NgayCapNhat,
                           cd.TenChuDe AS TenCD
                    FROM Sach s
                    LEFT JOIN CHUDE cd ON s.MaCD = cd.MaCD
                    ORDER BY s.Ngaycapnhat DESC
                    OFFSET @Offset ROWS
                    FETCH NEXT @PageSize ROWS ONLY";
            }
            else
            {
                
                if (int.TryParse(categoryId, out int intCategoryId))
                {
                    
                    sql = @"
                        SELECT s.MaSach,
                               s.TenSach,
                               s.Dongia AS GiaBan,
                               s.Anhbia AS AnhBia,
                               s.Ngaycapnhat AS NgayCapNhat,
                               cd.TenChuDe AS TenCD
                        FROM Sach s
                        INNER JOIN CHUDE cd ON s.MaCD = cd.MaCD
                        WHERE s.MaCD = @MaCD
                        ORDER BY s.Ngaycapnhat DESC
                        OFFSET @Offset ROWS
                        FETCH NEXT @PageSize ROWS ONLY";
                    param = new SqlParameter("@MaCD", SqlDbType.Int) { Value = intCategoryId };
                }
                else
                {
                    
                    sql = @"
                        SELECT s.MaSach,
                               s.TenSach,
                               s.Dongia AS GiaBan,
                               s.Anhbia AS AnhBia,
                               s.Ngaycapnhat AS NgayCapNhat,
                               cd.TenChuDe AS TenCD
                        FROM Sach s
                        INNER JOIN CHUDE cd ON s.MaCD = cd.MaCD
                        WHERE CAST(s.MaCD AS NVARCHAR(20)) = @MaCD
                        ORDER BY s.Ngaycapnhat DESC
                        OFFSET @Offset ROWS
                        FETCH NEXT @PageSize ROWS ONLY";
                    param = new SqlParameter("@MaCD", SqlDbType.NVarChar, 20) { Value = categoryId };
                }
            }

            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (param != null)
                {
                    cmd.Parameters.Add(param);
                }
                cmd.Parameters.Add(new SqlParameter("@Offset", SqlDbType.Int) { Value = offset });
                cmd.Parameters.Add(new SqlParameter("@PageSize", SqlDbType.Int) { Value = pageSize });

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        result.Add(new Book
                        {
                            Id = reader["MaSach"]?.ToString(),
                            Title = reader["TenSach"]?.ToString(),
                            Price = reader["GiaBan"] != DBNull.Value ? Convert.ToDecimal(reader["GiaBan"]) : 0,
                            ImageUrl = BuildImageUrl(reader["AnhBia"]?.ToString()),
                            DetailUrl = BuildDetailUrl(reader["MaSach"]?.ToString())
                        });
                    }
                }
            }

            return result;
        }

        private static string BuildImageUrl(string rawFileName)
        {
            if (string.IsNullOrWhiteSpace(rawFileName))
            {
                return string.Empty;
            }

            return rawFileName.IndexOf("~/", StringComparison.OrdinalIgnoreCase) >= 0 || rawFileName.IndexOf("/", StringComparison.OrdinalIgnoreCase) >= 0
                ? rawFileName
                : $"~/Bia_sach/{rawFileName}";
        }

        private static string BuildDetailUrl(string bookId)
        {
            return string.IsNullOrWhiteSpace(bookId)
                ? "#"
                : $"ChiTietSach.aspx?MaSach={bookId}";
        }
    }
}