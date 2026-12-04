Imports System.data
Imports System.IO
Imports System.Drawing.Imaging
Imports System.Drawing
Imports System.Data.SqlClient
Partial Class ReceivingDetailView
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim receivingID As Integer = Request.QueryString("ReceivingID")
        If Not IsPostBack Then
            Load_Saved_File_ByID(receivingID)
            Dim dsReceivingDetail As DataSet
            dsReceivingDetail = RPT.GetdsReceivingdDetail(receivingID)

            DetailsView1.DataSource = dsReceivingDetail.Tables(0)
            DetailsView1.DataBind()

            DetailsView2.DataSource = dsReceivingDetail.Tables(1)
            DetailsView2.DataBind()
            GridView1.DataSource = dsReceivingDetail.Tables(2)
            GridView1.DataBind()
            If dsReceivingDetail.Tables(3).Rows.Count > 0 Then
                If Not dsReceivingDetail.Tables(3).Rows(0).IsNull("ALotCodeID") Then
                    Dim imgLink As New System.Web.UI.WebControls.HyperLink '' instantiating the control
                    PlaceHolder1.Controls.Add(imgLink)
                    imgLink.ImageUrl = "PopUpImage.aspx?ID=" & dsReceivingDetail.Tables(3).Rows(0)("ALotCodeID")
                    imgLink.Target = "_New"
                End If
            End If
        End If
    End Sub

    'Jerry add new
    Protected Sub Load_Saved_File_ByID(ByVal ID As Integer)
        Dim Str_Conn As String = "Server=172.22.1.51;Database=UnigenDataCollection1;User ID=sa;Password=p@ssw0rd;Trusted_Connection=False;"
        Dim cn As SqlConnection = New SqlConnection(Str_Conn)
        cn.Open()

        Try
            Dim dt As DataTable = New DataTable()
            Dim cmd As SqlCommand = New SqlCommand("ReceivingInspection_Files_GetBy_InspectionID", cn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.Add("@InspectionID", SqlDbType.Int).Value = ID
            Dim adap As SqlDataAdapter = New SqlDataAdapter(cmd)
            adap.Fill(dt)
            If dt.Rows.Count > 0 Then
                GridView_ListFileUploaded.DataSource = dt
                GridView_ListFileUploaded.DataBind()
                lbl_Status_listFileuploaded.Text = "List File Uploaded"
            Else
                lbl_Status_listFileuploaded.Text = "Don't have any file uploaded!"
            End If
        Catch ex As Exception
        Finally
            cn.Close()
        End Try
    End Sub
End Class

