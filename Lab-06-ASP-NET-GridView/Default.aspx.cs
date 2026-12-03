using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class StudentGrid : Page
{
    private string ConnectionString
    {
        get { return ConfigurationManager.ConnectionStrings["StudentDB"].ConnectionString; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
            BindGrid();
    }

    private void BindGrid()
    {
        using (SqlConnection con = new SqlConnection(ConnectionString))
        using (SqlDataAdapter adapter = new SqlDataAdapter(
            "SELECT StudentId, Name, Email FROM dbo.Students ORDER BY StudentId", con))
        {
            DataTable table = new DataTable();
            adapter.Fill(table);
            gvStudents.DataSource = table;
            gvStudents.DataBind();
        }
    }

    private bool ValidInput(string name, string email)
    {
        if (name.Length == 0 || email.Length == 0 ||
            name.Length > 100 || email.Length > 150)
        {
            lblMessage.Text = "Enter a valid name and email.";
            return false;
        }
        return true;
    }

    private int Execute(string sql, int? id, string name, string email)
    {
        using (SqlConnection con = new SqlConnection(ConnectionString))
        using (SqlCommand cmd = new SqlCommand(sql, con))
        {
            if (id.HasValue)
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id.Value;
            if (name != null)
                cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = name;
            if (email != null)
                cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = email;
            con.Open();
            return cmd.ExecuteNonQuery();
        }
    }

    protected void btnInsert_Click(object sender, EventArgs e)
    {
        string name = txtName.Text.Trim();
        string email = txtEmail.Text.Trim();
        if (!ValidInput(name, email)) return;

        Execute("INSERT INTO dbo.Students (Name, Email) VALUES (@Name, @Email)",
            null, name, email);
        txtName.Text = "";
        txtEmail.Text = "";
        lblMessage.Text = "Record inserted.";
        gvStudents.EditIndex = -1;
        BindGrid();
    }

    protected void gvStudents_RowEditing(object sender, GridViewEditEventArgs e)
    {
        lblMessage.Text = "";
        gvStudents.EditIndex = e.NewEditIndex;
        BindGrid();
    }

    protected void gvStudents_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        gvStudents.EditIndex = -1;
        lblMessage.Text = "";
        BindGrid();
    }

    protected void gvStudents_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        int id = Convert.ToInt32(gvStudents.DataKeys[e.RowIndex].Value);
        GridViewRow row = gvStudents.Rows[e.RowIndex];
        string name = ((TextBox)row.FindControl("editName")).Text.Trim();
        string email = ((TextBox)row.FindControl("editEmail")).Text.Trim();

        if (!ValidInput(name, email))
        {
            e.Cancel = true;
            return;
        }

        int affected = Execute("UPDATE dbo.Students SET Name=@Name, Email=@Email WHERE StudentId=@Id",
            id, name, email);
        gvStudents.EditIndex = -1;
        lblMessage.Text = affected == 1 ? "Record updated." : "Record not found.";
        BindGrid();
    }

    protected void gvStudents_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        int id = Convert.ToInt32(gvStudents.DataKeys[e.RowIndex].Value);
        int affected = Execute("DELETE FROM dbo.Students WHERE StudentId=@Id",
            id, null, null);
        gvStudents.EditIndex = -1;
        lblMessage.Text = affected == 1 ? "Record deleted." : "Record not found.";
        BindGrid();
    }
}
