Imports System.Web.UI
Partial Class EnterWO
    Inherits System.Web.UI.Page
    Dim Year, Month As Integer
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



                'Dim mySortedList As New SortedList()
                'Dim i As Integer

                'For i = 0 To dsCustomer.Tables(0).Rows.Count - 1
                '    mySortedList.Add(dsCustomer.Tables(0).Rows(i).Item(1), dsCustomer.Tables(0).Rows(i).Item(0))
                'Next


                'mySortedList.Add("", "0001")
                'ddlCustomer.DataSource = mySortedList
                'ddlCustomer.DataValueField = "Value"
                'ddlCustomer.DataTextField = "Key"
                'ddlCustomer.DataBind()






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

    Protected Sub btnSubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSubmit.Click
        If IsPostBack Then


            Try
                Dim SnControl As Boolean
                If ddlSnControl.SelectedValue = 2 Or ddlSnControl.SelectedValue = 0 Then
                    SnControl = False
                Else
                    SnControl = True
                End If
                If ddlCustomer.SelectedIndex = 0 Then

                End If


                Select Case RBPCBA.SelectedValue

                    Case "T"
                        ViewState("SideCnt") = 1
                    Case "B"
                        ViewState("SideCnt") = 1
                    Case "T&B"
                        ViewState("SideCnt") = 2
                    Case "N/A"

                        ViewState("SideCnt") = 1
                End Select
                '  Response.Write(ddlCustomer.SelectedValue)
                If WOWIP.CheckExistingWo(txtWO.Text.Trim.ToUpper) = 0 Then
                    WOWIP.InsertNewWO(txtWO.Text.Trim.ToUpper, txtAssemblyNO.Text.Trim.ToUpper, ddlCustomer.SelectedValue, txtSdate.Text.ToString.Trim, txtQty.Text.Trim, ddlClass.SelectedValue, txtDueDate.Text.ToString.Trim, SnControl, txtUser.Text.Trim.ToUpper, txtDescription.Text.Trim.ToUpper, ViewState("SideCnt"), txtRev.Text)
                End If
                Session("ClassID") = ddlClass.SelectedValue
                Session("SideCnt") = ViewState("SideCnt")
                Session("ClassName") = ddlClass.SelectedItem.Text
                Session("SDate") = txtSdate.Text
                Session("DueDate") = txtDueDate.Text
                Session("AssyNo") = txtAssemblyNO.Text.Trim.ToUpper
                Session("WO") = txtWO.Text.Trim
                Session("Description") = txtDescription.Text.ToUpper
                Session("Qty") = txtQty.Text.Trim



                Response.Write(txtAssemblyNO.Text.Trim & " <br />")
                Response.Write(ddlClass.SelectedValue.ToString & " <br />")
                Response.Write(ViewState("SideCnt") & " <br />")


                Session("TravellerID") = txtAssemblyNO.Text.Trim + "." + ddlClass.SelectedValue.ToString + "." + CType(ViewState("SideCnt"), String)
                Response.Redirect("WebTraveller3.aspx", False)


                'Response.Redirect("WebTraveller3.aspx?WO=" & txtWO.Text.Trim, False)


            Catch ex As Exception
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx", False)
            End Try
        End If
    End Sub

 

    Protected Sub Page_Error(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Error
        Dim ex As Exception
        ex = Server.GetLastError
        Session("Exception") = ex
        Response.Redirect("ErrorPage.aspx")
    End Sub

    'Public Overloads Function SetFocus(ByVal control As System.Web.UI.Control)

    '    Dim sb As New StringBuilder()

    '    sb.Append("\r\n<script language='JavaScript'>\r\n")
    '    sb.Append("<!--\r\n")
    '    sb.Append("function SetFocus()\r\n")
    '    sb.Append("{\r\n")
    '    sb.Append("\tdocument.")

    '    Dim p As Control = control.Parent
    'while (!(p is System.Web.UI.HtmlControls.HtmlForm)) p = p.Parent

    '        sb.Append(p.ClientID)
    '        sb.Append("['")
    '        sb.Append(control.UniqueID)
    '        sb.Append("'].focus();\r\n")
    '        sb.Append("}\r\n")
    '        sb.Append("window.onload = SetFocus;\r\n")
    '        sb.Append("// -->\r\n")
    '        sb.Append("</script>")

    '        control.Page.RegisterClientScriptBlock("SetFocus", sb, sb.ToString())


    'End Function

End Class
