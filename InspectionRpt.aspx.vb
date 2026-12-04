Imports System.Net.Mail
Imports System.data
Partial Class InspectionRpt
    Inherits System.Web.UI.Page
#Region "Declarations"

    ' message elements
    Private mMailServer As String
    Private mTo As String
    Private mFrom As String
    Private mMsg As String
    Private mSubject As String
    Private mPort As Integer

#End Region
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then

            lblQty.Text = Session("KitQty")
            lblAssy.Text = Session("Assy")
            lblCustomer.Text = Session("Customer")
            lblInspector.Text = Session("UserID")
            lblWO.Text = Session("WO")
            lblLine.Text = Session("Line")
            lblControlPoint.Text = Session("CheckPoint")
            lblShift.Text = Session("Shift")
            Dim Yield1, Yield2, Limit As Single


            Try
                Dim dsRpt As New System.Data.DataSet
                dsRpt = QCData.GetInstantQcSummary(Session("UserGuideID").ToString, Session("WO").ToString, Session("CheckpointID"))
                lblPass.Text = dsRpt.Tables("InstantQcSummary").Rows(0).Item("TotalPass")
                lblFail.Text = dsRpt.Tables("InstantQcSummary").Rows(0).Item("TotalFail")
                Yield1 = dsRpt.Tables("InstantQcSummary").Rows(0).Item("TotalPass") / (dsRpt.Tables("InstantQcSummary").Rows(0).Item("TotalPass") + dsRpt.Tables("InstantQcSummary").Rows(0).Item("TotalFail"))


                lblYield.Text = FormatPercent(Yield1)
                lblTotalPass.Text = dsRpt.Tables("InstantQcSummary").Rows(1).Item("TotalPass")
                lblTotalFail.Text = dsRpt.Tables("InstantQcSummary").Rows(1).Item("TotalFail")

                Yield2 = dsRpt.Tables("InstantQcSummary").Rows(1).Item("TotalPass") / (dsRpt.Tables("InstantQcSummary").Rows(1).Item("TotalPass") + dsRpt.Tables("InstantQcSummary").Rows(1).Item("TotalFail"))

                lblAllYield.Text = FormatPercent(Yield2)
                Dim dsCrossTab As New System.Data.DataSet
                dsCrossTab = QCData.GetInspectionDefectGuideIDProcessCrossTab(Session("UserGuideID").ToString, Session("CheckpointID"))
                gvInspectionCrossTable.DataSource = dsCrossTab.Tables(0)

                gvInspectionCrossTable.DataBind()

                Limit = QCData.ProcessCntrlLimit(Session("CheckpointID"))


                If Yield2 < Limit Or Yield1 < Limit Then




                    Dim dsMail As New System.Data.DataSet
                    dsMail = QCData.dsMailList(Integer.Parse(Session("CheckpointID")))
                    Dim AddList As New ArrayList
                    For i As Integer = 0 To dsMail.Tables(0).Rows.Count - 1
                        AddList.Add(dsMail.Tables(0).Rows(i).Item(0))
                    Next
                    SendMail(AddList, FormatPercent(Limit))
                    QCData.UpdateAlertToQc(Session("UserGuideID").ToString, Session("CheckpointID"), ViewState("LinkStr"))
                End If
            Catch ex As Exception
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx", False)
            End Try

        End If

    End Sub

    Protected Sub Page_Error(ByVal sender As Object, _
   ByVal e As System.EventArgs) Handles Me.Error
        Dim ex As Exception
        ex = Server.GetLastError
        Session("Exception") = ex
        Response.Redirect("ErrorPage.aspx", False)
    End Sub

    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        Response.Redirect("DataHome.aspx", False)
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



    ' Protected Sub SendMail(ByVal ToReceipent As String, ByVal Limit As String)
    Protected Sub SendMail(ByVal MailAdd As ArrayList, ByVal Limit As String)



        Dim BodyMsg As String
        Dim LinkStr As String = "http://172.22.1.51/QcDataEnterRpt.aspx?WO=" & Session("WO") & "&ProcessID=" & Session("CheckpointID") & "&Process=" & Session("CheckPoint")
        ViewState("LinkStr") = LinkStr
        '& _
        '        "&Qty=" & Session("KitQty") & "&Assy=" & Session("Assy") & "&Customer=" & Session("Customer") & "&UserID=" & Session("UserID") & "&Line=" & Session("Line") & "&Shift=" & Session("Shift") & "&UserGuideID=" & Session("UserGuideID")


        BodyMsg = "<html><body>" & _
        "<table border=0>" & _
            "<tr><td colspan=2> </td> </tr>" & _
            "<tr><td width=107px>Customer           </td><td width=100px>" & lblCustomer.Text & "</td></tr>" & _
            "<tr><td width =107px>WO#               </td><td width=100px>" & lblWO.Text & "</td></tr> " & _
            "<tr><td width =107px>WO QTY          </td><td width=100px>" & lblQty.Text & "</td></tr> " & _
            "<tr><td width =107px>Assy#             </td><td width=100px>" & lblAssy.Text & "</td></tr> " & _
            "<tr><td width =107px>Pass Qty          </td><td width=100px>" & lblPass.Text & "</td></tr> " & _
            "<tr><td width =107px>Fail Qty          </td><td width=100px>" & lblFail.Text & "</td></tr> " & _
            "<tr><td width =107px>Yield             </td><td width=100px>" & lblYield.Text & " </td></tr> " & _
            "<tr><td width =107px>Line              </td><td width=100px>" & lblLine.Text & "</td></tr> " & _
            "<tr><td width =107px>Control Point      </td><td width=100px>" & lblControlPoint.Text & "</td></tr> " & _
            "<tr><td width =107px>Shift             </td><td width=100px>" & lblShift.Text & "</td></tr> " & _
            "<tr><td width =107px>Optr              </td><td width=100px>" & lblInspector.Text & "</td></tr> " & _
            "<tr><td width =107px>TPass Qty         </td><td width=100px>" & lblTotalPass.Text & "</td></tr> " & _
            "<tr><td width =107px>TFail Qty         </td><td width=100px>" & lblTotalFail.Text & "</td> </tr> " & _
            "<tr><td width =107px>Moving Yield Avg  </td><td width=100px>" & lblAllYield.Text & "</td></tr> " & _
            "<tr><td width =107px>Alert Limit      </td><td width=100px>" & Limit & "</td></tr> " & _
            "</table><br /><a href=" & LinkStr & ">Yield Charts</a></body></html>"

       
        Try


            Dim message As New MailMessage '(mFrom, mTo, mSubject, mMsg)

            For I As Integer = 0 To MailAdd.Count - 1
                message.To.Add(New MailAddress(MailAdd.Item(I)))
            Next


         





            message.From = New MailAddress("qcdata@unigen.com", "QCINFO")

            mMailServer = ConfigurationManager.AppSettings.Get("MyMailServer")
            mPort = ConfigurationManager.AppSettings.Get("MyMailServerPort")

            message.Subject = "WO# " & Trim(lblWO.Text) & " Low Yield Alert"
            message.Body = BodyMsg
            message.Priority = MailPriority.Normal
            message.IsBodyHtml = True

            Dim mySmtpClient As New System.Net.Mail.SmtpClient(mMailServer, mPort)
            mySmtpClient.UseDefaultCredentials = False  '' true if  no SSL
            mySmtpClient.EnableSsl = True                '' false if no ssl

            mySmtpClient.Credentials = New System.Net.NetworkCredential("qcdata@unigen.com", "qcdata1234567") '' do not need it if no no ssl
            mySmtpClient.Send(message)




            '  MessageBox("The mail message has been sent to " & message.To.ToString())

        Catch ex As FormatException

            MessageBox("Format Exception: " & ex.Message)

        Catch ex As SmtpException

            MessageBox("SMTP Exception:  " & ex.Message)

        Catch ex As Exception

            MessageBox("General Exception:  " & ex.Message)

        End Try
    End Sub

End Class
