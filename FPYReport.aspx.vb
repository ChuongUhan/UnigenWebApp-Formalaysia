
Partial Class FPYReport
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Try

                Dim dsCustomer As System.Data.DataSet
                dsCustomer = CustomerDB.GetActiveCustomer()
                ddlCustomer.DataSource = dsCustomer.Tables("ActiveCustomer")
                ddlCustomer.DataValueField = "CustomerCode"
                ddlCustomer.DataTextField = "CustomerName"
                ddlCustomer.DataBind()
                ddlCustomer.SelectedIndex = 0
            Catch ex As Exception
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx", False)
            End Try

        End If
    End Sub
End Class
