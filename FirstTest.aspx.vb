Imports System.data
Imports System.Net.Mail
Partial Class FirstTest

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
    Dim dsTestQty As DataSet
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
           
            Dim BrdFrom As String = Request.QueryString("ID")
            lblQty.Text = Session("KitQty")
            lblAssy.Text = Session("Assy")
            lblCustomer.Text = Session("Customer")
            lblUser.Text = Session("User")
            lblWO.Text = Session("WO")
            '''' lblSupervisor.Text = Session("Supervisor")
            lblFrom.Text = BrdFrom
            lblDate.Text = Date.Today.ToShortDateString
            If Session("SubBatchID") <> "" Then
                lblSubBatchID.Text = Session("SubBatchID")
            Else
                lblSubBatchID.Text = ""
            End If

            ViewState("TestType") = Session("TestType")
            ' ViewState("TestTypeID") = Session("TestTypeID")


            lbltest.Text = ViewState("TestType")

            dsTestQty = TestingBD.Get1stTestPassFailedQty(Session("WO"), Session("processID"))
            If dsTestQty.Tables(0).Rows.Count = 0 Then
                lblPassQty.Text = 0
                lblFailedQty.Text = 0
            Else
                lblPassQty.Text = dsTestQty.Tables(0).Rows(0)("TpassQty")
                lblFailedQty.Text = dsTestQty.Tables(0).Rows(0)("TFailedQty")
            End If



            '     ViewState("DispositionID") = Nothing
            ViewState("TestingGuideID") = Date.Now.Ticks.ToString & "." & Session("UserID").ToString & "." & Session("WO").ToString





            Dim dsTestTempalte As System.Data.DataSet
            dsTestTempalte = TestingBD.GetTestingDetailTemplate

            gvTestFailDetail.DataSource = dsTestTempalte.Tables(0)
            gvTestFailDetail.DataBind()



            Dim i As Integer


            Dim dsTestingDispositionType As System.Data.DataSet
            dsTestingDispositionType = TestingBD.GetTestingDispositionType
            Dim mySortedListTestingDisposition As New SortedList()

            For i = 0 To dsTestingDispositionType.Tables(0).Rows.Count - 1
                mySortedListTestingDisposition.Add(dsTestingDispositionType.Tables(0).Rows(i).Item(1), dsTestingDispositionType.Tables(0).Rows(i).Item(0))
            Next

            mySortedListTestingDisposition.Add(0, "Select one")
            ddlDeposition.DataSource = mySortedListTestingDisposition
            ddlDeposition.DataValueField = "Key"
            ddlDeposition.DataTextField = "Value"
            ddlDeposition.DataBind()




            Dim dsShift As System.Data.DataSet
            dsShift = UserLogin.SelectShift
            ddlShift.DataSource = dsShift.Tables("Shift")
            ddlShift.DataValueField = "ID"
            ddlShift.DataTextField = "Shift"
            ddlShift.DataBind()



            Dim dsTester As System.Data.DataSet
            dsTester = TestingBD.GetTesters
            ddlTester.DataSource = dsTester.Tables(0)
            ddlTester.DataValueField = "TesterID"
            ddlTester.DataTextField = "TesterName"
            ddlTester.DataBind()


        End If
    End Sub

    'Protected Sub ddlRework_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlRework.SelectedIndexChanged
    '    If ddlRework.SelectedIndex > 0 Then
    '        txtReworkQty.Enabled = True
    '        txtReworkQty.ReadOnly = False
    '    Else
    '        txtReworkQty.Text = 0
    '        txtReworkQty.Enabled = False
    '        txtReworkQty.ReadOnly = True
    '    End If
    'End Sub

    'Protected Sub ddlFA_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlFA.SelectedIndexChanged

    '    If ddlFA.SelectedIndex > 0 Then
    '        txtFAQty.Enabled = True
    '        txtFAQty.ReadOnly = False
    '    Else
    '        txtFAQty.Text = 0
    '        txtFAQty.Enabled = False
    '        txtFAQty.ReadOnly = True
    '    End If
    'End Sub

    Protected Sub ddlDeposition_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlDeposition.SelectedIndexChanged


        'If ViewState("DispositionID") Is Nothing Then
        '    Dim DispositionID As String
        '    DispositionID = ControlNumber.GetControlNum()
        '    lblDispositionID.Text = DispositionID
        '    lblDispositionID.ForeColor = Drawing.Color.Red

        '    ViewState("DispositionID") = DispositionID
        'End If


        If ddlDeposition.SelectedIndex > 0 Then
            txtDepositionQty.Enabled = True
            txtDepositionQty.ReadOnly = False

        Else
            txtDepositionQty.Text = 0
            txtDepositionQty.Enabled = False
            txtDepositionQty.ReadOnly = True
        End If


    End Sub

    Protected Sub btnSubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSubmit.Click

        Try

            Dim PassQty As Integer = 0
            Dim FailedQty As Integer = 0
            Dim ReceivedQty As Integer = 0

            If txtReceivingQty.Text = "" Then
                lblErr.Text = "Missing Current Received Qty !"
                lblErr.ForeColor = Drawing.Color.Red
                Exit Sub
            End If


            If txtPassQty.Text <> "" Then
                PassQty = CType(txtPassQty.Text, Integer)
            Else
                lblErr.Text = "Missing Current Pass Qty !"
                lblErr.ForeColor = Drawing.Color.Red
                Exit Sub
            End If

            If txtFailQty.Text <> "" Then
                FailedQty = CType(txtFailQty.Text, Integer)
            Else
                lblErr.Text = "Missing Current Failed Qty!"
                lblErr.ForeColor = Drawing.Color.Red
                Exit Sub
            End If


            If txtReceivingQty.Text <> "" Then
                ReceivedQty = CType(txtReceivingQty.Text, Integer)
            End If


            If PassQty + FailedQty > ReceivedQty Then

                lblErr.Text = "Current Pass Qty + Current Failed Qty can't greater than Received Qty!"
                lblErr.ForeColor = Drawing.Color.Red
                Exit Sub
            Else

                lblErr.Text = ""
                lblErr.ForeColor = Drawing.Color.Green

            End If


            If PassQty + FailedQty <> ReceivedQty Then

                lblErr.Text = "Current Pass Qty and  Current Failed Qty should be equal to CurrentReceived Qty!"
                lblErr.ForeColor = Drawing.Color.Red
                Exit Sub
            Else

                lblErr.Text = ""
                lblErr.ForeColor = Drawing.Color.Green

            End If

            If ReceivedQty > CType(lblQty.Text.Trim, Integer) Then
                lblErr.Text = "Current Received Qty can't greater than Kit Qty!"
                lblErr.ForeColor = Drawing.Color.Red
                Exit Sub

            End If




            If txtPassQty.Text.Trim = "" Then
                txtPassQty.Text = 0
            End If

            If PassQty + FailedQty > CType(lblQty.Text.Trim, Integer) Then
                lblErr.Text = "Current Pass Qty + Current Failed Qty can't greater than Kit Qty!"
                lblErr.ForeColor = Drawing.Color.Red
                Exit Sub
            End If


            dsTestQty = TestingBD.Get1stTestPassFailedQty(Session("WO"), Session("processID"))
            If dsTestQty.Tables(0).Rows.Count = 0 Then
                lblPassQty.Text = 0
                lblFailedQty.Text = 0
            Else
                lblPassQty.Text = dsTestQty.Tables(0).Rows(0)("TpassQty")
                lblFailedQty.Text = dsTestQty.Tables(0).Rows(0)("TFailedQty")
            End If






            If PassQty + CType(lblPassQty.Text.Trim, Integer) + FailedQty + CType(lblFailedQty.Text.Trim, Integer) > CType(lblQty.Text.Trim, Integer) Then
                lblErr.Text = "Total Pass Qty + Total Failed Qty can't greater than Kit Qty!"
                lblErr.ForeColor = Drawing.Color.Red
                Exit Sub
            End If






            Dim strDisposition As String

            If ddlDeposition.SelectedIndex = 0 Then
                strDisposition = ""
            Else
                strDisposition = ddlDeposition.SelectedItem.ToString
            End If
            Dim SumDefectcnt As Integer = 0

            For Each row As GridViewRow In gvTestFailDetail.Rows
                Dim Count As String
                Count = CType(row.FindControl("txtQty"), System.Web.UI.WebControls.TextBox).Text.Trim
                If Count <> "" Then
                    SumDefectcnt = SumDefectcnt + CInt(Count)
                End If

            Next

            If SumDefectcnt > CType(txtFailQty.Text, Integer) Then

                lblErr.Text = "Failed detail Qty can't greater than Failed Brd Qty!"
                lblErr.ForeColor = Drawing.Color.Red
                Exit Sub
            End If




            Dim CurrentYield, AccYield, CntrlLimit As Single
            CntrlLimit = QCData.ProcessCntrlLimit(Session("processID"))
            CurrentYield = PassQty / ReceivedQty
            AccYield = (PassQty + CType(lblPassQty.Text, Integer)) / (PassQty + CType(lblPassQty.Text, Integer) + FailedQty + CType(lblFailedQty.Text, Integer))

            TestingBD.InsertTestingDate1(lblWO.Text, lblUser.Text, ddlShift.SelectedItem.ToString, Session("processID"), ReceivedQty, PassQty, FailedQty, strDisposition, txtDepositionQty.Text, lblSubBatchID.Text.Trim, ViewState("TestingGuideID"), lblFrom.Text.Trim, ddlTester.SelectedValue)


            If CurrentYield < CntrlLimit Or AccYield < CntrlLimit Then

                Dim dsMail As New System.Data.DataSet

                dsMail = QCData.dsMailList(Integer.Parse(Session("processID")), Session("WO"))
                Dim AddList As New ArrayList
                For i As Integer = 0 To dsMail.Tables(0).Rows.Count - 1
                    AddList.Add(dsMail.Tables(0).Rows(i).Item(0))
                Next
                SendMail(AddList, PassQty + CType(lblPassQty.Text, Integer), FailedQty + CType(lblFailedQty.Text, Integer), FormatPercent(CurrentYield), FormatPercent(AccYield), FormatPercent(CntrlLimit))
                TestingBD.UpdateAlertToTesting(ViewState("TestingGuideID"), Session("processID"), ViewState("LinkStr"))
            End If


            Response.Redirect("Testinglogin.aspx?ID=Testing User", False)


        Catch ex As Exception
            Session("Exception") = ex
            Response.Redirect("ErrorPage.aspx")
        End Try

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



    Protected Sub SendMail(ByVal ReceipentList As ArrayList, ByVal AccPassQty As Integer, ByVal AccFailQty As Integer, ByVal CurYield As String, ByVal AccYiled As String, ByVal Limit As String)


        'strMsg = "Customer               :" & lblCustomer.Text & vbLf _
        '         & "WO#                    :" & lblWO.Text & vbLf _
        '         & "WO QTY#                :" & lblQty.Text & vbLf _
        '         & "Assy#                  :" & lblAssy.Text & vbLf _
        '         & "Current Pass Qty       :" & txtPassQty.Text & vbLf _
        '         & "Current Fail Qty       :" & txtFailQty.Text & vbLf _
        '         & "Current Yield          :" & CurYield & vbLf _
        '         & "Test Type              :" & lbltest.Text & vbLf _
        '         & "Shift                  :" & ddlShift.Text & vbLf _
        '         & "Optr                   :" & lblUser.Text & vbLf _
        '         & "Accumulated Pass Qty    :" & CType(AccPassQty, String) & vbLf _
        '         & "Accumulated Fail Qty    :" & CType(AccFailQty, String) & vbLf _
        '         & "Over All Yield         :" & AccYiled & vbLf _
        '         & "Target Yield           :" & Limit




        Dim BodyMsg As String
        Dim LinkStr As String = "http://172.22.1.51/TestingWoYields.aspx?WO=" & Session("WO") & "&ProcessID=" & Session("processID") & "&Process=" & Session("TestType")
        ViewState("LinkStr") = LinkStr
        '& _
        '        "&Qty=" & Session("KitQty") & "&Assy=" & Session("Assy") & "&Customer=" & Session("Customer") & "&UserID=" & Session("UserID") & "&Line=" & Session("Line") & "&Shift=" & Session("Shift") & "&UserGuideID=" & Session("UserGuideID")


        BodyMsg = "<html><body>" & _
        "<table border=0>" & _
            "<th><td colspan=2> </td> </th>" & _
            "<tr><td width=107px>Customer                    </td><td width=100px>" & lblCustomer.Text & "</td></tr>" & _
            "<tr><td width =107px>WO#                        </td><td width=100px>" & lblWO.Text & "</td></tr> " & _
            "<tr><td width =107px>WO QTY                     </td><td width=100px>" & lblQty.Text & "</td></tr> " & _
            "<tr><td width =107px>Assy#                      </td><td width=100px>" & lblAssy.Text & "</td></tr> " & _
            "<tr><td width =107px>Current Pass Qty           </td><td width=100px>" & txtPassQty.Text & "</td></tr> " & _
            "<tr><td width =107px>Current Fail Qty            </td><td width=100px>" & txtFailQty.Text & "</td></tr> " & _
            "<tr><td width =107px>Current Yield              </td><td width=100px>" & CurYield & " </td></tr> " & _
            "<tr><td width =107px>Test Type                  </td><td width=100px>" & ddlTester.Text & "</td></tr> " & _
            "<tr><td width =107px>Control Point              </td><td width=100px>" & lbltest.Text & "</td></tr> " & _
            "<tr><td width =107px>Shift                       </td><td width=100px>" & ddlShift.Text & "</td></tr> " & _
            "<tr><td width =107px>Optr                         </td><td width=100px>" & lblUser.Text & "</td></tr> " & _
            "<tr><td width =107px>Accumulated Pass Qty        </td><td width=100px>" & CType(AccPassQty, String) & "</td></tr> " & _
            "<tr><td width =107px>Accumulated Fail Qty        </td><td width=100px>" & CType(AccFailQty, String) & "</td> </tr> " & _
            "<tr><td width =107px>Moving Yield Avg  </td><td width=100px>" & AccYiled & "</td></tr> " & _
            "<tr><td width =107px>Alert Limit      </td><td width=100px>" & Limit & "</td></tr> " & _
            "</table><br /><a href=" & LinkStr & ">Yield Chart</a></body></html>"


        Try


            Dim message As New MailMessage

            For I As Integer = 0 To ReceipentList.Count - 1
                message.To.Add(New MailAddress(ReceipentList.Item(I)))
            Next

            message.From = New MailAddress("qcdata@unigen.com")
            message.Subject = "WO#: " & Trim(lblWO.Text) & " Low Yield Alert on " & lbltest.Text
            message.Body = BodyMsg
            message.Priority = MailPriority.Normal

            mMailServer = ConfigurationManager.AppSettings.Get("MyMailServer")
            mPort = ConfigurationManager.AppSettings.Get("MyMailServerPort")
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

    Protected Sub ddlTester_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlTester.SelectedIndexChanged

    End Sub
End Class
