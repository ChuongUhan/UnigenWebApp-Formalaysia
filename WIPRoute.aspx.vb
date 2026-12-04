Imports System.Data
Imports System.Data.SqlClient
Partial Class WIPRoute
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub


    Protected Sub DDLCustomer_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles DDLCustomer.SelectedIndexChanged
        If IsPostBack Then

            'Response.Write(DDLCustomer.SelectedValue)
            Try


                DDLAssembly.DataSource = WOWIP.GetCustomerAssembly(DDLCustomer.SelectedValue)

                DDLAssembly.DataTextField = "AssyRev"
                DDLAssembly.DataValueField = "AssemblyID"

                DDLAssembly.DataBind()
                ViewState("CustomerAssyCollection") = WOWIP.GetCustomerAssembly(DDLCustomer.SelectedValue)



            Catch ex As Exception
                Throw ex
            End Try
        End If


    End Sub

    Protected Sub Page_Error(ByVal sender As Object, _
     ByVal e As System.EventArgs) Handles Me.Error
        Dim ex As Exception
        ex = Server.GetLastError
        Session("Exception") = ex
        Response.Redirect("ErrorPage.aspx")
    End Sub

    Protected Sub DDLAssembly_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles DDLAssembly.SelectedIndexChanged

        If IsPostBack Then
            lblAssemblyName.Text = CType(ViewState("CustomerAssyCollection"), DataTable).Rows(DDLAssembly.SelectedIndex).Item(2)

            ChkProcess.DataSource = WOWIP.GetAssyProcess(DDLAssembly.SelectedValue)

            ChkProcess.DataTextField = "ProcessName"
            ChkProcess.DataValueField = "ProcessID"

            ChkProcess.DataBind()
        End If


    End Sub

    Protected Sub BtnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnSave.Click
        Dim i As Integer
        If IsPostBack Then
            For i = 0 To ChkProcess.Items.Count - 1
                If ChkProcess.Items(i).Selected Then
                    Response.Write(ChkProcess.Items(i).Text)
                    Response.Write(ChkProcess.Items(i).Value & "<br>")
                End If

            Next
        End If

    End Sub

  
End Class
