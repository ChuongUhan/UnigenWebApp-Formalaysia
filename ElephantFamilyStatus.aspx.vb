Imports System.Data
Partial Class ElephantFamilyStatus
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
       
        If Not IsPostBack Then
            Try
                Dim dsWo As System.Data.DataSet
                dsWo = WOWIP.SelectWoEntryTemplate()
                GVWo.DataSource = dsWo.Tables("WoEntryTemplate")
                GVWo.DataBind()
            Catch ex As Exception
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx", False)
            End Try
        End If
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        If IsPostBack Then
            Try

                '     fillGv(txtWO.Text)

                Dim WoString As String
                WoString = ""

                For Each row As GridViewRow In GVWo.Rows
                    Dim WO As String
                    'PK = CType(CType(CType(row.FindControl("Label1"), System.Web.UI.WebControls.Label), System.Web.UI.WebControls.Label).Text.ToString, Integer)
                    WO = (CType(CType(row.FindControl("TextBox2"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim
                    If WO.Trim <> "" Then
                        WoString = WoString + "'" + WO + "',"
                    End If
                Next
                If Len(WoString) <> 0 Then
                    WoString = Left(WoString, Len(WoString) - 1)

                    Dim dsElephanrWIP As System.Data.DataSet
                    dsElephanrWIP = WOWIP.DsElephantSubWIP(WoString)
                    GDVWIP.DataSource = dsElephanrWIP.Tables("ElephantSubWIP")
                    GDVWIP.DataBind()
                End If
                
            Catch ex As Exception
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx", False)
            End Try
        End If

    End Sub
    'Private Sub fillGv(ByVal WO As String)
    '    Try


    '        Dim dsCurrentElephantFamilyStatus As System.Data.DataSet
    '        dsCurrentElephantFamilyStatus = WOWIP.GetdsCurrentElephantFamilyStatus(WO)
    '        GVElephantFamily.DataSource = dsCurrentElephantFamilyStatus.Tables("CurrentElephantFamilyStatus")
    '        GVElephantFamily.DataBind()
    '    Catch ex As Exception
    '        Session("Exception") = ex
    '        Response.Redirect("ErrorPage.aspx", False)
    '    End Try

    'End Sub

    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        Response.Redirect("DataHome.aspx", False)
    End Sub

  
End Class
