<%@ Page Title="" Language="C#" MasterPageFile="~/sitechu.Master" AutoEventWireup="true" ValidateRequest="false" CodeBehind ="web1.aspx.cs" Inherits="webthi.web1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .auto-style1 {
            width: 133px;
        }
        #Label1{
            width:50%;
            margin:auto;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:Label ID="Label1" runat="server" Text="QUẢN LÝ SINH VIÊN" Font-Bold="True" ForeColor="#0099FF"></asp:Label>
    <br />
    <table>
        <tr>
            <td><asp:Label ID="Label2" runat="server" Text="Thông tin sinh viên" Font-Bold="True"></asp:Label></td>
            
        </tr>
    <tr>
        <td><asp:Label ID="Label3" runat="server" Text="Mã sinh viên"></asp:Label>
            
        </td>
        <td>
            <asp:TextBox ID="TextBoxMasv" runat="server"></asp:TextBox>
        </td>
        <td class="auto-style1">
            <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Thêm" Width="132px" />
        </td><td><asp:Label ID="Label15" runat="server"></asp:Label></td>
    </tr>
   
        <tr>
    <td> <asp:Label ID="Label4" runat="server" Text="Tên sinh viên"></asp:Label></td>
    <td>
        <asp:TextBox ID="TextBoxTensv" runat="server"></asp:TextBox>
            </td>
    <td class="auto-style1">
        <asp:Button ID="Button2" runat="server" Text="Sửa" Width="132px" OnClick="Button2_Click" />
            </td>
</tr>
        <tr>
    <td><asp:Label ID="Label5" runat="server" Text="Ngày sinh"></asp:Label></td>
    <td>
        <asp:TextBox ID="TextBoxNgaysinh" runat="server"></asp:TextBox>
            </td>
    <td class="auto-style1">
        <asp:Button ID="Button3" runat="server" Text="Xóa" Width="133px" OnClick="Button3_Click" />
            </td>
</tr>
        <tr>
    <td> <asp:Label ID="Label6" runat="server" Text="Giới tính"></asp:Label></td>
    <td>
        <asp:TextBox ID="TextBoxGioitinh" runat="server"></asp:TextBox>
            </td>
    <td class="auto-style1">
        <asp:Button ID="Button4" runat="server" Text="Đặt lại" Width="131px" OnClick="Button4_Click" />
            </td>
</tr>
        <tr>
    <td>
        <asp:Label ID="Label7" runat="server" Text="Mã lớp"></asp:Label>
            
            </td>
    <td>
        <asp:DropDownList ID="DropDownList1" runat="server">
        </asp:DropDownList>
            </td>
    <td class="auto-style1">
        <asp:Button ID="Buttkitim" runat="server" OnClick="Buttkitim_Click" Text="Tìm kiếm" />
            </td>
</tr>
    <tr>
        <td>
            <asp:Label ID="Label16" runat="server" Text="Số điện thoại"></asp:Label>
        </td>
        <td>
            <asp:TextBox ID="TextBoxSdt" runat="server"></asp:TextBox>
        </td>
        <td></td>
    </tr>
        <tr>
    <td>
        <asp:Label ID="Label17" runat="server" Text="Địa chỉ"></asp:Label>
            </td>
    <td>
        <asp:TextBox ID="TextBoxDiachi" runat="server"></asp:TextBox>
            </td>
    <td></td>
</tr>

        </table>
<asp:GridView ID="GridView1" runat="server" OnSelectedIndexChanged="GridView1_SelectedIndexChanged" Width="969px" CellPadding="4" ForeColor="#333333" GridLines="None" AutoGenerateColumns="False">
         <AlternatingRowStyle BackColor="White" />
         <Columns>
                    <asp:BoundField DataField="MaSV" HeaderText="Mã sinh viên" />
                    <asp:BoundField DataField="HoTen" HeaderText="Họ và tên" />
                    <asp:BoundField DataField="NgaySinh" HeaderText="Ngày sinh" />
                    <asp:BoundField DataField="GioiTinh" HeaderText="Giới tính" />
                    <asp:BoundField DataField="MaLop" HeaderText="Mã lớp" />
             <asp:BoundField DataField="Sodt" HeaderText="Số điện thoại" />
             <asp:BoundField DataField="Diachi" HeaderText="Địa chỉ" />
                    <asp:CommandField ShowSelectButton="True" />
                </Columns>
         <EditRowStyle BackColor="#2461BF" />
         <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
         <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
         <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
         <RowStyle BackColor="#EFF3FB" />
         <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
         <SortedAscendingCellStyle BackColor="#F5F7FB" />
         <SortedAscendingHeaderStyle BackColor="#6D95E1" />
         <SortedDescendingCellStyle BackColor="#E9EBEF" />
         <SortedDescendingHeaderStyle BackColor="#4870BE" />
</asp:GridView>
    <asp:GridView ID="GridView4" runat="server" CellPadding="4" ForeColor="#333333" GridLines="None" Width="951px" AutoGenerateColumns="False">
        <AlternatingRowStyle BackColor="White" />
        <EditRowStyle BackColor="#2461BF" />
        <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
        <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
        <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
        <RowStyle BackColor="#EFF3FB" />
        <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
        <SortedAscendingCellStyle BackColor="#F5F7FB" />
        <SortedAscendingHeaderStyle BackColor="#6D95E1" />
        <SortedDescendingCellStyle BackColor="#E9EBEF" />
        <SortedDescendingHeaderStyle BackColor="#4870BE" />
        <Columns>
           <asp:BoundField DataField="MaSV" HeaderText="Mã sinh viên" />
           <asp:BoundField DataField="HoTen" HeaderText="Họ và tên" />
           <asp:BoundField DataField="NgaySinh" HeaderText="Ngày sinh" />
           <asp:BoundField DataField="GioiTinh" HeaderText="Giới tính" />
           <asp:BoundField DataField="MaLop" HeaderText="Mã lớp" />
    <asp:BoundField DataField="Sodt" HeaderText="Số điện thoại" />
    <asp:BoundField DataField="Diachi" HeaderText="Địa chỉ" />
        
       </Columns>
    </asp:GridView>
    <br />
    <asp:Label ID="Label8" runat="server" Font-Bold="True" Text="Thông tin khoa"></asp:Label>
    <br />
    <table>
        <tr>
            <td>
                <asp:Label ID="Label9" runat="server" Text="Mã khoa"></asp:Label>
            </td>
            <td>
                <asp:TextBox ID="TextBox5" runat="server"></asp:TextBox>
            </td>
            <td>
                <asp:Button ID="Button5" runat="server" Text="Thêm" OnClick="Button5_Click1" />
                <asp:Label ID="Label14" runat="server"></asp:Label>
            </td>
            <td></td>
        </tr>
        <tr>
            <td>
                <asp:Label ID="Label10" runat="server" Text="Tên khoa"></asp:Label>
            </td>
            <td>
                <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
            </td>
            <td>
                <asp:Button ID="Button6" runat="server" Text="Sửa" OnClick="Button6_Click" />
            </td>
        </tr>
        <tr>
            <td></td>
<td>&nbsp;</td>
<td>
    <asp:Button ID="Button8" runat="server" Text="Đặt lại" />
            </td>
        </tr>
                
    </table>
    <asp:GridView ID="GridView2" runat="server" Width="960px" OnSelectedIndexChanged="GridView2_SelectedIndexChanged" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None">
 
        <AlternatingRowStyle BackColor="White" />
 
        <Columns>
                    <asp:BoundField DataField="MaKhoa" HeaderText="Mã Khoa" />
                    <asp:BoundField DataField="TenKhoa" HeaderText="Tên Khoa" />
                    <asp:CommandField ShowSelectButton="True" />
                </Columns>
        <EditRowStyle BackColor="#2461BF" />
        <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
        <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
        <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
        <RowStyle BackColor="#EFF3FB" />
        <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
        <SortedAscendingCellStyle BackColor="#F5F7FB" />
        <SortedAscendingHeaderStyle BackColor="#6D95E1" />
        <SortedDescendingCellStyle BackColor="#E9EBEF" />
        <SortedDescendingHeaderStyle BackColor="#4870BE" />
        </asp:GridView>
    <br />
    <asp:Label ID="Label11" runat="server" Font-Bold="True" Text="Thông tin lớp"></asp:Label>
    <br />
    <br />
    <table>
        <tr>
            <td>
                <asp:Label ID="Label12" runat="server" Text="Mã lớp"></asp:Label>
            </td>
            <td>
                <asp:TextBox ID="TextBox2" runat="server"></asp:TextBox>
            </td>
            <td>
                <asp:Button ID="Button9" runat="server" Text="Thêm" OnClick="Button9_Click" />
              <asp:Label ID="Label13" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
    <td>
        Tên lớp</td>
    <td>
        <asp:TextBox ID="TextBox3" runat="server"></asp:TextBox>
            </td>
    <td>
        <asp:Button ID="Button10" runat="server" Text="Sửa" OnClick="Button10_Click" />
            </td>
</tr>
        <tr>
    <td>
        Sĩ số</td>
    <td>
        <asp:TextBox ID="TextBox4" runat="server"></asp:TextBox>
            </td>
    <td>
        <asp:Button ID="Button12" runat="server" Text="Đặt lại" OnClick="Button12_Click" />
            </td>
</tr>
        <tr>
    <td>
        Mã khoa</td>
    <td>
        <asp:DropDownList ID="DropDownList3" runat="server" OnSelectedIndexChanged="DropDownList3_SelectedIndexChanged">
        </asp:DropDownList>
            </td>
    <td>
        &nbsp;</td>
</tr>
    </table>
    <asp:GridView ID="GridView3" runat="server" Width="963px" AutoGenerateColumns="False" OnSelectedIndexChanged="GridView3_SelectedIndexChanged" CellPadding="4" ForeColor="#333333" GridLines="None">
          <AlternatingRowStyle BackColor="White" />
          <Columns>
                   <asp:BoundField DataField="MaLop" HeaderText="Mã lớp" />
                   <asp:BoundField DataField="TenLop" HeaderText="Tên lớp" />
                   <asp:BoundField DataField="SiSo" HeaderText="Sĩ số" />
                   <asp:BoundField DataField="MaKhoa" HeaderText="Mã Khoa" />
                   <asp:CommandField ShowSelectButton="True" />
               </Columns>
          <EditRowStyle BackColor="#2461BF" />
          <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
          <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
          <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
          <RowStyle BackColor="#EFF3FB" />
          <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
          <SortedAscendingCellStyle BackColor="#F5F7FB" />
          <SortedAscendingHeaderStyle BackColor="#6D95E1" />
          <SortedDescendingCellStyle BackColor="#E9EBEF" />
          <SortedDescendingHeaderStyle BackColor="#4870BE" />
    </asp:GridView>
    <br />
</asp:Content>
