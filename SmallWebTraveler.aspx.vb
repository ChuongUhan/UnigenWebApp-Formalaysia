
Partial Class SmallWebTraveler
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not IsPostBack Then
                Dim TravellerID As String = Request.QueryString("TravellerID")

                'Response.Write(Session("SDate") & "</br>")
                'Response.Write(Session("DueDate") & "</br>")

                'Response.Write(Session("AssyNo") & "</br>")
                'Response.Write(Session("WO") & "</br>")

                'Response.Write(Session("Description") & "</br>")

                'Response.Write(Session("Qty") & "</br>")

                If Session("AssyNo").ToString.Length > 21 Then
                    lblPN2.Text = Session("AssyNo").ToString.Substring(0, 21)
                    lblPN1.Text = Session("AssyNo").ToString.Substring(0, 21)
                    lblPN3.Text = Session("AssyNo").ToString.Substring(0, 21)
                    lblPN4.Text = Session("AssyNo").ToString.Substring(0, 21)
                Else
                    lblPN2.Text = Session("AssyNo").ToString
                    lblPN1.Text = Session("AssyNo").ToString
                    lblPN3.Text = Session("AssyNo").ToString
                    lblPN4.Text = Session("AssyNo").ToString
                End If

                If Session("Description").ToString.Length > 21 Then
                    lblDesc2.Text = Session("Description").ToString.Substring(0, 21)
                    lblDesc1.Text = Session("Description").ToString.Substring(0, 21)
                    lblDesc3.Text = Session("Description").ToString.Substring(0, 21)
                    lblDesc4.Text = Session("Description").ToString.Substring(0, 21)
                Else

                    lblDesc2.Text = Session("Description").ToString
                    lblDesc1.Text = Session("Description").ToString
                    lblDesc3.Text = Session("Description").ToString
                    lblDesc4.Text = Session("Description").ToString

                End If




                '' lblDate.Text = Date.Now
                lblDue2.Text = Session("DueDate")
                lblSdate2.Text = Session("SDate")
                lblWo2.Text = Session("WO").ToString.ToUpper
                lblqty2.Text = ""

                lblDue1.Text = Session("DueDate")
                lblSdate1.Text = Session("SDate")
                lblWo1.Text = Session("WO").ToString.ToUpper
                lblqty1.Text = ""




                lblDue3.Text = Session("DueDate")
                lblSdate3.Text = Session("SDate")
                lblWo3.Text = Session("WO").ToString.ToUpper
                lblqty3.Text = ""


                lblDue4.Text = Session("DueDate")
                lblSdate4.Text = Session("SDate")


                lblWo4.Text = Session("WO").ToString.ToUpper
                lblqty4.Text = ""


                Dim dsTravel As System.Data.DataSet
                dsTravel = WOWIP.GetProductionTraveller3(TravellerID)


                gvTraveler2.DataSource = dsTravel.Tables(0)
                gvTraveler2.DataBind()

                gvTraveler1.DataSource = dsTravel.Tables(0)
                gvTraveler1.DataBind()


                gvTraveler3.DataSource = dsTravel.Tables(0)
                gvTraveler3.DataBind()


                gvTraveler4.DataSource = dsTravel.Tables(0)
                gvTraveler4.DataBind()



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
