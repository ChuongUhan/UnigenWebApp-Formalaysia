Imports System.data


Partial Class Pure83lvlWIP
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

    Protected Sub txtWO_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtWO.TextChanged
        If IsPostBack Then
            Try
                If txtWO.Text.Trim <> "" Then
                    For i As Integer = 0 To lstSN.Items.Count - 1
                        If lstSN.Items(i).Value = txtWO.Text.Trim Then
                            MessageBox("Duplicated entry!")
                            txtWO.Text = ""
                            txtWO.Focus()
                            Exit Sub
                        End If
                    Next
                    lstSN.Items.Add(txtWO.Text.Trim)
                    lblCnt.Text = lstSN.Items.Count
                    txtWO.Text = ""
                    txtWO.Focus()
                End If
            Catch ex As Exception
                MessageBox(ex.Message)
            End Try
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
        Dim dsWIp As DataSet

        Try

            Dim StrWO As String = ""
            Dim I As Integer
            For I = 0 To lstSN.Items.Count - 1
                If StrWO = "" Then
                    StrWO = lstSN.Items(0).ToString
                Else
                    StrWO = StrWO & "," & lstSN.Items.Item(I).ToString
                End If
            Next
            dsWIp = WOWIP.dsPure83_Progress(StrWO)

            GVWIP.DataSource = dsWIp.Tables(0)
            GVWIP.DataBind()

        Catch ex As Exception
            Session("Exception") = ex
            Response.Redirect("ErrorPage.aspx", False)
        End Try
    End Sub

    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        Response.Redirect("DataHome.aspx", False)
    End Sub


    Protected Sub btnExport_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnExport.Click
        If GVWIP.Rows.Count > 0 Then
            Exportexcel(GVWIP, "Pure83lvl")
        End If

    End Sub

    Sub Exportexcel(ByVal MYGridViewe As System.Web.UI.WebControls.GridView, ByVal FNAME As String)


        MYGridViewe.AllowPaging = False
        MYGridViewe.AllowSorting = False
        Response.Clear()
        Dim FileName As String = "attachment;filename= " & FNAME & ".xls"
        ''  //Response.AddHeader("content-disposition", "attachment;filename=Report_"+ DateTime.Now.ToShortDateString() +".xlsx");
        ' Response.AddHeader("content-disposition", "attachment;filename=Report.xls")




        Response.Clear()
        Response.Buffer = True
        Response.AddHeader("content-disposition", FileName)

        Response.Charset = ""

        '// If you want the option to open the Excel file without saving than
        '// comment out the line below
        '// Response.Cache.SetCacheability(HttpCacheability.NoCache);


        Response.ContentEncoding = System.Text.Encoding.UTF7
        HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.GetEncoding("windows-1250")
        Response.Charset = ""
        Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"



        '//Response.ContentType = "application/vnd.xls";

        Dim stringWrite As System.IO.StringWriter = New System.IO.StringWriter()
        Dim htmlWrite As System.Web.UI.HtmlTextWriter = New HtmlTextWriter(stringWrite)

        For Each r As GridViewRow In MYGridViewe.Rows

            If r.RowType = DataControlRowType.DataRow Then
                For columnIndex As Integer = 0 To r.Cells.Count - 1

                    r.Cells(columnIndex).Attributes.Add("class", "tex")
                Next
            End If
        Next

        MYGridViewe.RenderControl(htmlWrite)

        '  Dim style As String = "@&lt;style> .text { mso-number-format:\@; } </style> "
        Dim style As String = "<style> .text { mso-number-format:\@; } </style>"

        Response.Write(style)
        Response.Write(stringWrite.ToString())
        Response.Flush()
        Response.End()

    End Sub
    Public Overrides Sub VerifyRenderingInServerForm(ByVal control As System.Web.UI.Control)
        '---  MyBase.VerifyRenderingInServerForm(control)
    End Sub

End Class
