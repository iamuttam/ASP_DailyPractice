<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="MyFirstApp.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
             <asp:TextBox ID="textBox1" runat="server" />
          <asp:Button ID="Button1" runat="server" Text="Click Me" ForeColor="Red" />
            <br />
          <!--  <input type="text" name="textBox2" />
            <input type="submit" name="submit" value="Click Me" />-->
        </div>
    </form>
</body>
</html>
