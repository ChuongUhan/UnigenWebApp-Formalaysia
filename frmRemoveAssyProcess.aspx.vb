Imports System.data
Partial Class frmRemoveAssyProcess
    Inherits System.Web.UI.Page


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Try

                Dim dsCustAssy As DataSet
                dsCustAssy = AssemblyDB.dsAllAssyNo
                ViewState("AllAssyNo") = dsCustAssy

                ddlAssy.DataSource = dsCustAssy.Tables("AllAssyNo")
                ddlAssy.DataValueField = "AssemblyNO"
                ddlAssy.DataTextField = "AssemblyNO"
                ddlAssy.DataBind()
                ddlAssy.SelectedIndex = 0
                txtDescription.Text = ""
                lblRev.Text = ""
            Catch ex As Exception
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx", False)
            End Try

        End If

    End Sub

    Protected Sub ddlAssy_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlAssy.SelectedIndexChanged
        If IsPostBack Then



            Dim dsCustAssy As DataSet
            Dim dsRoute As DataSet
            dsCustAssy = CType(ViewState("AllAssyNo"), DataSet)
            txtDescription.Text = dsCustAssy.Tables("AllAssyNo").Rows(ddlAssy.SelectedIndex)("AssyDescription")
            If dsCustAssy.Tables("AllAssyNo").Rows(ddlAssy.SelectedIndex).IsNull("AssemblyRev") Then
                lblRev.Text = ""
            Else
                lblRev.Text = dsCustAssy.Tables("AllAssyNo").Rows(ddlAssy.SelectedIndex)("AssemblyRev")
            End If
            Dim AssyNO As String
            AssyNO = dsCustAssy.Tables("AllAssyNo").Rows(ddlAssy.SelectedIndex)("AssemblyNO")
            dsRoute = CustomerDB.GetdsAssemblyRouteByByAssemblyNO(AssyNO)
            gvToute.DataSource = dsRoute
            gvToute.DataBind()
        End If
    End Sub

    Protected Sub btnSubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSubmit.Click
        If IsPostBack Then


            Try
                AssemblyDB.DeleteAssemblyProcess(ddlAssy.SelectedValue)



                'Dim dsCustAssy As DataSet
                'dsCustAssy = AssemblyDB.dsAllAssyNo
                'ViewState("AllAssyNo") = dsCustAssy

                Response.Redirect("DataHome.aspx", False)


            Catch ex As Exception
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx", False)
            End Try
        End If
    End Sub

    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        Response.Redirect("DataHome.aspx", False)
    End Sub
End Class
