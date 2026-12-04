
Partial Class TravelerSetup2
    Inherits System.Web.UI.Page
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then

            Try





                Dim myAssyNo As String = UCase(Request.QueryString("Assy").ToString)
                Dim MyRev As String = UCase(Request.QueryString("Rev").ToString)
                Dim MyDescription As String = UCase(Request.QueryString("Des").ToString)
                Dim myCust As String = UCase(Request.QueryString("Cust").ToString)
                Dim myCustCode As String = UCase(Request.QueryString("CustCode").ToString)
                Dim Mysides As String = UCase(Request.QueryString("Sides").ToString)

                Dim TravellerID As String = UCase(Request.QueryString("TravellerID").ToString)

                lblCust.Text = myCust
                lblAssyNo.Text = myAssyNo
                lblDes.Text = MyDescription
                lblRev.Text = MyRev
                lblSides.Text = Mysides

                Dim dsRoute As System.Data.DataSet
                dsRoute = CustomerDB.GetdsAssemblyRouteByTravellerID(TravellerID)
                lstExistingRoute.DataSource = dsRoute.Tables(0)
                lstExistingRoute.DataTextField = "ProcessName"
                lstExistingRoute.DataValueField = "ProcessID"
                lstExistingRoute.DataBind()


                Dim dsCustomer As System.Data.DataSet
                dsCustomer = CustomerDB.GetActiveCustomer

                ddlCustomer.DataSource = dsCustomer.Tables(0)
                ddlCustomer.DataTextField = "CustomerName"
                ddlCustomer.DataValueField = "CustomerCode"
                ddlCustomer.SelectedIndex = 0
                ddlCustomer.DataBind()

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



                Dim MyHash As New Hashtable
                MyHash.Add("Select One", 0)
                MyHash.Add("1", 1)
                MyHash.Add("2", 2)

                ddlSides.DataSource = MyHash
                ddlSides.DataTextField = "Key"
                ddlSides.DataValueField = "Value"
                ddlSides.SelectedIndex = 0

                ddlSides.DataBind()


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

                        Dim TempProcessName() As String
                        TempProcessName = lstExistingRoute.Items.Item(intLoopIndex).ToString.Split("(")


                        lstNewRoute.Items.Add(lstExistingRoute.Items.Item(intLoopIndex).ToString & "(" & lstbuffer.Items.Count & ")")
                        '  lstNewRoute.Items.Add(TempProcessName(0) & "(" & lstbuffer.Items.Count & ")")
                        ' lstNewRoute.Items.Insert(intLoopIndex, lstExistingRoute.Items.Item(intLoopIndex))

                        '  Dim SelectedVal() As String
                        '  SelectedVal = lstExistingRoute.SelectedValue
                        Dim TempProcessID() As String
                        TempProcessID = lstExistingRoute.Items(intLoopIndex).Value.Split(".")

                        ' lstbuffer.Items.Add(lstExistingRoute.Items(intLoopIndex).Value & "." & lstbuffer.Items.Count)

                        lstbuffer.Items.Add(TempProcessID(0) & "." & lstbuffer.Items.Count)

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
        CheckBoxList1.Items.Clear()
        For I As Integer = 0 To lstNewRoute.Items.Count - 1
            Dim MyCheckBoxItem As New ListItem
            MyCheckBoxItem.Text = lstNewRoute.Items(I).Text
            MyCheckBoxItem.Value = lstNewRoute.Items(I).Value
            CheckBoxList1.Items.Add(MyCheckBoxItem)
        Next
    End Sub

   

    Protected Sub imbtnRemove_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles imbtnRemove.Click
        If IsPostBack Then
            Try


                If lstNewRoute.SelectedIndex > -1 Then
                    Dim SelectedIndex As Integer = lstNewRoute.SelectedIndex
                    Dim Temp As ListItem
                    Dim Temp1 As ListItem
                    Temp = lstNewRoute.Items(SelectedIndex)
                    Temp1 = lstbuffer.Items(SelectedIndex)
                    lstNewRoute.Items.Remove(Temp)
                    lstbuffer.Items.Remove(Temp1)

                    Dim ItemCnt As Integer = lstNewRoute.Items.Count
                    ' Response.Write(ItemCnt)
                    Dim I As Integer

                    For I = 0 To ItemCnt - 1
                        Dim tempItem() As String
                        Dim TemBuff() As String
                        tempItem = lstNewRoute.Items(I).ToString.Split("(")
                        lstNewRoute.Items.RemoveAt(I)


                        lstNewRoute.Items.Insert(I, tempItem(0) & "(" & I & ")")



                        TemBuff = lstbuffer.Items(I).ToString.Split(".")




                        lstbuffer.Items.RemoveAt(I)
                        lstbuffer.Items.Insert(I, TemBuff(0) & "." & I)


                    Next

                    UpdateCheckListBox()



                End If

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
                    lstNewRoute.Items.Add(lstprocess.SelectedItem.ToString & "(" & lstbuffer.Items.Count & ")")
                    lstbuffer.Items.Add(CType(lstprocess.SelectedValue, String) & "." & lstbuffer.Items.Count)
                    lstNewRoute.SelectedIndex = -1
                    lstbuffer.SelectedIndex = -1
                End If
                UpdateCheckListBox()
            Catch ex As Exception
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx", False)
            End Try

        End If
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
                Dim Temp1 As ListItem

                Temp = lstNewRoute.SelectedItem
                Temp1 = lstbuffer.Items(SelectedIndex)

                lstNewRoute.Items.Remove(Temp)
                lstNewRoute.Items.Insert(SelectedIndex - 1, Temp)

                lstbuffer.Items.Remove(Temp1)
                lstbuffer.Items.Insert(SelectedIndex - 1, Temp1)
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
                Dim Temp1 As ListItem
                Temp = lstNewRoute.SelectedItem
                Temp1 = lstbuffer.Items(SelectedIndex)
                SelectedIndex = lstNewRoute.SelectedIndex

                lstNewRoute.Items.Remove(Temp)
                lstNewRoute.Items.Insert(SelectedIndex + 1, Temp)


                lstbuffer.Items.Remove(Temp1)
                lstbuffer.Items.Insert(SelectedIndex + 1, Temp1)
                UpdateCheckListBox()
            Catch ex As Exception
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx", False)
            End Try
        End If
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        If IsPostBack Then
            Try
                If ddlCustomer.SelectedIndex = 0 Then
                    lblErr.Text = "Please select a customer!"
                    ddlCustomer.Focus()
                    lblErr.ForeColor = Drawing.Color.Red
                    Exit Sub
                Else
                    lblErr.Text = ""
                End If

                If ddlSides.SelectedIndex = 0 Then
                    lblErr.Text = "Please select PCB side conut!"
                    ddlSides.Focus()
                    lblErr.ForeColor = Drawing.Color.Red
                    Exit Sub
                Else
                    lblErr.Text = ""
                End If







                If txtAssy.Text.Trim = "" Then
                    lblErr.Text = "Assembly No is missing!"
                    lblErr.ForeColor = Drawing.Color.Red
                    txtAssy.Focus()
                    Exit Sub
                End If

                If txtDes.Text.Trim = "" Then
                    lblErr.Text = "Assembly Description is missing!"
                    lblErr.ForeColor = Drawing.Color.Red
                    txtDes.Focus()
                    Exit Sub
                End If


                If lstNewRoute.Items.Count = 0 Then
                    lblErr.Text = "Please select process name from the list!"
                    lblErr.ForeColor = Drawing.Color.Red
                    lstNewRoute.Focus()
                    Exit Sub
                End If


                Dim I As Integer
                Dim TravellerID As String
                For I = 0 To CheckClass.Items.Count - 1
                    If CheckClass.Items(I).Selected Then
                        TravellerID = txtAssy.Text.Trim & "." & CheckClass.Items(I).Value & "." & ddlSides.SelectedValue

                        AssemblyDB.DeleteAssyTravellerRoute(TravellerID)
                        '  AssemblyDB.InsertUpdateAssyTravellerInstruction(txtInstruction.Text.Trim, txtAssy.Text.Trim, ddlCustomer.SelectedValue, CheckClass.Items(I).Value, ddlSides.SelectedValue)
                        For J As Integer = 0 To lstNewRoute.Items.Count - 1
                            Dim Index() As String
                            Index = lstbuffer.Items(J).Text.Split(".")
                            ' AssemblyDB.InsertUpdateNewAssemblyAndRoute(txtDes.Text.Trim, txtAssy.Text.Trim, txtRev.Text.Trim, ViewState("CustomerID").ToString.Trim, J, Index(0), ddlSides.SelectedValue, CheckClass.Items(I).Value)
                        Next
                    End If
                Next

                '    Session("Assy") = txtAssy.Text.Trim


                Response.Redirect("UpdateTravellerDoc.aspx?AssyNO=" & txtAssy.Text.Trim, False)
            Catch ex As Exception
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx", False)
            End Try
        End If
    End Sub

    Protected Sub ddlCustomer_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlCustomer.SelectedIndexChanged
        If IsPostBack Then
            ViewState("CustomerID") = ddlCustomer.SelectedValue
        End If

    End Sub

    Protected Sub txtInstruction0_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtInstruction0.TextChanged

    End Sub

    Protected Sub ddlSides_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlSides.SelectedIndexChanged

    End Sub
End Class
