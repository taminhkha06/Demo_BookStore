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
    public partial class KhachLayout : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindCategories();
            }
        }

        private class NavCategory
        {
            public string Name { get; set; }
            public string Url { get; set; }
            public int Count { get; set; }
            public string CategoryId { get; set; }
        }

        private void BindCategories()
        {
            var data = GetCategoriesFromDatabase();
            rptNavCategories.DataSource = data;
            rptNavCategories.DataBind();
        }

        private IList<NavCategory> GetCategoriesFromDatabase()
        {
            var result = new List<NavCategory>();
            var connectionString = ConfigurationManager.ConnectionStrings["BookStoreDb"]?.ConnectionString;

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                return result;
            }

            // Lấy danh sách chủ đề và đếm số lượng sách cho mỗi chủ đề
            var sql = @"
                SELECT cd.MaCD,
                       cd.TenChuDe,
                       COUNT(s.MaSach) AS SoLuongSach
                FROM CHUDE cd
                LEFT JOIN Sach s ON cd.MaCD = s.MaCD
                GROUP BY cd.MaCD, cd.TenChuDe
                ORDER BY cd.TenChuDe";

            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var maCd = reader["MaCD"]?.ToString();
                        var tenChuDe = reader["TenChuDe"]?.ToString();
                        var soLuong = reader["SoLuongSach"] != DBNull.Value 
                            ? Convert.ToInt32(reader["SoLuongSach"]) 
                            : 0;

                        result.Add(new NavCategory
                        {
                            CategoryId = maCd,
                            Name = tenChuDe ?? "Chưa có tên",
                            Url = $"DanhMucSach.aspx?MaCD={maCd}",
                            Count = soLuong
                        });
                    }
                }
            }

            return result;
        }

        protected void rptNavCategories_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem)
                return;

            var cat = (NavCategory)e.Item.DataItem;
            var lnk = (HyperLink)e.Item.FindControl("lnkCat");
            var litName = (Literal)e.Item.FindControl("litName");

            lnk.NavigateUrl = cat.Url;
            litName.Text = $"<span><i class='fas fa-caret-right text-primary mr-2'></i>{cat.Name}</span>";

            var currentMaCd = HttpContext.Current?.Request?.QueryString["MaCD"];
            if (!string.IsNullOrWhiteSpace(currentMaCd) && cat.Url.IndexOf($"MaCD={currentMaCd}", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                lnk.CssClass += " active-cat";
            }
        }
    }
}