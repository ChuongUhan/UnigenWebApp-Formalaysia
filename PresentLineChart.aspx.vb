
Partial Class PresentLineChart
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Dim c As LineChart = New LineChart(640, 480, Page)
        c.strTitle = "My Line Chart"
        c.ftXorigin = 0
        c.ftScaleX = 500
        c.ftXdivs = 5

        c.ftYorigin = 0
        c.ftScaleY = 600
        c.ftYdivs = 5


        c.AddValue(20, 50)
        c.AddValue(40, 100)
        c.AddValue(60, 150)
        c.AddValue(80, 450)

        c.AddValue(100, 50)
        c.AddValue(120, 100)
        c.AddValue(140, 150)
        c.AddValue(200, 450)



        c.Draw()





    End Sub
End Class
