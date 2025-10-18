<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="new stud.aspx.cs" Inherits="LIBRARY_MNGMT_SYSTM.new_stud" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .new {
            border: 1px solid black;
            height: 390px;
            width: 500px;
            position: relative;
            left: 400px;
            padding:10px;
        }
        .t1 {
            
            position: relative;
            left: 50px;
            margin-top: 10px;
            
            width: 200px;
            height: 25px;
            border-radius: 10px;
            border: 1px solid black;
            padding-left: 5px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="new">
        <h4 style="text-align:center;font-size:20px;">NEW STUDENT</h4>
       Enter Student ID
       <asp:TextBox ID="TextBox1" runat="server" ReadOnly="True" class="t1" style="position:relative;left:176px"></asp:TextBox>
        <br />
       Enter Student Name
       <asp:TextBox ID="TextBox2" runat="server" class="t1" style="position:relative;left:157px;"></asp:TextBox>
   <br />
    Enter Student Degree
       <asp:TextBox ID="TextBox3" runat="server" class="t1" style="position:relative;left:149px;"></asp:TextBox>
    <br />
    Enter Student Sem / Year
       <asp:TextBox ID="TextBox4" runat="server" class="t1" style="position:relative;left:126px;"></asp:TextBox>
    <br />
       Enter Student Mobile No
        <asp:TextBox ID="TextBox5" runat="server" class="t1" style="position:relative;left:126px;"></asp:TextBox>
   <br />
        Enter User Name
        <asp:TextBox ID="TextBox6" runat="server" class="t1" style="position:relative;left:176px;"></asp:TextBox>
    <br />
        Enter Password
        <asp:TextBox ID="TextBox7" runat="server" TextMode="Password" class="t1" style="position:relative;left:187px;"></asp:TextBox>
        <br />
        SELECT PIC
        <asp:FileUpload runat="server" ID="FileUpload1" class="file"/>
        <br />
          <asp:Button ID="Button2" runat="server" OnClick="Button2_Click" Text="REGISTER" style="height:30px;width:200px;position:relative;top:10px;left:150px"/>
     </div>
</asp:Content>
