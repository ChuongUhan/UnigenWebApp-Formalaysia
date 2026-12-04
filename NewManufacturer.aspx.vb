
Partial Class NewManufacturer
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then



            Dim dsmfger As System.Data.DataSet
            dsmfger = ReceivingDB.GetManufacturer
            ViewState("Mfger") = dsmfger
            gvMfger.DataSource = dsmfger.Tables(0)
            gvMfger.DataBind()
        End If
    End Sub

    Protected Sub btnAdd_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        If IsPostBack Then
            Try



               
                ReceivingDB.InsertManufacturer(txtMfger.Text.ToUpper.Trim)
                '    Response.Write(txtSupplier.Text)

                Dim dsmfger As System.Data.DataSet
                dsmfger = ReceivingDB.GetManufacturer
                ViewState("Mfger") = dsmfger
                gvMfger.DataSource = dsmfger.Tables(0)
                gvMfger.DataBind()

                txtMfger.Text = ""
                txtMfger.Focus()
            Catch ex As Exception
                MessageBox(ex.Message)

            End Try
        End If
    End Sub


    Private Sub MessageBox(ByVal strMsg As String)

        ' generate a popup message using javascript alert function
        ' dumped into a label with the string argument passed in
        ' to supply the alert box text
        Dim lbl As New Label
        lbl.Text = "<script language='javascript'>" & Environment.NewLine _
        & "window.alert(" & "'" & strMsg & "'" & ")</script>"

        ' add the label to the page to display the alert
        Page.Controls.Add(lbl)

    End Sub
    Protected Sub gvMfger_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvMfger.PageIndexChanging



        gvMfger.DataSource = CType(ViewState("Mfger"), System.Data.DataSet).Tables(0)
        gvMfger.PageIndex = e.NewPageIndex
        gvMfger.DataBind()



    End Sub
End Class
