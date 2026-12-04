Imports System.Data
Partial Class ShowAssemblyRoute
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then
            Dim Input As String = Request.QueryString("TravellerID")
            ViewState("TravellerID") = Input
            BindGridView(ViewState("TravellerID"))
        End If

    End Sub

    Protected Sub btnClose_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Response.Write("<script language='javascript'> {self.close() }</script>")
    End Sub



    Protected Sub BindGridView(ByVal TravellerID As String)
        Try
            Dim dsRoute As System.Data.DataSet
            dsRoute = CustomerDB.GetdsAssemblyRouteByTravellerIDForDocument(TravellerID)
            Dim dt As System.Data.DataTable = dsRoute.Tables(0)
            ViewState("dt") = dt
            GVRoute.DataSource = dt
            GVRoute.DataBind()
            GVRoute.Columns(0).ItemStyle.Width = 20

            Dim dsAssemblyInstruction As System.Data.DataSet
            dsAssemblyInstruction = WOWIP.GetAssemblyInstruction(TravellerID)
            If dsAssemblyInstruction.Tables(0).Rows.Count > 0 Then
                If dsAssemblyInstruction.Tables(0).Rows(0).IsNull(0) Then
                    txtInstruction.Text = ""
                Else
                    txtInstruction.Text = "Instruction: " & dsAssemblyInstruction.Tables(0).Rows(0).Item(0)
                End If
                If dsAssemblyInstruction.Tables(0).Rows(0).IsNull(1) Then
                    txtME.Text = ""
                Else
                    txtME.Text = dsAssemblyInstruction.Tables(0).Rows(0).Item(1)
                End If

                If dsAssemblyInstruction.Tables(0).Rows(0).IsNull(2) Then
                    txtDate1.Text = ""
                Else
                    txtDate1.Text = dsAssemblyInstruction.Tables(0).Rows(0).Item(2)
                End If
            End If




        Catch ex As Exception
            Session("Exception") = ex
            Response.Redirect("ErrorPage.aspx")
        End Try
    End Sub


    Protected Sub Page_Error(ByVal sender As Object, _
     ByVal e As System.EventArgs) Handles Me.Error
        Dim ex As Exception
        ex = Server.GetLastError
        Session("Exception") = ex
        Response.Redirect("ErrorPage.aspx")
    End Sub

End Class
