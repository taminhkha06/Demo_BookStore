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
    public partial class TrangChu : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindNewBooks();
            }
        }

        private class Book
        {
            public string Id { get; set; }
            public string Title { get; set; }
            public decimal Price { get; set; }
            public string ImageUrl { get; set; }
            public DateTime UpdatedAt { get; set; }
            public string DetailUrl { get; set; }
        }

        private void BindNewBooks()
        {
            var books = GetNewestBooks(6);
            dlNewBooks.DataSource = books;
            dlNewBooks.DataBind();
        }

        private IList<Book> GetNewestBooks(int take)
        {
            var result = new List<Book>();
            var connectionString = ConfigurationManager.ConnectionStrings["BookStoreDb"]?.ConnectionString;

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                return result;
            }

            const string sql = @"
                SELECT TOP (@Take)
                    MaSach,
                    TenSach,
                    Dongia AS GiaBan,
                    Anhbia AS AnhBia,
                    Ngaycapnhat AS NgayCapNhat
                FROM Sach
                ORDER BY Ngaycapnhat DESC";

            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@Take", SqlDbType.Int).Value = take;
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
                            UpdatedAt = reader["NgayCapNhat"] != DBNull.Value ? Convert.ToDateTime(reader["NgayCapNhat"]) : DateTime.MinValue,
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