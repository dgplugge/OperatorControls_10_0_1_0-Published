Imports System.IO
Imports FlowDataTypes
Imports SvgNet
Imports Svg

Public Class frmFlowDataViewII

    Private mFlowDataView As FlowDataView
    Public Property FlowDataView() As FlowDataView
        Get
            Return mFlowDataView
        End Get
        Set(ByVal value As FlowDataView)
            mFlowDataView = value
        End Set
    End Property

    Public Sub New(view As FlowDataView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        FlowDataView = view

    End Sub

    Public Property GateCreation

    Public Sub BuildParXList()

        lstParX.Items.Clear()
        lstParX.Items.Add("X-Axis")
        For Each item In FlowDataView.ParameterList
            lstParX.Items.Add(item)
        Next
        lstParX.SelectedIndex = FlowDataView.ParX

    End Sub

    Public Sub BuildParYList()

        lstParY.Items.Clear()
        lstParY.Items.Add("Y-Axis")
        For Each item In FlowDataView.ParameterList
            lstParY.Items.Add(item)
        Next
        lstParY.SelectedIndex = FlowDataView.ParY

    End Sub

    Private NoAction As Boolean = True

    Public Sub BuildParameterLists()

        NoAction = True

        BuildParXList()
        BuildParYList()

        NoAction = False

        '        FormView.TriggerChangeParameterEvent()

    End Sub

    Public Sub ReflectRunsList()

        lstRuns.Items.Clear()
        If FlowDataView.RunsList.Count = 0 Then
            txtDataPath.Text = "No Data Found"
        Else
            For Each item In FlowDataView.RunsList
                lstRuns.Items.Add(item)
            Next
            'lstRuns.SelectedIndex = 40
            lstRuns.SelectedIndex = FlowDataView.RunsList.Count - 1
        End If
        lstRuns.Refresh()

    End Sub

    Function GetData() As Boolean

        GetData = False
        If fbdRuns.ShowDialog = Windows.Forms.DialogResult.OK Then

            Dim source = "D:\FCS Data\E20200198_16-Apr-12_14!28"
            GetData = True
            FlowDataView.AddDataPath(fbdRuns.SelectedPath)
        End If

    End Function

    Function GetDataTest() As Boolean

        GetDataTest = False
        '        If fbdRuns.ShowDialog = Windows.Forms.DialogResult.OK Then

        Dim source = "D:\FCS Data\E20200198_16-Apr-12_14!28"
        GetDataTest = True
        '        FormFlowDataView.AddDataPath(fbdRuns.SelectedPath)
        FlowDataView.AddDataPath(source)
        '        End If

    End Function

    Public Sub ReflectFileList()

        lstFcsFiles.Items.Clear()
        For Each item In FlowDataView.RunFileList
            lstFcsFiles.Items.Add(System.IO.Path.GetFileName(item))
        Next
        lstFcsFiles.SelectedIndex = 0

    End Sub

    Public Sub ReflectUnscatter()

        OxyPlotDisplay.Model = GateCreation.CurrentModel
        OxyPlotDisplay.Show()

    End Sub

    Public Sub TestImage()

        Dim image1 As Image = Image.FromFile("george.png")
        OxyPlotDisplay.BackgroundImage = image1

    End Sub

    Private Sub ExtractSource()

        mSourceText = ""
        Dim file = "FileToRead.txt"
        Dim sr As StreamReader
        If System.IO.File.Exists(file) Then
            Try
                sr = New StreamReader(file)
                mSourceText = sr.ReadToEnd
                sr.Close()
            Catch ex As Exception
            End Try
        End If
    End Sub

    Private mSourceText = Nothing
    Public ReadOnly Property SourceText() As ArrayList
        Get
            If mSourceText Is Nothing Then ExtractSource()
            Return mSourceText
        End Get
    End Property

    Private mGateCreationHistogram = Nothing
    Public Property GateCreationHistogram() As GateCreationHistogram
        Get
            If mGateCreationHistogram Is Nothing Then mGateCreationHistogram = New GateCreationHistogram(Me)
            Return mGateCreationHistogram
        End Get
        Set(ByVal value As GateCreationHistogram)
            mGateCreationHistogram = value
        End Set
    End Property

    ' xyzzy
    Public Sub ReflectHistogram()

        GateCreationHistogram = New GateCreationHistogram(Me)
        GateCreationHistogram.Form = Me
        GateCreationHistogram.ParHistogram = FlowDataView.ParHistogram
        GateCreationHistogram.CreateHistogramModel()
        OxyPlotDisplay.Model = GateCreationHistogram.CurrentModel
        OxyPlotDisplay.Show()

    End Sub

    Private mGateCreationRect As GateCreation
    Public Property GateCreationRect() As GateCreation
        Get
            Return mGateCreationRect
        End Get
        Set(ByVal value As GateCreation)
            mGateCreationRect = value
        End Set
    End Property


    Public Sub ReflectNewContour()

        If CurrentGateType = GateCreationTypes.DualGateType.Rect Then
            GateCreation = New GateCreationRect(Me)
        Else
            GateCreation = New GateCreationPoly(Me)
        End If
        GateCreation.CreateNewModel()

        OxyPlotDisplay.Model = GateCreation.CurrentModel
        OxyPlotDisplay.Show()

    End Sub

    Private mOxyPlotDisplay = Nothing
    Public ReadOnly Property OxyPlotDisplay() As OxyPlot.WindowsForms.PlotView
        Get
            If mOxyPlotDisplay Is Nothing Then mOxyPlotDisplay = New OxyPlot.WindowsForms.PlotView
            Return mOxyPlotDisplay
        End Get
    End Property

    Public Sub ReflectOxyplot()

        OxyPlotDisplay.Dock = DockStyle.Fill
        OxyPlotDisplay.Model = New OxyPlot.PlotModel()

        Dim cs As OxyPlot.Series.ContourSeries = New OxyPlot.Series.ContourSeries()
        cs.ColumnCoordinates = OxyPlot.ArrayBuilder.CreateVector(-3, 3, 0.05)
        cs.RowCoordinates = OxyPlot.ArrayBuilder.CreateVector(-3.1, 3.1, 0.05)
        cs.ContourColors = {OxyPlot.OxyColors.SeaGreen, OxyPlot.OxyColors.RoyalBlue, OxyPlot.OxyColors.IndianRed}
        cs.Data = peaks(cs.ColumnCoordinates, cs.RowCoordinates)
        OxyPlotDisplay.Model.Series.Add(cs)

        gbPlotArea.Controls.Add(OxyPlotDisplay)

    End Sub

    ' xyzzy
    Public Sub ReflectNewScatter()

        If CurrentGateType = GateCreationTypes.DualGateType.Rect Then
            GateCreation = New GateCreationRect(Me)
        Else
            GateCreation = New GateCreationPoly(Me)
        End If
        GateCreation.CreateNewModel(FlowDataView.Resolution)

        OxyPlotDisplay.Model = GateCreation.CurrentModel
        OxyPlotDisplay.Dock = DockStyle.Fill
        gbPlotArea.Controls.Add(OxyPlotDisplay)
        OxyPlotDisplay.Show()

    End Sub

    Public Sub ReflectRectGateScatter()

        Dim TopLeft = GateCreation.TopLeft
        Dim TopRight = GateCreation.TopRight
        Dim BottomLeft = GateCreation.BottomLeft
        Dim BottomRight = GateCreation.BottomRight
        GateCreation = New GateCreationRect(Me)

        GateCreation.TopLeft = TopLeft
        GateCreation.TopRight = TopRight
        GateCreation.BottomLeft = BottomLeft
        GateCreation.BottomRight = BottomRight
        GateCreation.UpdateGatedModel()

        OxyPlotDisplay.Model = GateCreation.CurrentModel
        OxyPlotDisplay.Show()

    End Sub

    Public Sub ReflectPolyGateScatter()

        Dim XPolyVerts = GateCreation.XPolyVertsArray
        Dim YPolyVerts = GateCreation.YPolyVertsArray
        GateCreation = New GateCreationPoly(Me)

        GateCreation.UpdateGatedModel()
        GateCreation.AssignVerts(XPolyVerts, YPolyVerts)

        OxyPlotDisplay.Model = GateCreation.CurrentModel
        OxyPlotDisplay.Show()

    End Sub

    Public Sub ReflectGatePercent()

        txtPercent.Text = String.Format("{0:0.00}", (FlowDataView.GatePercent * 100.0))

    End Sub

    Private Sub TrackBarDots_Scroll(sender As System.Object, e As System.EventArgs) Handles TrackBarDots.Scroll

        FlowDataView.DotPercent = TrackBarDots.Value

    End Sub

    Private Sub TrackBarDots_MouseUp(sender As System.Object, e As System.EventArgs) Handles TrackBarDots.MouseUp

        FlowDataView.DotPercent = TrackBarDots.Value
        FlowDataView.TriggerChangeDotsEvent()

    End Sub

    Private Sub SavePlot()

        Dim sw As StreamWriter = New System.IO.StreamWriter("george.svg")
        '        pngExporter.Export(CurrentModel, sw.BaseStream)
        If FlowDataView.CurrentPlotType = GateCreationTypes.PlotType.Histogram Then
            OxyPlot.WindowsForms.PngExporter.Export(GateCreationHistogram.CurrentModel, "george.png", 640, 640)
            '            WindowsForms.PngExporter.Export(GateCreationHistogram.CurrentModel, sw.BaseStream, 640, 640, True, Nothing)
        Else
            OxyPlot.WindowsForms.PngExporter.Export(GateCreation.CurrentModel, "george.png", 640, 640)
            '            WindowsForms.PngExporter.Export(GateCreation.CurrentModel, sw.BaseStream, 640, 640, True, Nothing)
        End If
        sw.Close()
        TestImage()

    End Sub

    Private Sub cmdSaveGate_Click(sender As System.Object, e As System.EventArgs) Handles cmdSaveGate.Click

        FlowDataView.TriggerSaveGateEvent()

    End Sub

    Private mCurrentGateState As GateCreationTypes.GateCreateState
    Public Property CurrentGateState() As GateCreationTypes.GateCreateState
        Get
            Return mCurrentGateState
        End Get
        Set(ByVal value As GateCreationTypes.GateCreateState)
            mCurrentGateState = value
        End Set
    End Property

    Private Sub ReSetGateState()

        If togPoly.Checked Then
            CurrentGateType = GateCreationTypes.DualGateType.Poly
            CurrentGateState = GateCreationTypes.GateCreateState.Create
        Else
            CurrentGateType = GateCreationTypes.DualGateType.Rect
            CurrentGateState = GateCreationTypes.GateCreateState.Create
        End If

    End Sub

    Private Sub lstFcsFiles_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles lstFcsFiles.SelectedIndexChanged

        CurrentGateState = GateCreationTypes.GateCreateState.Create
        FlowDataView.CurrentFileIndex = lstFcsFiles.SelectedIndex
        FlowDataView.TriggerNewFileEvent()

    End Sub

    Private Sub cmdClose_Click(sender As System.Object, e As System.EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub

    Public Sub ReflectHeader()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectHeader))
        Else
            Dim key As DictionaryEntry
            lstHeader.Items.Clear()
            For Each key In FlowDataView.HeaderHash
                lstHeader.Items.Add(key.Key)
                If key.Key.ToString.ToLower = "$tot" Then lstHeader.SelectedIndex = lstHeader.Items.Count - 1
            Next
        End If

    End Sub

    Public Sub ReflectCountourFlag()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectCountourFlag))
        Else
            togContour.Checked = FlowDataView.ContourFlag
        End If

    End Sub

    Private Sub frmFlowWorkView_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

        '        FormView.PlotWidth = OxyPlotDisplay.Width
        '       FormView.PlotHeight = OxyPlotDisplay.Height

        'togContour.Checked = FormView.ContourFlag

        FlowDataView.TriggerLoadEvent()

    End Sub

    Private Sub lstRuns_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles lstRuns.SelectedIndexChanged

        FlowDataView.CurrentRun = lstRuns.SelectedItem
        FlowDataView.TriggerNewRunEvent()

    End Sub

    Private Sub lstParX_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles lstParX.SelectedIndexChanged

        If NoAction Then Exit Sub
        If lstParX.SelectedIndex = FlowDataView.ParX Then Exit Sub
        FlowDataView.ParX = lstParX.SelectedIndex
        FlowDataView.TriggerChangeParameterEvent()

    End Sub

    Private Sub lstParY_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles lstParY.SelectedIndexChanged

        If NoAction Then Exit Sub
        If lstParY.SelectedIndex = FlowDataView.ParY Then Exit Sub
        FlowDataView.ParY = lstParY.SelectedIndex
        FlowDataView.TriggerChangeParameterEvent()

    End Sub

    Public Sub ReflectGateName()

        txtName.Text = FlowDataView.GateName

    End Sub

    Private Sub cmdClear_Click(sender As System.Object, e As System.EventArgs) Handles cmdClear.Click

        CurrentGateState = GateCreationTypes.GateCreateState.Create

        FlowDataView.TriggerNewFileEvent()

    End Sub

    Private Sub GateExpand()

        If FlowDataView.CurrentPlotType = GateCreationTypes.PlotType.Dual Then
            GateCreation.GateExpand()
        Else
            GateCreationHistogram.GateExpand()
        End If

    End Sub

    Private Sub cmdExpand_Click(sender As System.Object, e As System.EventArgs) Handles cmdExpand.Click

        GateExpand()

    End Sub

    Private Sub GateContract()

        If FlowDataView.CurrentPlotType = GateCreationTypes.PlotType.Dual Then
            GateCreation.GateContract()
        Else
            GateCreationHistogram.GateContract()
        End If

    End Sub

    Private Sub cmdGateContract_Click(sender As System.Object, e As System.EventArgs) Handles cmdGateContract.Click

        GateContract()

    End Sub

    Private Sub lstHeader_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles lstHeader.SelectedIndexChanged

        If FlowDataView.HeaderHash.ContainsKey(lstHeader.SelectedItem) Then txtHeaderVal.Text = FlowDataView.HeaderHash(lstHeader.SelectedItem)

    End Sub

    Private Sub txtName_TextChanged(sender As System.Object, e As System.EventArgs) Handles txtName.TextChanged

        FlowDataView.GateName = txtName.Text

    End Sub

    Private mCurrentGateType As GateCreationTypes.DualGateType
    Public Property CurrentGateType() As GateCreationTypes.DualGateType
        Get
            Return mCurrentGateType
        End Get
        Set(ByVal value As GateCreationTypes.DualGateType)
            mCurrentGateType = value
        End Set
    End Property

    Public Sub ReflectGateState()

        If FlowDataView.CurrentPlotType = GateCreationTypes.PlotType.Dual Then
            togPoly.Enabled = True
            togPoly.Checked = (CurrentGateType = GateCreationTypes.DualGateType.Poly)
        Else
            togPoly.Enabled = False
        End If

    End Sub

    Private Sub togPoly_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles togPoly.CheckedChanged

        If togPoly.Checked Then
            CurrentGateType = GateCreationTypes.DualGateType.Poly
            CurrentGateState = GateCreationTypes.GateCreateState.Create
        Else
            CurrentGateType = GateCreationTypes.DualGateType.Rect
            CurrentGateState = GateCreationTypes.GateCreateState.Create
        End If

        FlowDataView.TriggerNewFileEvent()

    End Sub

    Private Sub togContour_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles togContour.CheckedChanged

        If FlowDataView.ContourFlag = togContour.Checked Then Exit Sub
        FlowDataView.ContourFlag = togContour.Checked
        FlowDataView.TriggerChangeFormatEvent()

    End Sub

    Private Sub OxyPlotDisplay_Click(sender As System.Object, e As System.EventArgs)

    End Sub

    Function peaks(ByVal xin() As Double, ByVal yin() As Double) As Double(,)

        Dim ni As Integer = xin.Length
        Dim nj As Integer = yin.Length
        Dim res(ni - 1, nj - 1), x, y As Double
        Dim k As Integer = 0

        For i As Integer = 0 To ni - 1
            x = xin(i)
            For j As Integer = 0 To nj - 1
                y = yin(j)

                res(i, j) = 3 * (1 - x) * (1 - x) * Math.Exp(-(x * x) - (y + 1) * (y + 1)) _
                       - 10 * (x / 5 - x * x * x - y * y * y * y * y) * Math.Exp(-x * x - y * y) _
                       - 1.0 / 3 * Math.Exp(-(x + 1) * (x + 1) - y * y)

                k = k + 1
            Next
        Next
        Return res

    End Function


    Private Sub cmdBrowse_Click(sender As System.Object, e As System.EventArgs) Handles cmdBrowse.Click



    End Sub

    Private Sub CreateSVG()

        Dim SW = New System.IO.StreamWriter(FlowDataView.ExportSpec)
        OxyPlot.SvgExporter.Export(OxyPlotDisplay.Model, SW.BaseStream, OxyPlotDisplay.Model.Width, OxyPlotDisplay.Model.Height, True)

    End Sub

    Private Sub CreateEMF()

        Dim SW = New System.IO.StreamWriter(FlowDataView.ExportSpec)
        OxyPlot.SvgExporter.Export(OxyPlotDisplay.Model, SW.BaseStream, OxyPlotDisplay.Model.Width, OxyPlotDisplay.Model.Height, True)


        Dim svgdoc = SvgDocument.Open(FlowDataView.ExportSpec)
        Dim svgbitmap = svgdoc.Draw()

        Dim Model = DirectCast(Me.gbPlotArea.Controls.Item(0), OxyPlot.WindowsForms.PlotView).ActualModel
        Dim plotview As OxyPlot.WindowsForms.PlotView = DirectCast(Model.PlotView, OxyPlot.WindowsForms.PlotView)

        Clipboard.SetDataObject(Me.gbPlotArea, True)
        If (Clipboard.GetDataObject().GetDataPresent(DataFormats.Bitmap)) Then Me.gbPlotArea = Clipboard.GetDataObject().GetData(DataFormats.Bitmap)

        Dim data As IDataObject = Clipboard.GetDataObject()

        Dim info = data

    End Sub

    Private Sub GrabIt()

        Dim oxy = gbPlotArea.Controls.Item(0)
        Clipboard.SetDataObject(oxy.GetType, True)

        Dim data As IDataObject = Clipboard.GetDataObject()

        Dim info = data

    End Sub

    Private Sub cmdExport_Click(sender As System.Object, e As System.EventArgs) Handles cmdExport.Click

        GrabIt()

        Select Case FlowDataView.CurrentExportFormat.ToLower
            Case "svg"
                CreateSVG()
            Case "png"
                OxyPlot.WindowsForms.PngExporter.Export(OxyPlotDisplay.Model, FlowDataView.ExportSpec, OxyPlotDisplay.Model.Width, OxyPlotDisplay.Model.Height)
            Case "eps"
                Dim SW = New System.IO.StreamWriter(FlowDataView.ExportSpec)
                Dim exporter = New OxyPlot.SvgExporter()
                exporter.Export(OxyPlotDisplay.Model, SW.BaseStream)
            Case "pdf"
                Dim SW = New System.IO.StreamWriter(FlowDataView.ExportSpec)
                OxyPlot.PdfExporter.Export(OxyPlotDisplay.Model, SW.BaseStream, OxyPlotDisplay.Model.Width, OxyPlotDisplay.Model.Height)
            Case "emf"
                CreateEMF()
            Case Else
        End Select



        '        FormView.TriggerExportEvent()

    End Sub

    Public Sub ReflectFormats()

        lstFormats.Items.Clear()
        For Each item In FlowDataView.ExportFormats
            lstFormats.Items.Add(item)
        Next
        lstFormats.SelectedIndex = 0

    End Sub

    Private Sub lstFormats_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles lstFormats.SelectedIndexChanged

        FlowDataView.CurrentExportFormat = lstFormats.SelectedItem

    End Sub

    Private Sub gbPlotArea_Enter(sender As Object, e As EventArgs) Handles gbPlotArea.Enter

        Dim info = OxyPlotDisplay.Model.Axes(1)
        Dim info2 = OxyPlotDisplay.Model.Axes(0)

    End Sub

End Class


