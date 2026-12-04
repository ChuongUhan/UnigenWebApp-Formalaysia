Imports System.data
Partial Class EnterNewWO
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Try

                Dim dsCustomer As System.Data.DataSet
                dsCustomer = CustomerDB.GetCustomer()
                ddlCustomer.DataSource = dsCustomer.Tables("ActiveCustomer")
                ddlCustomer.DataValueField = "CustomerCode"
                ddlCustomer.DataTextField = "CustomerName"
                ddlCustomer.DataBind()
                ddlCustomer.SelectedIndex = 0


                txtSdate.Text = Date.Today

                txtDueDate.Text = Date.Today.AddDays(7)

                Dim TClass As System.Data.DataTable
                TClass = WOWIP.GetOrderClass
                ddlClass.DataSource = TClass
                ddlClass.DataValueField = "ClassID"
                ddlClass.DataTextField = "ClassName"
                ddlClass.DataBind()
                ddlClass.SelectedIndex = 0
            Catch ex As Exception
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx", False)
            End Try

        End If
    End Sub


    Protected Sub ddlCustomer_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlCustomer.SelectedIndexChanged
        Response.Write(ddlCustomer.SelectedValue)
        Dim dsCustAssy As DataSet
        dsCustAssy = CustomerDB.GetdsAssemblyByCustomer(ddlCustomer.SelectedValue)
        ViewState("CustAssy") = dsCustAssy

        ddlAssy.DataSource = dsCustAssy.Tables("AssemblyByCustomer")
        ddlAssy.DataValueField = "AssemblyNO"
        ddlAssy.DataTextField = "AssemblyNO"
        ddlAssy.DataBind()
        ddlAssy.SelectedIndex = 0
        txtDescription.Text = ""
        lblRev.Text = ""

    End Sub

    Protected Sub ddlAssy_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlAssy.SelectedIndexChanged
        Dim dsCustAssy As DataSet
        Dim dsRoute As DataSet
        dsCustAssy = CType(ViewState("CustAssy"), DataSet)
        txtDescription.Text = dsCustAssy.Tables("AssemblyByCustomer").Rows(ddlAssy.SelectedIndex)("AssyDescription")
        If dsCustAssy.Tables("AssemblyByCustomer").Rows(ddlAssy.SelectedIndex).IsNull("AssemblyRev") Then
            lblRev.Text = ""

        Else
            lblRev.Text = dsCustAssy.Tables("AssemblyByCustomer").Rows(ddlAssy.SelectedIndex)("AssemblyRev")

        End If
        Dim AssyNO As String
        AssyNO = dsCustAssy.Tables("AssemblyByCustomer").Rows(ddlAssy.SelectedIndex)("AssemblyNO")
        dsRoute = CustomerDB.GetdsAssemblyRouteByByAssemblyNO(AssyNO)
        gvToute.DataSource = dsRoute
        gvToute.DataBind()

    End Sub

    Protected Sub btnSubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSubmit.Click

    End Sub
End Class
