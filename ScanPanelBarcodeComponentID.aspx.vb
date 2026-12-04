Imports System.Data
Partial Class ScanPanelBarcodeComponentID
    Inherits System.Web.UI.Page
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

    Protected Sub txtPanelBarcode_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtPanelBarcode.TextChanged
        If IsPostBack Then
            Try
                If txtPanelBarcode.Text.Trim <> "" Then
                    For i As Integer = 0 To lstSN.Items.Count - 1
                        If lstSN.Items(i).Value = txtPanelBarcode.Text.Trim Then
                            MessageBox("Duplicated entry!")
                            txtPanelBarcode.Text = ""
                            txtPanelBarcode.Focus()
                            Exit Sub
                        End If
                    Next
                    lstSN.Items.Add(txtPanelBarcode.Text.Trim)
                    lblCnt.Text = lstSN.Items.Count
                    txtPanelBarcode.Text = ""
                    txtPanelBarcode.Focus()

                End If
            Catch ex As Exception
                MessageBox(ex.Message)
            End Try
        End If

    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        txtPanelBarcode.Focus()
        If Not IsPostBack Then


            MultiView1.ActiveViewIndex = 0

        End If

      
    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        If IsPostBack Then
            If lstSN.SelectedIndex > -1 Then
                lstSN.Items.Remove(lstSN.Items(lstSN.SelectedIndex))
                lblCnt.Text = lstSN.Items.Count
            Else
                MessageBox("Please select one item to remove!")

            End If

        End If
    End Sub

    Protected Sub btnSubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSubmit.Click
        If IsPostBack Then


            Try
                Dim StrWO As String = ""
                Dim t As Integer

                For I As Integer = 0 To lstSN.Items.Count - 1
                    t = (LaserBarcode.InsertPanelBarcodeComponentID(lstSN.Items.Item(I).ToString, txtComponentID.Text.Trim, StrWO, Hidden1.Value))
                    If t = 0 Then
                        Dim Literal1 As New Web.UI.WebControls.Literal
                        Literal1.Text = "Duplicated barcode not insert :" & lstSN.Items.Item(I).ToString & " <br/>"
                        PlaceHolder1.Controls.Add(Literal1)
                    End If
                Next
                lstSN.Items.Clear()
                lblCnt.Text = ""
                txtComponentID.Text = ""
                Response.Redirect("ScanPanelBarcodeComponentID.aspx", False)


            Catch ex As Exception
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx", False)
            End Try
        End If

    End Sub

    'Sub asLogin(ByVal sender As Object, ByVal e As System.EventArgs)
    '    Response.Write("dsd")
    '    
    'End Sub



    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        Response.Redirect("DataHome.aspx", False)
    End Sub

    Protected Sub Btnlogin_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Btnlogin.Click
        If Not IsPostBack Then


            Dim dsUser As System.Data.DataSet
            dsUser = UserLogin.SelectUser(TextBox1.Text.Trim)

            If dsUser.Tables(0).Rows.Count = 0 Then
                MessageBox("Failed to login!")
            Else
                Hidden1.Value = dsUser.Tables(0).Rows(0).Item(1)
                MultiView1.ActiveViewIndex += 1
            End If
        End If
    End Sub

   
    Protected Sub TextBox1_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox1.TextChanged
        If IsPostBack Then


            Dim dsUser As System.Data.DataSet
            dsUser = UserLogin.SelectUser(TextBox1.Text.Trim)

            If dsUser.Tables(0).Rows.Count = 0 Then
                TextBox1.Text = ""
                TextBox1.Focus()
                MessageBox("Failed to login!")
            Else
                Hidden1.Value = dsUser.Tables(0).Rows(0).Item(1)
                MultiView1.ActiveViewIndex += 1
            End If

        End If
    End Sub
End Class
