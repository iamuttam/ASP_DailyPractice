<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Simple.aspx.cs" Inherits="MyFirstApp.Simple" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <%--
        <div>
             <asp:TextBox ID="textBox1" runat="server" AutoPostBack="True" TextMode="MultiLine" />
             
          <asp:Button ID="Button1" runat="server" Text="Click Me" ForeColor="Red" OnClick="Button1_Click"  />

           <br />
           

        </div>
        <div style="font-family:Arial ;color:blue">
            <fieldset>
                <legend>Gender</legend>
                <asp:RadioButton ID="MaleRadioButton" Text="Male" runat="server" GroupName="GorupName"/>
                <asp:RadioButton ID="FemaleRadioButton" Text="Female" runat="server" GroupName="GorupName" />
                <asp:RadioButton ID="UnknownRadioButton" Text="Trangender" runat="server" GroupName="GorupName" />
                <br />
                <br />
                <br /><br />
            </fieldset>
       </div>
        <div>
            <fieldset>
                <legend>Qualification</legend>
                <asp:CheckBox ID="GraduateCheckBox" Text="Graduate" runat="server" />
                <asp:CheckBox ID="PostGraduateCheckBox" Text="PostGraduate" runat="server" />
                <asp:CheckBox ID="DoctrateCheckBox" Text="Doctrate" runat="server" />

            </fieldset>
        </div>
        <div>
            <asp:HyperLink ID="HyperLink1" runat="server"  NavigateUrl="https://www.facebook.com" Text="Facebook">facebook</asp:HyperLink>

        </div>
        <div>
            <fieldset>
                <legend>Qualification<br />
                </legend>
                <asp:CheckBoxList ID="CheckBoxList1" runat="server" BorderStyle="Solid" RepeatDirection="Horizontal">
                    <asp:ListItem Text="Diploma" Value="1"></asp:ListItem>
                    <asp:ListItem Text="Graduate" Value="2"></asp:ListItem>
                    <asp:ListItem Text="Post Graduation" Value="3"></asp:ListItem>
                    <asp:ListItem Text="Doctrate" Enabled="false" Value="4"></asp:ListItem>              

                </asp:CheckBoxList>
            </fieldset>
        </div>

        <asp:Button ID="Button2" runat="server" Text="Submit" OnClick="Button2_Click" />
        <asp:Button ID="Button3" runat="server" style="margin-left: 17px" Text="Select All" OnClick="Button3_Click" />
        <asp:Button ID="Button4" runat="server" style="margin-left: 17px" Text="UnSelect" OnClick="Button4_Click" />
        <br />
        <br />
        <asp:FileUpload ID="FileUpload1" runat="server" Height="22px" style="margin-bottom: 0px" Width="202px" BackColor="#FFFFCC" BorderColor="#FF3399" ForeColor="#66CCFF" />

        <asp:Button ID="btnUpload" runat="server" OnClick="Button5_Click" style="margin-left: 12px" Text="Upload" Width="81px" />    <br />
        <asp:Label ID="lblMessage" runat="server" Font-Bold="true"></asp:Label>
        <br />    <br />
       --%>
       
        <br />
        <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
        <asp:ImageButton ID="ImageButton1" runat="server" Height="25px" ImageUrl="~/Images/calendar.png" OnClick="ImageButton1_Click" style="margin-right: 0px" Width="31px" />    
        <br />

        <asp:Calendar ID="Calendar1" runat="server" BackColor="#FFFFCC" BorderColor="#FFCC66" BorderWidth="1px" DayNameFormat="Shortest" Font-Names="Verdana" Font-Size="8pt" ForeColor="#663399" Height="200px" OnSelectionChanged="Calendar1_SelectionChanged" ShowGridLines="True" Width="220px">
            <DayHeaderStyle BackColor="#FFCC66" Font-Bold="True" Height="1px" />
            <NextPrevStyle Font-Size="9pt" ForeColor="#FFFFCC" />
            <OtherMonthDayStyle ForeColor="#CC9966" />
            <SelectedDayStyle BackColor="#CCCCFF" Font-Bold="True" />
            <SelectorStyle BackColor="#FFCC66" />
            <TitleStyle BackColor="#990000" Font-Bold="True" Font-Size="9pt" ForeColor="#FFFFCC" />
            <TodayDayStyle BackColor="#FFCC66" ForeColor="White" />
         </asp:Calendar>


    </form>
    </body>
</html>
