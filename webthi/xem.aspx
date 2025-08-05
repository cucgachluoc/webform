<%@ Page Title="" Language="C#" MasterPageFile="~/sitechu.Master" AutoEventWireup="true" CodeBehind="xem.aspx.cs" Inherits="webthi.xem" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:Label ID="Label1" runat="server" Text="THÔNG TIN SINH VIÊN"></asp:Label>
    <br />
    <br />
        <table>
        
    <tr>
        <td><asp:Label ID="Label3" runat="server" Text="Mã sinh viên"></asp:Label></td>
        <td>
            <asp:TextBox ID="TexBoxMasv" runat="server" OnTextChanged="TexBoxMasv_TextChanged"></asp:TextBox>
        </td>
        
    </tr>
   
        <tr>
    <td> <asp:Label ID="Label4" runat="server" Text="Tên sinh viên"></asp:Label></td>
    <td>
        <asp:TextBox ID="TextBoxTensv" runat="server"></asp:TextBox>
            </td>
    </tr>
      <tr> 
    <td><asp:Label ID="Label5" runat="server" Text="Ngày sinh"></asp:Label></td>
    <td>
        <asp:TextBox ID="TextBoxNgaysinh" runat="server"></asp:TextBox>
       
</tr>
        <tr>
    <td> <asp:Label ID="Label6" runat="server" Text="Giới tính"></asp:Label></td>
    <td>
        <asp:TextBox ID="TextBoxGioitinh" runat="server"></asp:TextBox>
            </td>
    
</tr>
        <tr>
    <td>
        <asp:Label ID="Label7" runat="server" Text="Mã lớp"></asp:Label>
            
            </td>
    <td>
        <asp:TextBox ID="TextBoxMalop" runat="server"></asp:TextBox>
            </td>
    
</tr>
    
            <tr>
                <td>
                    <asp:Label ID="Label8" runat="server" Text="Số điện thoại"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="TextBoxSdt" runat="server"></asp:TextBox>
                </td>
            </tr>
  <tr>
    <td>
        <asp:Label ID="Label9" runat="server" Text="Đại chỉ"></asp:Label>
      </td>
    <td>
        <asp:TextBox ID="TextBoxDiachi" runat="server"></asp:TextBox>
      </td>
</tr>
        </table>
    <asp:GridView ID="GridView1" runat="server" OnSelectedIndexChanged="GridView1_SelectedIndexChanged" Width="651px" CellPadding="4" ForeColor="#333333" GridLines="None">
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
</asp:GridView>
<br />
    <asp:Button ID="Buttonxuat" runat="server" OnClick="Buttonxuat_Click" Text="Xuất File PDF" />
    <br />
</asp:Content>
