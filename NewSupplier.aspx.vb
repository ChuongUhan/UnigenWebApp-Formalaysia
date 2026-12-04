Imports System.Data
Imports System.Data.SqlClient

Partial Class NewSupplier
    Inherits System.Web.UI.Page

    Private Property CurrentSearchText As String
        Get
            If ViewState("CurrentSearchText") Is Nothing Then
                Return ""
            End If
            Return ViewState("CurrentSearchText").ToString()
        End Get
        Set(ByVal value As String)
            ViewState("CurrentSearchText") = value
        End Set
    End Property

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            CurrentSearchText = ""
            Page.Form.DefaultButton = btnSearch.UniqueID
            BindSupplier(CurrentSearchText)
        End If
    End Sub

    Private Sub BindSupplier(ByVal keyword As String)
        Dim dt As New DataTable()

        Using conn As New SqlConnection(DataConnection.GetConnectionString)
            Using cmd As New SqlCommand("dbo.SP_SearchSupplier", conn)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.Add("@Supplier", SqlDbType.NVarChar, 75).Value = keyword.Trim()

                Using da As New SqlDataAdapter(cmd)
                    da.Fill(dt)
                End Using
            End Using
        End Using

        gvSupplier.DataSource = dt
        gvSupplier.DataBind()
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnSearch.Click
        CurrentSearchText = txtSearch.Text.Trim()
        gvSupplier.PageIndex = 0
        BindSupplier(CurrentSearchText)
    End Sub

    Protected Sub btnAdd_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        If Not Page.IsValid Then Exit Sub

        Dim result As Integer = 0
        Dim supplierName As String = txtSupplier.Text.Trim().ToUpper()

        If supplierName = "" Then Exit Sub

        Try
            Using conn As New SqlConnection(DataConnection.GetConnectionString)
                Using cmd As New SqlCommand("dbo.SP_AddSupplier", conn)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.Add("@Supplier", SqlDbType.NVarChar, 75).Value = supplierName

                    conn.Open()
                    result = Convert.ToInt32(cmd.ExecuteScalar())
                End Using
            End Using

            If result = 1 Then
                txtSupplier.Text = ""
                BindSupplier(CurrentSearchText)
                ClientScript.RegisterStartupScript(Me.GetType(), "add_ok", "alert('Add Supplier successfully');", True)
            ElseIf result = -1 Then
                ClientScript.RegisterStartupScript(Me.GetType(), "add_exists", "alert('Supplier already exists');", True)
            Else
                ClientScript.RegisterStartupScript(Me.GetType(), "add_fail", "alert('Add Supplier failed');", True)
            End If

        Catch ex As Exception
            ClientScript.RegisterStartupScript(Me.GetType(), "add_error", "alert('Error: " & ex.Message.Replace("'", "\'") & "');", True)
        End Try
    End Sub

    Protected Sub gvSupplier_RowDeleting(ByVal sender As Object, ByVal e As GridViewDeleteEventArgs) Handles gvSupplier.RowDeleting

        Try
            Dim supplierID As Integer = Convert.ToInt32(gvSupplier.DataKeys(e.RowIndex).Values("SupplierID"))

            Using conn As New SqlConnection(DataConnection.GetConnectionString)
                Using cmd As New SqlCommand("dbo.SP_DeleteSupplier", conn)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.Add("@SupplierID", SqlDbType.Int).Value = supplierID

                    conn.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            If gvSupplier.PageIndex > 0 AndAlso gvSupplier.Rows.Count = 1 Then
                gvSupplier.PageIndex = gvSupplier.PageIndex - 1
            End If

            BindSupplier(CurrentSearchText)
            ClientScript.RegisterStartupScript(Me.GetType(), "delete_ok", "alert('Delete Supplier successfully');", True)

        Catch ex As Exception
            ClientScript.RegisterStartupScript(Me.GetType(), "delete_error", "alert('Delete failed: " & ex.Message.Replace("'", "\'") & "');", True)
        End Try
    End Sub

    Protected Sub gvSupplier_PageIndexChanging(ByVal sender As Object, ByVal e As GridViewPageEventArgs) Handles gvSupplier.PageIndexChanging
        gvSupplier.PageIndex = e.NewPageIndex
        BindSupplier(CurrentSearchText)
    End Sub

End Class