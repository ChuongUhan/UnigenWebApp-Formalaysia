Imports System.Data
Partial Class ReprintTraveler
    Inherits System.Web.UI.Page

    Protected Sub btnget_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnget.Click
        Try
            Dim dsAssInfo As DataSet
            dsAssInfo = CustomerDB.GetdsAssyInfoByWo(txtWO.Text.Trim)
            Response.Write(dsAssInfo.Tables.Count)
            If dsAssInfo.Tables(0).Rows.Count > 0 Then

                Session("SDate") = dsAssInfo.Tables(0).Rows(0)("DateReleased")
                'Session("DueDate") = dsAssInfo.Tables(0).Rows(0)("DueDate")
                If IsDBNull(dsAssInfo.Tables(1).Rows(0)("DueDate")) Then
                    Session("DueDate") = Date.Now.Date
                Else
                    Session("DueDate") = dsAssInfo.Tables(1).Rows(0)("DueDate")
                End If
                Session("AssyNo") = dsAssInfo.Tables(0).Rows(0)("AssemblyNO")
                Session("WO") = dsAssInfo.Tables(0).Rows(0)("WO")
                Session("Description") = dsAssInfo.Tables(0).Rows(0)("AssyDescription")
                Session("Qty") = dsAssInfo.Tables(0).Rows(0)("KitQty")
                Session("ClassID") = dsAssInfo.Tables(0).Rows(0)("ClassID")
                Session("CustomerCode") = dsAssInfo.Tables(0).Rows(0)("CustomerCode")
                Session("SideCnt") = dsAssInfo.Tables(0).Rows(0)("SideCnt")

                Session("ClassName") = dsAssInfo.Tables(0).Rows(0)("ClassName")
                Session("TravellerID") = dsAssInfo.Tables(0).Rows(0)("TravellerID")
                Response.Redirect("WebTraveller3.aspx?WO=" & txtWO.Text.Trim, False)

            ElseIf dsAssInfo.Tables(1).Rows.Count > 0 Then


                Session("SDate") = dsAssInfo.Tables(1).Rows(0)("DateReleased")
                If IsDBNull(dsAssInfo.Tables(1).Rows(0)("DueDate")) Then
                    Session("DueDate") = Date.Now.Date
                Else
                    Session("DueDate") = dsAssInfo.Tables(1).Rows(0)("DueDate")
                End If

                Session("AssyNo") = dsAssInfo.Tables(1).Rows(0)("AssemblyNO")
                Session("WO") = dsAssInfo.Tables(1).Rows(0)("WO")
                Session("Description") = dsAssInfo.Tables(1).Rows(0)("AssyDescription")
                Session("Qty") = dsAssInfo.Tables(1).Rows(0)("KitQty")
                Session("ClassID") = dsAssInfo.Tables(1).Rows(0)("ClassID")
                Session("CustomerCode") = dsAssInfo.Tables(1).Rows(0)("CustomerCode")
                Session("SideCnt") = dsAssInfo.Tables(1).Rows(0)("SideCnt")

                Session("ClassName") = dsAssInfo.Tables(1).Rows(0)("ClassName")

                Session("TravellerID") = dsAssInfo.Tables(1).Rows(0)("AssemblyNO").ToString.Trim + "." + dsAssInfo.Tables(1).Rows(0)("ClassID").ToString + "." + dsAssInfo.Tables(1).Rows(0)("SideCnt").ToString
                Response.Redirect("WebTraveller3.aspx?WO=" & txtWO.Text.Trim, False)
            Else

                Response.Write("No data for given WO#")
            End If

        Catch ex As Exception
            Session("Exception") = ex
            Response.Redirect("ErrorPage.aspx", False)
        End Try
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub
End Class
