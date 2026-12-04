Imports System.data
Partial Class IssueRMA
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then

            Try

                txtDate.Text = Date.Today.ToShortDateString

                Dim dsRMAType As DataSet
                dsRMAType = RmaDB.GetRMATYPE()
                ViewState("RMAType") = dsRMAType.Tables(0)



                Dim dsSale As DataSet

                dsSale = RmaDB.GetSaleMan()
                ddlSaleMan.DataSource = dsSale.Tables(0)

                ddlSaleMan.DataValueField = "SaleManID"
                ddlSaleMan.DataTextField = "SaleMan"
                ddlSaleMan.DataBind()



                Dim dsRMA_ISS As DataSet

                dsRMA_ISS = RmaDB.GetRMA_ISS_Template
                GVRMADetail.DataSource = dsRMA_ISS.Tables(0)
                GVRMADetail.DataBind()
            Catch ex As Exception
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx", False)
            End Try
        End If
    End Sub

    Protected Sub GVRMADetail_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GVRMADetail.RowDataBound

        If e.Row.RowType = DataControlRowType.DataRow Then

            Dim myDllRMATYPE As New System.Web.UI.WebControls.DropDownList
            myDllRMATYPE = CType(e.Row.FindControl("ddlReturnType"), System.Web.UI.WebControls.DropDownList)

            myDllRMATYPE.DataSource = CType(ViewState("RMAType"), System.Data.DataTable)
            myDllRMATYPE.DataValueField = "RMATypeID"
            myDllRMATYPE.DataTextField = "RMA Type"
            myDllRMATYPE.DataBind()

        End If

    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            For Each row As GridViewRow In GVRMADetail.Rows
                Dim saleNO As String
                saleNO = CType(CType(row.FindControl("txtSale"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text.ToUpper.Trim
                Dim ReturnTypevalue As Integer
                ReturnTypevalue = CType(CType(row.FindControl("ddlReturnType"), System.Web.UI.WebControls.DropDownList), System.Web.UI.WebControls.DropDownList).SelectedValue
                If Len(saleNO) > 0 And ReturnTypevalue = 0 Then
                    lblError.Text = "Missing return type!"
                    Exit Sub
                Else
                    lblError.Text = ""
                End If
            Next

            For Each row As GridViewRow In GVRMADetail.Rows
                Dim saleNO As String
                saleNO = CType(CType(row.FindControl("txtSale"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text.Trim
                Dim ReturnType As String
                ReturnType = CType(CType(row.FindControl("ddlReturnType"), System.Web.UI.WebControls.DropDownList), System.Web.UI.WebControls.DropDownList).SelectedItem.Text.Trim
                Dim ReturnReason As String
                ReturnReason = CType(CType(row.FindControl("txtReturnReason"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text.Trim

                If Len(saleNO.Trim) > 0 Then
                    RmaDB.InsertRMA_ISSUED(txtRMA.Text.Trim.ToUpper, saleNO, ddlSaleMan.SelectedItem.Text, ReturnType, ReturnReason, txtDate.Text.Trim, "philip")
                End If
            Next

        Catch ex As Exception
            Session("Exception") = ex
            Response.Redirect("ErrorPage.aspx", False)
        End Try



    End Sub
End Class
