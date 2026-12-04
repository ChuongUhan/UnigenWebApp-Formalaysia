Imports System.Data
Partial Class Schedule2Traveler
    Inherits System.Web.UI.Page
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not IsPostBack Then

                Dim WO As String = Request.QueryString("WO")

                ScriptManager.RegisterClientScriptBlock(Me, Me.GetType, Me.ClientID & "2", " WriteWaiting();", True)
                Dim dsAssInfo As DataSet
                dsAssInfo = CustomerDB.GetdsAssyInfoByWo(WO)



                If dsAssInfo.Tables("AssyInfoByWo").Rows.Count = 0 Then
                    ScriptManager.RegisterClientScriptBlock(Me, Me.GetType, Me.ClientID & "1", "WriteNotfind();", True)

                Else



                    Session("SDate") = dsAssInfo.Tables("AssyInfoByWo").Rows(0)("DateReleased")
                    Session("DueDate") = dsAssInfo.Tables("AssyInfoByWo").Rows(0)("DueDate")
                    Session("AssyNo") = dsAssInfo.Tables("AssyInfoByWo").Rows(0)("AssemblyNO")
                    Session("WO") = dsAssInfo.Tables("AssyInfoByWo").Rows(0)("WO")
                    Session("Description") = dsAssInfo.Tables("AssyInfoByWo").Rows(0)("AssyDescription")
                    Session("Qty") = dsAssInfo.Tables("AssyInfoByWo").Rows(0)("KitQty")
                    Session("ClassID") = dsAssInfo.Tables("AssyInfoByWo").Rows(0)("ClassID")
                    Session("CustomerCode") = dsAssInfo.Tables("AssyInfoByWo").Rows(0)("CustomerCode")
                    Session("SideCnt") = dsAssInfo.Tables("AssyInfoByWo").Rows(0)("SideCnt")
                    Session("ClassName") = dsAssInfo.Tables("AssyInfoByWo").Rows(0)("ClassName")
                    Session("TravellerID") = dsAssInfo.Tables("AssyInfoByWo").Rows(0)("TravellerID")
                    Response.Redirect("WebTraveller3.aspx", False)





                End If
            End If
        Catch ex As Exception
            Session("Exception") = ex
            Response.Redirect("ErrorPage.aspx")
        End Try
    End Sub
End Class
