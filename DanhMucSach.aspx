<%@ Page Title="" Language="C#" MasterPageFile="~/KhachLayout.Master" AutoEventWireup="true" CodeBehind="DanhMucSach.aspx.cs" Inherits="Lab06.DanhMucSach" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .section-title {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: #fff;
            padding: 14px 20px;
            font-weight: 600;
            font-size: 1.25rem;
            border-radius: 8px;
            margin-bottom: 30px;
            align-items: center;
            gap: 12px;
            box-shadow: 0 4px 15px rgba(102, 126, 234, 0.3);
            transition: transform 0.2s ease, box-shadow 0.2s ease;
        }

        .section-title:hover {
            transform: translateY(-2px);
            box-shadow: 0 6px 20px rgba(102, 126, 234, 0.4);
        }

        .section-title i {
            font-size: 1.3rem;
        }

        .book-grid {
            display: grid;
            grid-template-columns: repeat(auto-fill, minmax(260px, 1fr));
            gap: 24px;
            margin-bottom: 20px;
        }

        .book-card {
            background: #fff;
            border: 1px solid #e8e8e8;
            border-radius: 12px;
            padding: 18px;
            box-shadow: 0 2px 12px rgba(0, 0, 0, 0.08);
            transition: all 0.3s cubic-bezier(0.4, 0, 0.2, 1);
            text-align: center;
            position: relative;
            overflow: hidden;
        }

        .book-card::before {
            content: '';
            position: absolute;
            top: 0;
            left: 0;
            right: 0;
            height: 4px;
            background: linear-gradient(90deg, #667eea 0%, #764ba2 100%);
            transform: scaleX(0);
            transition: transform 0.3s ease;
        }

        .book-card:hover {
            transform: translateY(-6px);
            box-shadow: 0 8px 24px rgba(102, 126, 234, 0.15);
            border-color: #d0d0d0;
        }

        .book-card:hover::before {
            transform: scaleX(1);
        }

        .book-card img {
            width: 100%;
            max-height: 240px;
            object-fit: contain;
            margin-bottom: 14px;
            transition: transform 0.3s ease;
            border-radius: 6px;
        }

        .book-card:hover img {
            transform: scale(1.05);
        }

        .book-title {
            min-height: 52px;
            margin-top: 8px;
            margin-bottom: 10px;
            font-weight: 600;
            font-size: 1rem;
            color: #2c3e50;
            line-height: 1.4;
            display: -webkit-box;
            -webkit-line-clamp: 2;
            -webkit-box-orient: vertical;
            overflow: hidden;
            text-overflow: ellipsis;
        }

        .book-meta {
            margin: 10px 0 14px;
            color: #7f8c8d;
            font-size: 0.9rem;
        }

        .price {
            color: #e74c3c;
            font-weight: 700;
            font-size: 1.1rem;
            letter-spacing: 0.5px;
        }

        .book-card .btn {
            border-radius: 6px;
            padding: 8px 20px;
            font-weight: 600;
            text-transform: uppercase;
            font-size: 0.85rem;
            letter-spacing: 0.5px;
            transition: all 0.3s ease;
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            border: none;
            box-shadow: 0 2px 8px rgba(102, 126, 234, 0.3);
        }

        .book-card .btn:hover {
            transform: translateY(-2px);
            box-shadow: 0 4px 12px rgba(102, 126, 234, 0.4);
            background: linear-gradient(135deg, #764ba2 0%, #667eea 100%);
        }

        @media (max-width: 991px) {
            .book-grid {
                grid-template-columns: repeat(auto-fill, minmax(220px, 1fr));
                gap: 20px;
            }
        }

        @media (max-width: 767px) {
            .book-grid {
                grid-template-columns: repeat(auto-fill, minmax(180px, 1fr));
                gap: 16px;
            }

            .section-title {
                font-size: 1.1rem;
                padding: 12px 16px;
            }
        }

        @media (max-width: 575px) {
            .book-grid {
                grid-template-columns: 1fr;
                gap: 20px;
            }

            .book-card {
                padding: 16px;
            }
        }

        /* Phân trang */
        .pager-container {
            margin-top: 40px;
            margin-bottom: 20px;
        }

        .pager-info {
            text-align: center;
            color: #6c757d;
            margin-bottom: 15px;
            font-size: 0.95rem;
        }

        .pagination {
            margin: 0;
        }

        .page-link {
            color: #667eea;
            border: 1px solid #e0e0e0;
            padding: 8px 16px;
            transition: all 0.3s ease;
        }

        .page-link:hover {
            color: #764ba2;
            background-color: #f8f9fa;
            border-color: #667eea;
            transform: translateY(-2px);
        }

        .page-item.active .page-link {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            border-color: #667eea;
            color: #fff;
        }

        .page-item.disabled .page-link {
            color: #6c757d;
            cursor: not-allowed;
            opacity: 0.6;
        }

        .page-item.disabled .page-link:hover {
            transform: none;
            background-color: #fff;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="section-title">
        <i class="fas fa-list"></i>
        <asp:Literal ID="litCategoryName" runat="server" />
    </div>

    <asp:Literal ID="litEmpty" runat="server" Visible="false" />

    <asp:DataList ID="dlBooks" runat="server" RepeatColumns="4" RepeatDirection="Horizontal" RepeatLayout="Flow" CssClass="book-grid" CellPadding="0">
        <ItemTemplate>
            <div class="book-card text-center">
                <asp:Image ID="imgBook" runat="server" CssClass="img-fluid" ImageUrl='<%# Eval("ImageUrl") %>' AlternateText='<%# Eval("Title") %>' />
                <div class="book-title">
                    <%# Eval("Title") %>
                </div>
                <div class="book-meta">Giá bán: <span class="price"><%# Eval("Price", "{0:N0} đồng") %></span></div>
                <a class="btn btn-success btn-sm btn-block" href='<%# Eval("DetailUrl") %>'>Chi tiết</a>
            </div>
        </ItemTemplate>
    </asp:DataList>

    <div id="pagerContainer" runat="server" class="pager-container">
        <div class="pager-info">
            <asp:Literal ID="litPagerInfo" runat="server"></asp:Literal>
        </div>
        <asp:Literal ID="litPager" runat="server"></asp:Literal>
    </div>
</asp:Content>
