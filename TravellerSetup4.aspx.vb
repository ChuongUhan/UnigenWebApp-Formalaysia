Imports System.Data
Partial Class TravellerSetup4
    Inherits System.Web.UI.Page

    Protected Sub NextClick(ByVal sender As Object, ByVal e As System.EventArgs)
        MultiView1.ActiveViewIndex += 1
    End Sub
    Protected Sub PreviousClick(ByVal sender As Object, ByVal e As System.EventArgs)
        MultiView1.ActiveViewIndex -= 1
    End Sub

    Sub BindMatrix()
        If ViewState("ChkNoTrkSN") = False And ViewState("ChkSN") = False Then
            GridViewMatrix.DataSource = Nothing
            GridViewMatrix.DataBind()
        Else
            Dim DsMatrix As DataSet
            DsMatrix = AssemblyDB.dsSNTypeMatrix()
            GridViewMatrix.DataSource = DsMatrix.Tables(0)
            GridViewMatrix.DataBind()
        End If
    End Sub

    Protected Sub Check_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim Rbtnlst As RadioButtonList = CType(sender, RadioButtonList)
        Dim row As GridViewRow = CType(Rbtnlst.NamingContainer, GridViewRow)
        Dim mySelectValue As Integer = Rbtnlst.SelectedValue
        Dim RowID As Integer = row.RowIndex
        For Each myGridrow As GridViewRow In GridViewMatrix.Rows
            If myGridrow.RowIndex <> RowID Then
                Dim rbtnL As RadioButtonList = CType(myGridrow.FindControl("RadioButtonList1"), System.Web.UI.WebControls.RadioButtonList)
                For Each item As ListItem In rbtnL.Items
                    If item.Selected Then
                        If item.Value = mySelectValue Then
                            item.Selected = False
                        End If
                    End If
                Next
            End If
        Next
    End Sub


    Protected Sub GridViewMatrix_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GridViewMatrix.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim rbtnL As RadioButtonList = CType(e.Row.FindControl("RadioButtonList1"), System.Web.UI.WebControls.RadioButtonList)
            rbtnL.DataSource = AssemblyDB.dsSNOptionList(ViewState("ChkSN"), ViewState("ChkNoTrkSN"))
            rbtnL.DataValueField = "ID"
            rbtnL.DataTextField = "SNOption"
            rbtnL.DataBind()
        End If
    End Sub


    Protected Sub CheckBoxList1_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles CheckBoxList1.SelectedIndexChanged
        If IsPostBack Then


            If CheckBoxList1.SelectedIndex > -1 Then
                For Each Item As ListItem In CheckBoxList1.Items
                    If Item.Selected = True Then
                        Select Case Item.Value
                            Case 0
                                ViewState("ChkMac") = True
                            Case 1
                                ViewState("ChkSN") = True
                            Case 2
                                ViewState("ChkNoTrkSN") = True
                        End Select
                    Else
                        Select Case Item.Value
                            Case 0
                                ViewState("ChkMac") = False

                            Case 1
                                ViewState("ChkSN") = False

                            Case 2
                                ViewState("ChkNoTrkSN") = False

                        End Select
                    End If
                Next
            Else
                ViewState("ChkSN") = False
                ViewState("ChkNoTrkSN") = False
            End If
            ViewState("TrackingSNID") = 0
            ViewState("NoTrackingSNID") = 0
            BindMatrix()
        End If
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then

            ViewState("ChkMac") = False
            ViewState("ChkSN") = False
            ViewState("ChkNoTrkSN") = False
            ViewState("TrackingSNID") = 0
            ViewState("NoTrackingSNID") = 0


            MultiView1.ActiveViewIndex = 0
            Try


                Dim myAssyNo As String = UCase(Request.QueryString("Assy").ToString)
                Dim MyRev As String = UCase(Request.QueryString("Rev").ToString)
                Dim MyDescription As String = UCase(Request.QueryString("Des").ToString)

                Dim Mysides As String = UCase(Request.QueryString("Sides").ToString)

                Dim TravellerID As String = UCase(Request.QueryString("TravellerID").ToString)













                'Dim myAssyNo As String = "test"
                'Dim MyRev As String = "test"
                'Dim MyDescription As String = "test"
                ' '' Dim myCust As String = "11"  'UCase(Request.QueryString("Cust").ToString)
                'Dim Mysides As String = 2

                'Dim TravellerID As String = "Test.1.2"




                Text4.Value = myAssyNo
                TEXT3.Value = MyRev
                Text2.Value = MyDescription
                Text1.Value = Mysides

                Dim dsRoute As System.Data.DataSet
                dsRoute = CustomerDB.GetdsAssemblyRouteByTravellerID(TravellerID)
                lstExistingRoute.DataSource = dsRoute.Tables(0)
                lstExistingRoute.DataTextField = "ProcessName"
                lstExistingRoute.DataValueField = "ProcessID"
                lstExistingRoute.DataBind()


                Dim dsCustomer As System.Data.DataSet
                dsCustomer = CustomerDB.GetActiveCustomer



                Dim mydsProcess As System.Data.DataSet
                mydsProcess = AssemblyDB.dsAllProcess
                lstprocess.DataSource = mydsProcess.Tables(0)
                lstprocess.DataTextField = "ProcessName"
                lstprocess.DataValueField = "ProcessID"
                lstprocess.DataBind()

                Dim dsAssemblyInstruction As System.Data.DataSet
                dsAssemblyInstruction = WOWIP.GetAssemblyInstruction(TravellerID)
                If dsAssemblyInstruction.Tables(0).Rows.Count > 0 Then
                    If dsAssemblyInstruction.Tables(0).Rows(0).IsNull(0) Then
                        txtInstruction0.Text = ""
                    Else
                        txtInstruction0.Text = dsAssemblyInstruction.Tables(0).Rows(0).Item(0)
                    End If
                End If


                Dim TClass As System.Data.DataTable
                TClass = WOWIP.GetOrderClass1
                CheckClass.DataSource = TClass
                CheckClass.DataValueField = "ClassID"
                CheckClass.DataTextField = "ClassName"
                CheckClass.DataBind()



                'Dim MyHash As New Hashtable
                'MyHash.Add("Select One", 0)
                'MyHash.Add("1", 1)
                'MyHash.Add("2", 2)

                'ddlSides.DataSource = MyHash
                'ddlSides.DataTextField = "Key"
                'ddlSides.DataValueField = "Value"
                'ddlSides.SelectedIndex = 0

                'ddlSides.DataBind()


            Catch ex As Exception
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx", False)
            End Try

        End If
    End Sub

    Protected Sub imbtnAll_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles imbtnAll.Click
        If IsPostBack Then

            Try
                For intLoopIndex As Integer = 0 To lstExistingRoute.Items.Count - 1
                    If lstExistingRoute.Items(intLoopIndex).Selected = True Then
                        Dim SelectItem As New ListItem
                        SelectItem.Text = lstExistingRoute.Items(intLoopIndex).Text
                        SelectItem.Value = lstExistingRoute.Items(intLoopIndex).Value



                        For Each lstNewRouteItem As ListItem In lstNewRoute.Items
                            If lstNewRouteItem.Value = SelectItem.Value Then
                                Literal2.Text = "Item has been selected"
                                Exit Sub
                            End If
                        Next
                        Literal2.Text = ""





                        lstNewRoute.Items.Add(SelectItem)
                        lstNewRoute.SelectedIndex = -1
                    End If
                Next
                lstExistingRoute.SelectedIndex = -1
                UpdateCheckListBox()
            Catch ex As Exception
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx", False)
            End Try
        End If
    End Sub

    Protected Sub UpdateCheckListBox()
        ShopFloorSNScan.Items.Clear()
        For I As Integer = 0 To lstNewRoute.Items.Count - 1
            Dim MyCheckBoxItem As New ListItem
            MyCheckBoxItem.Text = lstNewRoute.Items(I).Text
            MyCheckBoxItem.Value = lstNewRoute.Items(I).Value
            ShopFloorSNScan.Items.Add(MyCheckBoxItem)
        Next
    End Sub

    Protected Sub btnUp_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles btnUp.Click
        If IsPostBack Then
            Try
                Dim SelectedIndex As Integer = lstNewRoute.SelectedIndex
                If (SelectedIndex = -1) Then '' nothing selected
                    Exit Sub
                End If
                If (SelectedIndex = 0) Then '' // already at top of list  
                    Exit Sub
                End If
                Dim Temp As ListItem
                Temp = lstNewRoute.SelectedItem

                lstNewRoute.Items.Remove(Temp)
                lstNewRoute.Items.Insert(SelectedIndex - 1, Temp)
                UpdateCheckListBox()
            Catch ex As Exception
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx", False)
            End Try
        End If
    End Sub

    Protected Sub ImbtnAdd_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ImbtnAdd.Click
        If IsPostBack Then
            Try
                Dim i As Integer
                i = lstNewRoute.Items.Count
                If Not lstprocess.SelectedItem Is Nothing Then
                    Dim SelectItem As New ListItem
                    SelectItem.Text = lstprocess.SelectedItem.Text
                    SelectItem.Value = lstprocess.SelectedItem.Value


                    For Each lstNewRouteItem As ListItem In lstNewRoute.Items
                        If lstNewRouteItem.Value = SelectItem.Value Then
                            Literal2.Text = "Item has been selected"
                            Exit Sub
                        End If

                    Next
                    Literal2.Text = ""





                    lstNewRoute.Items.Add(SelectItem)
                    lstNewRoute.SelectedIndex = -1

                End If
                UpdateCheckListBox()
            Catch ex As Exception
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx", False)
            End Try

        End If
    End Sub

    Protected Sub btnDown_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles btnDown.Click
        If IsPostBack Then

            Try


                Dim SelectedIndex As Integer = lstNewRoute.SelectedIndex
                If (SelectedIndex = -1) Then
                    Exit Sub
                End If
                '' // nothing selected
                If (SelectedIndex = lstNewRoute.Items.Count - 1) Then
                    Exit Sub
                End If
                ' already at top of list            
                Dim Temp As ListItem
                ' Dim Temp1 As ListItem
                Temp = lstNewRoute.SelectedItem
                '  Temp1 = lstbuffer.Items(SelectedIndex)
                SelectedIndex = lstNewRoute.SelectedIndex

                lstNewRoute.Items.Remove(Temp)
                lstNewRoute.Items.Insert(SelectedIndex + 1, Temp)


                'lstbuffer.Items.Remove(Temp1)
                '  lstbuffer.Items.Insert(SelectedIndex + 1, Temp1)
                UpdateCheckListBox()
            Catch ex As Exception
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx", False)
            End Try
        End If
    End Sub

    Protected Sub imbtnRemove_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles imbtnRemove.Click
        If IsPostBack Then
            Try


                If lstNewRoute.SelectedIndex > -1 Then
                    Dim SelectedIndex As Integer = lstNewRoute.SelectedIndex
                    Dim Temp As ListItem
                    Temp = lstNewRoute.Items(SelectedIndex)
                    lstNewRoute.Items.Remove(Temp)
                    UpdateCheckListBox()
                End If

            Catch ex As Exception
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx", False)
            End Try
        End If
    End Sub



    Protected Function Validation() As Boolean
        Dim TrkSnUsed As Boolean = False
        Dim NoTrkSnUsed As Boolean = False
        For Each myGridrow As GridViewRow In GridViewMatrix.Rows
            Dim rbtnL As RadioButtonList = CType(myGridrow.FindControl("RadioButtonList1"), System.Web.UI.WebControls.RadioButtonList)
            For Each Item As ListItem In rbtnL.Items
                If Item.Selected = True Then
                    Select Case Item.Value

                        Case 1
                            ViewState("TrackingSNID") = Integer.Parse(myGridrow.Cells(0).Text)
                            TrkSnUsed = True
                        Case 2
                            ViewState("NoTrackingSNID") = Integer.Parse(myGridrow.Cells(0).Text)
                            NoTrkSnUsed = True
                        Case Else
                    End Select
                End If
            Next
        Next



        For Each Item As ListItem In CheckBoxList1.Items
            If Item.Selected = True Then
                Select Case Item.Value
                    Case 0
                        '  Response.Write("Mac Selcted")
                    Case 1
                        If TrkSnUsed = False Then
                            Msg = "Please specify a tracking SN!"
                            Return False
                        End If
                    Case 2
                        If NoTrkSnUsed = False Then
                            Msg = "Please specify a non tracking Sn!"
                            Return False
                        End If
                End Select
            End If
        Next








        If ddlSides.SelectedIndex = 0 Then
            ' MessageBox("Please select PCB side conut!")
            Msg = "Please select PCB side conut!"
            ddlSides.Focus()
            Return False

        End If


        If txtAssy.Text.Trim = "" Then
            Msg = "Assembly No is missing!"
            txtAssy.Focus()
            Return False
        End If

        If txtDes.Text.Trim = "" Then
            Msg = "Assembly Description is missing!"
            txtDes.Focus()
            Return False
        End If


        If lstNewRoute.Items.Count = 0 Then
            Msg = "Please select process name from the list!"
            lstNewRoute.Focus()
            Return False
        End If
        Return True
    End Function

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
    Dim _Msg As String
    Property Msg() As String
        Get
            Return _Msg
        End Get
        Set(ByVal value As String)
            _Msg = value
        End Set
    End Property




    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click

        If IsPostBack Then
            If Validation() Then
                Try

                    Dim I As Integer
                    Dim TravellerID As String
                    For I = 0 To CheckClass.Items.Count - 1
                        If CheckClass.Items(I).Selected Then

                            TravellerID = txtAssy.Text.Trim & "." & CheckClass.Items(I).Value & "." & ddlSides.SelectedValue

                            AssemblyDB.DeleteAssyTravellerRoute(TravellerID)

                            AssemblyDB.InsertUpdateAssyTravellerInstruction(txtInstruction.Text.Trim, txtAssy.Text.Trim, CheckClass.Items(I).Value, ddlSides.SelectedValue, ViewState("ChkMac"), ViewState("TrackingSNID"), ViewState("NoTrackingSNID"))
                            For J As Integer = 0 To lstNewRoute.Items.Count - 1
                                AssemblyDB.InsertUpdateNewAssemblyAndRoute(txtDes.Text.Trim, txtAssy.Text.Trim, txtRev.Text.Trim, J, lstNewRoute.Items(J).Value, ddlSides.SelectedValue, CheckClass.Items(I).Value)
                            Next
                            ' remove existing  
                            AssemblyDB.DeleteTravellerSFRoute(TravellerID)
                            ' insert new 
                            Dim K As Integer = 0
                            For L As Integer = 0 To ShopFloorSNScan.Items.Count - 1
                                If ShopFloorSNScan.Items(L).Selected Then
                                    AssemblyDB.InsertTravellerSFRoute(TravellerID, K, ShopFloorSNScan.Items(L).Value)
                                    K += 1
                                End If
                            Next

                        End If
                    Next
                    Response.Redirect("UpdateTravellerDoc.aspx?AssyNO=" & txtAssy.Text.Trim, False)
                Catch ex As Exception
                    Session("Exception") = ex
                    Response.Redirect("ErrorPage.aspx", False)
                End Try
            Else
                MessageBox(Msg)
            End If
        End If
    End Sub

    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        Response.Redirect("DataHome.aspx", False)
    End Sub

    Protected Sub ddlSides_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlSides.SelectedIndexChanged

    End Sub
End Class
