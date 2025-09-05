<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="MvcApplication1.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        .auto-style1 {
            width: 194px;
        }
        .auto-style2 {
            height: 41px;
        }
        .auto-style3 {
            height: 44px;
        }
        .auto-style4 {
            width: 182px;
        }
        .auto-style5 {
            height: 36px;
        }
        .auto-style6 {
            width: 182px;
            height: 36px;
        }
        .auto-style7 {
            height: 41px;
            width: 268435488px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <asp:MultiView ID="multiViewEmployee" runat="server">
            <asp:View ID="personelDetails" runat="server">
                <table style="border:2px solid black"> 
                    <tr>
                        <td colspan="2">
                            <h2>Step-1 Personal Details</h2>
                        </td>
                    </tr>
                    <tr>
                        <td>First Name </td>
                        <td class="auto-style1">
                            <asp:TextBox ID="txtFirstName" runat="server"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>Last Name </td>
                        <td class="auto-style1">
                            <asp:TextBox ID="txtLastName" runat="server"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>Gender</td>
                        <td class="auto-style1">
                            <asp:DropDownList ID="ddlGender" runat="server">
                                <asp:ListItem Text="Male" Value="Male" ></asp:ListItem>
                                <asp:ListItem Text="Female" Value="Female"></asp:ListItem>
                                <asp:ListItem Text="Transient" Value="Transient"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" style="text-align:right" class="auto-style3">
                            <asp:Button ID="btnGoToStep2" runat="server" Text="Step 2 >>" />
                        </td>
                    </tr>
                </table>
            </asp:View>
            <asp:View ID="contactDetails" runat="server">
                <table style="border:2px solid black"> 
                    <tr>
                        <td colspan="2">
                            <h2>Step-2 Contact Details</h2>
                        </td>
                    </tr>
                    <tr>
                        <td>Email Address </td>
                        <td>
                            <asp:TextBox ID="txtEmail" runat="server"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>Mobile No </td>
                        <td>
                            <asp:TextBox ID="txtMobile" runat="server"></asp:TextBox>
                        </td>
                    </tr>

                    <tr>
                        <td colspan="2" style="text-align:left" class="auto-style2">
                            <asp:Button ID="btnBackToStep1" runat="server" Text="<< Step 1 " />
                        </td>
                         <td colspan="2" style="text-align:right" class="auto-style7">
                            <asp:Button ID="btnGoToStep3" runat="server" Text=" Step>> 3 " Width="101px" />
                        </td>
                    </tr>
                </table>
            </asp:View>
            <asp:View ID="viewSummary" runat="server">
                  <table style="border:1px solid black">
                <tr>
                    <td colspan="2"><h2>Step 3 - Summary</h2></td>
                </tr>
                <tr>
                    <td colspan="2"><h3>Personal Details</h3></td>
                </tr>
                <tr>
                    <td>First Name</td>
                    <td class="auto-style4">
                        :<asp:Label ID="lblFirstName" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>Last Name</td>
                    <td class="auto-style4">
                        :<asp:Label ID="lblLastName" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>Gender</td>
                    <td class="auto-style4">
                        :<asp:Label ID="lblGender" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td colspan="2"><h3>Contact Details</h3></td>
                </tr>
                <tr>
                    <td>Email Address</td>
                    <td class="auto-style4">
                        :<asp:Label ID="lblEmail" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>Mobile Number</td>
                    <td class="auto-style4">
                        :<asp:Label ID="lblMobile" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style5">
                        <asp:Button ID="Button1" runat="server" Text="<< Step 2" 
                            onclick="Button1_Click" />
                    </td>
                    <td style="text-align:right" class="auto-style6">
                        <asp:Button ID="Button2" runat="server" Text="Submit " 
                            onclick="Button2_Click" />
                    </td>
                </tr>
            </table>
            </asp:View>

        </asp:MultiView>

    </form>
</body>
</html>

