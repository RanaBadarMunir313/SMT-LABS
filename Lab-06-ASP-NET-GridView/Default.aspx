<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="StudentGrid" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <title>Lab 06 - Student Records</title>
    <style>
        body { font-family: Arial, sans-serif; margin: 30px; color: #222; }
        input { margin: 5px 8px 5px 0; padding: 5px; }
        table { border-collapse: collapse; margin-top: 12px; }
        th, td { padding: 8px; border: 1px solid #aaa; text-align: left; }
        th { background-color: #eee; }
        .message { display: block; margin: 10px 0; }
    </style>
</head>
<body>
<form id="form1" runat="server">
    <h2>Student Records</h2>
    <asp:Label runat="server" AssociatedControlID="txtName" Text="Name:" />
    <asp:TextBox ID="txtName" runat="server" MaxLength="100" />
    <asp:Label runat="server" AssociatedControlID="txtEmail" Text="Email:" />
    <asp:TextBox ID="txtEmail" runat="server" MaxLength="150" />
    <asp:Button ID="btnInsert" runat="server" Text="Insert" OnClick="btnInsert_Click" />
    <asp:Label ID="lblMessage" runat="server" CssClass="message" />
    <asp:GridView ID="gvStudents" runat="server" AutoGenerateColumns="False"
        DataKeyNames="StudentId" EmptyDataText="No student records."
        OnRowEditing="gvStudents_RowEditing"
        OnRowCancelingEdit="gvStudents_RowCancelingEdit"
        OnRowUpdating="gvStudents_RowUpdating"
        OnRowDeleting="gvStudents_RowDeleting">
        <Columns>
            <asp:BoundField DataField="StudentId" HeaderText="ID" ReadOnly="True" />
            <asp:TemplateField HeaderText="Name">
                <ItemTemplate><%#: Eval("Name") %></ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="editName" runat="server" Text='<%# Bind("Name") %>' MaxLength="100" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Email">
                <ItemTemplate><%#: Eval("Email") %></ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="editEmail" runat="server" Text='<%# Bind("Email") %>' MaxLength="150" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:CommandField ShowEditButton="True" HeaderText="Edit / Update" />
            <asp:TemplateField HeaderText="Delete">
                <ItemTemplate>
                    <asp:LinkButton ID="btnDelete" runat="server" Text="Delete"
                        CommandName="Delete" CausesValidation="False"
                        OnClientClick="return confirm('Delete this student?');" />
                </ItemTemplate>
                <EditItemTemplate></EditItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
</form>
</body>
</html>
