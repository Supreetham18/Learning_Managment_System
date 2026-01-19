<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="StudRegistation.aspx.cs" Inherits="FLMWebFormsApp.StudRegistation" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        .auto-style1 {
            width: 100%;
        }
        .auto-style2 {
            text-align: right;
        }
        .auto-style3 {
            text-align: left;
        }
        .auto-style4 {
            text-align: right;
            height: 42px;
        }
        .auto-style5 {
            text-align: left;
            height: 42px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
        </div>
        <table class="auto-style1">
            <tr>
                <td colspan="2" style="text-align: center">
                    <asp:Label ID="Label2" runat="server" Font-Bold="True" Font-Size="Medium" ForeColor="#0066FF" Text="Student Registation"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="auto-style2">Student Name: </td>
                <td class="auto-style3">
                    <asp:TextBox ID="TxtStudName" runat="server"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="TxtStudName" ErrorMessage="Student name is mandatory" ForeColor="Red"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td class="auto-style2">Email Id(used fo login):</td>
                <td class="auto-style3">
                    <asp:TextBox ID="TxtEmail" runat="server" TextMode="Email"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="TxtEmail" ErrorMessage=" Email is mandatory" ForeColor="Red"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td class="auto-style2">Password:</td>
                <td class="auto-style3">
                    <asp:TextBox ID="TxtPassword" runat="server" TextMode="Password"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="TxtPassword" ErrorMessage="Password is must" ForeColor="Red"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td class="auto-style2">Re-enter Password:</td>
                <td class="auto-style3">
                    <asp:TextBox ID="TxtRePassword" runat="server" TextMode="Password"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="TxtRePassword" ErrorMessage="Re-enter password" ForeColor="Red"></asp:RequiredFieldValidator>
                    <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToCompare="TxtPassword" ControlToValidate="TxtRePassword" ErrorMessage="Password doesnot match" ForeColor="Red"></asp:CompareValidator>
                </td>
            </tr>
            <tr>
                <td class="auto-style2">Gender:</td>
                <td class="auto-style3">
                    <asp:RadioButton ID="RbtMale" runat="server" Checked="True" GroupName="Gender" Text="MALE" />
                    <asp:RadioButton ID="RbtFemale" runat="server" GroupName="Gender" Text="FEMALE" />
                </td>
            </tr>
            <tr>
                <td class="auto-style4">Mobile:</td>
                <td class="auto-style5">
                    <asp:TextBox ID="TxtMobile" runat="server" MaxLength="10" TextMode="Number"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="TxtMobile" ErrorMessage="mobile is mandatory"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td class="auto-style2">State:</td>
                <td class="auto-style3">
                    <asp:DropDownList ID="DdlState" runat="server" AutoPostBack="True" Height="37px" OnSelectedIndexChanged="DdlState_SelectedIndexChanged" Width="231px">
                        <asp:ListItem Value="0">Select a state </asp:ListItem>
                        <asp:ListItem Value="1">Telangana</asp:ListItem>
                        <asp:ListItem Value="2">Karnataka</asp:ListItem>
                        <asp:ListItem Value="3">AP</asp:ListItem>
                        <asp:ListItem Value="4">TN</asp:ListItem>
                        <asp:ListItem Value="5">Kerala</asp:ListItem>
                        <asp:ListItem Value="6">MH</asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td class="auto-style2">City:</td>
                <td class="auto-style3">
                    <asp:DropDownList ID="DdlCity" runat="server" Height="16px" Width="241px">
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td class="auto-style2">Addresss:</td>
                <td class="auto-style3">
                    <asp:TextBox ID="TxtAddress" runat="server" Height="173px" TextMode="MultiLine" Width="385px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="auto-style2">Date of Birth:</td>
                <td class="auto-style3">
                    <asp:Calendar ID="CalDOB" runat="server" BackColor="White" BorderColor="#999999" CellPadding="4" DayNameFormat="Shortest" Font-Names="Verdana" Font-Size="8pt" ForeColor="Black" Height="180px" OnSelectionChanged="CalDob_SelectionChanged" Visible="False" Width="200px">
                        <DayHeaderStyle BackColor="#CCCCCC" Font-Bold="True" Font-Size="7pt" />
                        <NextPrevStyle VerticalAlign="Bottom" />
                        <OtherMonthDayStyle ForeColor="#808080" />
                        <SelectedDayStyle BackColor="#666666" Font-Bold="True" ForeColor="White" />
                        <SelectorStyle BackColor="#CCCCCC" />
                        <TitleStyle BackColor="#999999" BorderColor="Black" Font-Bold="True" />
                        <TodayDayStyle BackColor="#CCCCCC" ForeColor="Black" />
                        <WeekendDayStyle BackColor="#FFFFCC" />
                    </asp:Calendar>
&nbsp;<asp:Label ID="LblDob" runat="server" ForeColor="#66FF33" Visible="False"></asp:Label>
                    <asp:LinkButton ID="LinkButton1" runat="server" OnClick="LinkButton1_Click">Click Here</asp:LinkButton>
                </td>
            </tr>
            <tr>
                <td class="auto-style2">Upload you photo:</td>
                <td class="auto-style3">
                    <asp:FileUpload ID="FileStudphoto" runat="server" />
                    <asp:Image ID="ImgPhoto" runat="server" Width="71px" />
                    <asp:Button ID="BtnUpload" runat="server" OnClick="BtnUpload_Click" Text="Upload" />
                </td>
            </tr>
            <tr>
                <td class="auto-style2">Select the course</td>
                <td class="auto-style3">
                    <asp:DropDownList ID="DdlCourse" runat="server" Height="25px" Width="231px">
                        <asp:ListItem Value="0">Select your Course</asp:ListItem>
                        <asp:ListItem Value="1">.NET Full Stack</asp:ListItem>
                        <asp:ListItem Value="2">Java Developer</asp:ListItem>
                        <asp:ListItem Value="3">AI/ML</asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td class="auto-style2">
                    <asp:Label ID="LblError" runat="server" ForeColor="Red"></asp:Label>
                </td>
                <td class="auto-style3">
                    <asp:Button ID="BtnRegistor" runat="server" OnClick="BtnRegistor_Click" Text="Register" />
                </td>
            </tr>
            <tr>
                <td class="auto-style2">&nbsp;</td>
                <td>&nbsp;</td>
            </tr>
        </table>
    </form>
</body>
</html>
