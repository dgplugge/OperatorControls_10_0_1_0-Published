Imports OxyPlot.Series
Imports OxyPlot
Imports FlowDataTypes
Imports OxyPlot.Axes.Axis

Public Class GateCreationRect
    Inherits GateCreation

    Private mForm As frmFlowDataViewII
    Public Property Form() As frmFlowDataViewII
        Get
            Return mForm
        End Get
        Set(ByVal value As frmFlowDataViewII)
            mForm = value
        End Set
    End Property

    Public Sub New(form As frmFlowDataViewII)

        mForm = form

    End Sub

    Private mCurrentModel As PlotModel
    Public Property CurrentModel() As PlotModel
        Get
            Return mCurrentModel
        End Get
        Set(ByVal value As PlotModel)
            mCurrentModel = value
        End Set
    End Property

    Private mCurrentGateSeries = Nothing
    Public Property CurrentGateSeries() As LineSeries
        Get
            If mCurrentGateSeries Is Nothing Then mCurrentGateSeries = New LineSeries
            Return mCurrentGateSeries
        End Get
        Set(ByVal value As LineSeries)
            mCurrentGateSeries = value
        End Set
    End Property

    Private mUnscatterSeries As ScatterSeries
    Public Property UnscatterSeries() As ScatterSeries
        Get
            Return mUnscatterSeries
        End Get
        Set(ByVal value As ScatterSeries)
            mUnscatterSeries = value
        End Set
    End Property

    Private mScatterSeries As ScatterSeries
    Public Property ScatterSeries() As ScatterSeries
        Get
            Return mScatterSeries
        End Get
        Set(ByVal value As ScatterSeries)
            mScatterSeries = value
        End Set
    End Property

    Private mContourSeries As ContourSeries
    Public Property ContourSeries() As ContourSeries
        Get
            Return mContourSeries
        End Get
        Set(ByVal value As ContourSeries)
            mContourSeries = value
        End Set
    End Property

    Private StartLocation As OxyPlot.DataPoint
    Private CurrentLocation As OxyPlot.DataPoint

    Private AnchorPosition As DataPoint
    Private NewPosition As DataPoint
    Private OffSetPosition As DataPoint

    Private ExistingGate As Boolean = False

    Private PreviousPosition As DataPoint

    Private Sub DualMouseGateMove()

        ' xxyyzz
        RemovePreviousGate()

        UpdateMoveGate()

        Form.OxyPlotDisplay.Refresh()

    End Sub

    Private Sub AddNewDualGate()

        TopLeft = New DataPoint(AnchorPosition.X, AnchorPosition.Y)
        TopRight = New DataPoint(NewPosition.X, AnchorPosition.Y)
        BottomRight = New DataPoint(NewPosition.X, NewPosition.Y)
        BottomLeft = New DataPoint(AnchorPosition.X, NewPosition.Y)
        CurrentGateSeries.Points.Add(TopLeft)
        CurrentGateSeries.Points.Add(TopRight)
        CurrentGateSeries.Points.Add(BottomRight)
        CurrentGateSeries.Points.Add(BottomLeft)
        CurrentGateSeries.Points.Add(TopLeft)

    End Sub

    Private Sub MoveRectGate()

        TopLeft = New DataPoint(AnchorPosition.X, AnchorPosition.Y)
        TopRight = New DataPoint(NewPosition.X, AnchorPosition.Y)
        BottomRight = New DataPoint(NewPosition.X, NewPosition.Y)
        BottomLeft = New DataPoint(AnchorPosition.X, NewPosition.Y)
        CurrentGateSeries.Points.Add(TopLeft)
        CurrentGateSeries.Points.Add(TopRight)
        CurrentGateSeries.Points.Add(BottomRight)
        CurrentGateSeries.Points.Add(BottomLeft)
        CurrentGateSeries.Points.Add(TopLeft)

    End Sub

    Private Sub DualMouseRubberbandMove()

        RemovePreviousGate()

        MoveRectGate()

        Form.OxyPlotDisplay.Refresh()

    End Sub

    Private Sub MouseUpCreate()

        Form.CurrentGateState = GateCreationTypes.GateCreateState.Move

        Form.OxyPlotDisplay.Refresh()

        Form.FlowDataView.HiX = CurrentGateSeries.Points(0).X
        Form.FlowDataView.LoX = CurrentGateSeries.Points(0).X
        Form.FlowDataView.HiY = CurrentGateSeries.Points(0).Y
        Form.FlowDataView.LoY = CurrentGateSeries.Points(0).Y
        For Each item In CurrentGateSeries.Points
            If item.X > Form.FlowDataView.HiX Then Form.FlowDataView.HiX = item.X
            If item.Y > Form.FlowDataView.HiY Then Form.FlowDataView.HiY = item.Y
            If item.X < Form.FlowDataView.LoX Then Form.FlowDataView.LoX = item.X
            If item.Y < Form.FlowDataView.LoY Then Form.FlowDataView.LoY = item.Y
        Next

        Form.FlowDataView.TriggerGateSetEvent()

    End Sub

    Private Sub MouseUpMove()

        Form.OxyPlotDisplay.Refresh()

        Form.FlowDataView.HiX = CurrentGateSeries.Points(0).X
        Form.FlowDataView.LoX = CurrentGateSeries.Points(0).X
        Form.FlowDataView.HiY = CurrentGateSeries.Points(0).Y
        Form.FlowDataView.LoY = CurrentGateSeries.Points(0).Y
        For Each item In CurrentGateSeries.Points
            If item.X > Form.FlowDataView.HiX Then Form.FlowDataView.HiX = item.X
            If item.Y > Form.FlowDataView.HiY Then Form.FlowDataView.HiY = item.Y
            If item.X < Form.FlowDataView.LoX Then Form.FlowDataView.LoX = item.X
            If item.Y < Form.FlowDataView.LoY Then Form.FlowDataView.LoY = item.Y
        Next

        Form.FlowDataView.TriggerGateSetEvent()

    End Sub



    Private Sub RecordInfo(name As String)

        Form.ListBox1.Items.Add(name)
        Form.ListBox1.Refresh()

    End Sub

    Private Sub MouseMoveCreateGateHandler(sender As Object, e As OxyMouseEventArgs)

        RecordInfo(System.Reflection.MethodInfo.GetCurrentMethod.Name)

        PreviousPosition = NewPosition
        NewPosition = Axes.Axis.InverseTransform(e.Position, CurrentModel.Axes(0), CurrentModel.Axes(1))

        DualMouseRubberbandMove()

    End Sub


    Private Sub RemoveMouseHandlers()

        RemoveHandler CurrentModel.MouseMove, AddressOf MouseMoveMoveGateHandler
        RemoveHandler CurrentModel.MouseMove, AddressOf MouseMoveCreateGateHandler
        RemoveHandler CurrentModel.MouseUp, AddressOf MouseUpMoveGateHandler
        RemoveHandler CurrentModel.MouseUp, AddressOf MouseUpCreateGateHandler

    End Sub

    Private Sub MouseUpCreateGateHandler(sender As Object, e As OxyMouseEventArgs)

        RecordInfo(System.Reflection.MethodInfo.GetCurrentMethod.Name)

        RemoveAllHandlers()
        MouseUpCreate()
        RemoveHandler CurrentModel.MouseDown, AddressOf MouseDownCreateGateHandler

        Dim info = sender

    End Sub

    ' xyzzy
    Public Sub CreateNewModel(reso As Int64)

        CurrentModel = New PlotModel()

        CurrentModel.Title = System.IO.Path.GetFileNameWithoutExtension(Form.FlowDataView.CurrentRun)
        CurrentModel.TitleFontSize = 9.0
        ' Define X-Axis
        Dim Xaxis = New Axes.LinearAxis()
        Xaxis.Maximum = reso
        Xaxis.Minimum = 0
        Xaxis.Position = Axes.AxisPosition.Bottom
        Xaxis.Title = Form.FlowDataView.ParameterList(Form.FlowDataView.ParX - 1)
        CurrentModel.Axes.Add(Xaxis)

        'Define Y-Axis
        Dim Yaxis = New Axes.LinearAxis()
        Yaxis.Maximum = reso
        Yaxis.Minimum = 0
        Yaxis.Title = Form.FlowDataView.ParameterList(Form.FlowDataView.ParY - 1)
        CurrentModel.Axes.Add(Yaxis)

        RemoveAllHandlers()

        ' xxxyyy 
        If Form.CurrentGateState = GateCreationTypes.GateCreateState.Create Then
            AddHandler CurrentModel.MouseDown, AddressOf MouseDownCreateGateHandler
        Else
            AddHandler CurrentModel.MouseDown, AddressOf MouseDownMoveGateHandler
        End If

        CreateOxyDual()

        If (CurrentGateSeries IsNot Nothing) Then
            CurrentGateSeries = New LineSeries
            CurrentGateSeries.Color = OxyColors.Purple

            CurrentModel.Series.Add(CurrentGateSeries)
        End If

    End Sub

    Private Sub CreateOxyDual()

        If Form.FlowDataView.ContourFlag Then
            CreateOxyContour()
        Else
            CreateOxyScatter()
        End If

    End Sub

    Public Sub CreateOxyDualModel()

        CurrentModel = New PlotModel()

        CurrentModel.Title = System.IO.Path.GetFileNameWithoutExtension(Form.FlowDataView.CurrentRun)
        CurrentModel.TitleFontSize = 9.0
        ' Define X-Axis
        Dim Xaxis = New Axes.LinearAxis()
        Xaxis.Maximum = 1024
        Xaxis.Minimum = 0
        Xaxis.Position = Axes.AxisPosition.Bottom
        Xaxis.Title = Form.FlowDataView.ParameterList(Form.FlowDataView.ParX - 1)
        CurrentModel.Axes.Add(Xaxis)

        'Define Y-Axis
        Dim Yaxis = New Axes.LinearAxis()
        Yaxis.Maximum = 1024
        Yaxis.Minimum = 0
        Yaxis.Title = Form.FlowDataView.ParameterList(Form.FlowDataView.ParY - 1)
        CurrentModel.Axes.Add(Yaxis)

    End Sub

    Private Sub UpdateOxyScatter()

        '        CurrentModel.Series.Remove(ScatterSeries)
        ScatterSeries = New ScatterSeries()
        ScatterSeries.MarkerType = MarkerType.Circle
        Dim sz = 1
        Dim x
        Dim y
        Dim total As Integer = (Form.FlowDataView.DotPercent / 100.0) * Form.FlowDataView.ParScatterX.Count - 1
        For idx = 0 To total
            x = Form.FlowDataView.ParScatterX(idx)
            y = Form.FlowDataView.ParScatterY(idx)
            ScatterSeries.Points.Add(New ScatterPoint(x, y, sz))
        Next
        ScatterSeries.MarkerStroke = OxyColors.DarkSalmon
        CurrentModel.Series.Add(ScatterSeries)

    End Sub

    Private Sub CreateOxyScatter()

        ScatterSeries = New ScatterSeries()
        ScatterSeries.MarkerType = MarkerType.Circle
        Dim sz = 1
        Dim x
        Dim y
        Dim total As Integer = (Form.FlowDataView.DotPercent / 100.0) * Form.FlowDataView.ParScatterX.Count - 1
        For idx = 0 To total
            x = Form.FlowDataView.ParScatterX(idx)
            y = Form.FlowDataView.ParScatterY(idx)
            ScatterSeries.Points.Add(New ScatterPoint(x, y, sz))
        Next
        ScatterSeries.MarkerStroke = OxyColors.Red

        CurrentModel.Series.Add(ScatterSeries)

    End Sub

    Private mDataResolution As Double = 1024.0
    Public Property DataResolution() As Double
        Get
            Return mDataResolution
        End Get
        Set(ByVal value As Double)
            mDataResolution = value
        End Set
    End Property

    Private mBucketSize = Nothing
    Public ReadOnly Property BucketSize() As Double
        Get
            If mBucketSize Is Nothing Then
                mBucketSize = DataResolution / CDbl(DisplayResolution)
            End If
            Return mBucketSize
        End Get
    End Property

    Private mDisplayResolution As Integer = 32
    Public Property DisplayResolution() As Integer
        Get
            Return mDisplayResolution
        End Get
        Set(ByVal value As Integer)
            mDisplayResolution = value
        End Set
    End Property

    Private Sub CreateOxyContour()

        ContourSeries = New ContourSeries()

        Dim dat = Form.FlowDataView.Contour

        Dim sz = Form.FlowDataView.Contour.GetUpperBound(0)

        ContourSeries.ColumnCoordinates = ArrayBuilder.CreateVector(1.0, DataResolution, BucketSize)
        ContourSeries.RowCoordinates = ArrayBuilder.CreateVector(1.0, DataResolution, BucketSize)
        '        ContourSeries.LabelOn = False

        '        Dim high = dat.Max2D * 0.7
        Dim high = 1201 * 0.7
        Dim lo = 2.0
        Dim LevelCount = 5
        Dim Increment = (high - lo) / (2 ^ LevelCount)


        Dim levels(LevelCount) As Double
        levels(0) = lo
        For idx = 1 To LevelCount
            levels(idx) = levels(idx - 1) + Increment * (2 ^ (idx - 1))
        Next

        ContourSeries.ContourLevels = levels
        ContourSeries.ContourColors = {OxyColors.Aquamarine, OxyColors.Aqua, OxyColors.CadetBlue, OxyColors.Blue, OxyColors.DarkBlue, OxyColors.Black}

        Dim datdbl As Double(,)

        ReDim datdbl(sz, sz)
        For ridx = 0 To sz
            For cidx = 0 To sz
                datdbl(cidx, ridx) = CDbl(dat(cidx, ridx))
                datdbl(cidx, ridx) = CDbl(dat(cidx, ridx))
            Next
        Next

        ContourSeries.Data = datdbl
        CurrentModel.Series.Add(ContourSeries)

    End Sub

    Private Sub CreateOxyContourXXX()

        ContourSeries = New ContourSeries()

        Dim dat(DisplayResolution, DisplayResolution) As Double

        Dim sz = 1
        Dim x
        Dim y
        Dim max = Form.FlowDataView.ParScatterX.ToArray().Distinct().Max()
        Dim cnt = Form.FlowDataView.ParScatterX.Count

        Dim total As Integer = (Form.FlowDataView.DotPercent / 100.0) * Form.FlowDataView.ParScatterX.Count - 1
        For idx = 0 To total
            x = Form.FlowDataView.ParScatterX(idx) / Int(BucketSize)
            y = Form.FlowDataView.ParScatterY(idx) / Int(BucketSize)
            dat(x, y) = dat(x, y) + 1
        Next

        ContourSeries.ColumnCoordinates = ArrayBuilder.CreateVector(1.0, DataResolution, BucketSize)
        ContourSeries.RowCoordinates = ArrayBuilder.CreateVector(1.0, DataResolution, BucketSize)
        '        ContourSeries.LabelOn = False

        Dim high = dat.Max2D * 0.7
        Dim lo = 2.0
        Dim LevelCount = 5
        Dim Increment = (high - lo) / (2 ^ LevelCount)


        Dim levels(LevelCount) As Double
        levels(0) = lo
        For idx = 1 To LevelCount
            levels(idx) = levels(idx - 1) + Increment * (2 ^ (idx - 1))
        Next

        ContourSeries.ContourLevels = levels
        ContourSeries.ContourColors = {OxyColors.Aquamarine, OxyColors.Aqua, OxyColors.CadetBlue, OxyColors.Blue, OxyColors.DarkBlue, OxyColors.Black}

        ContourSeries.Data = dat
        CurrentModel.Series.Add(ContourSeries)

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

    Private Sub XXCreateOxyContour()

        Dim cs As ContourSeries = New ContourSeries()
        cs.ColumnCoordinates = ArrayBuilder.CreateVector(10.0, 750.0, 500.0)
        cs.RowCoordinates = ArrayBuilder.CreateVector(150.0, 250.0, 500.0)
        cs.ContourColors = {OxyColors.SeaGreen, OxyColors.RoyalBlue, OxyColors.IndianRed}
        cs.Data = peaks(cs.ColumnCoordinates, cs.RowCoordinates)
        CurrentModel.Series.Add(cs)

    End Sub

    Private Sub XCreateOxyContour()

        ContourSeries = New ContourSeries()
        Dim sz = 1

        Dim total As Integer = (Form.FlowDataView.DotPercent / 100.0) * Form.FlowDataView.ParScatterX.Count - 1
        Dim c(total) As Double
        Dim r(total) As Double
        For idx = 0 To total
            c(idx) = Form.FlowDataView.ParScatterX(idx)
            r(idx) = Form.FlowDataView.ParScatterY(idx)
        Next

        ContourSeries.ColumnCoordinates = c
        ContourSeries.RowCoordinates = r
        ContourSeries.Data = peaks(Form.FlowDataView.ParScatterX, Form.FlowDataView.ParScatterY)

        CurrentModel.Series.Add(ContourSeries)

    End Sub

    Private OffsetAnchor As DataPoint

    Private Sub MouseDownMoveGateHandler(sender As Object, e As OxyMouseEventArgs)

        RecordInfo(System.Reflection.MethodInfo.GetCurrentMethod.Name)

        ' xxyyzz
        NewPosition = Axes.Axis.InverseTransform(e.Position, CurrentModel.Axes(0), CurrentModel.Axes(1))
        AddMoveHandlersUpAndMove()

    End Sub

    Private Sub MouseDownCreateGateHandler(sender As Object, e As OxyMouseEventArgs)

        RecordInfo(System.Reflection.MethodInfo.GetCurrentMethod.Name)

        ' create gate series and box corners

        AnchorPosition = Axes.Axis.InverseTransform(e.Position, CurrentModel.Axes(0), CurrentModel.Axes(1))
        PreviousPosition = Axes.Axis.InverseTransform(e.Position, CurrentModel.Axes(0), CurrentModel.Axes(1))

        TopLeft = New DataPoint(AnchorPosition.X, AnchorPosition.Y)
        TopRight = New DataPoint(NewPosition.X, AnchorPosition.Y)
        BottomRight = New DataPoint(NewPosition.X, NewPosition.Y)
        BottomLeft = New DataPoint(AnchorPosition.X, NewPosition.Y)

        CurrentGateSeries.Points.Add(TopLeft)
        CurrentGateSeries.Points.Add(TopRight)
        CurrentGateSeries.Points.Add(BottomRight)
        CurrentGateSeries.Points.Add(BottomLeft)
        CurrentGateSeries.Points.Add(TopLeft)

        RemoveAllHandlers()
        AddHandler CurrentModel.MouseMove, AddressOf MouseMoveCreateGateHandler
        AddHandler CurrentModel.MouseUp, AddressOf MouseUpCreateGateHandler

    End Sub

    Private Sub CreateOxyUnscatter()

        If Form.FlowDataView.ParUnscatterX Is Nothing Then Exit Sub

        UnscatterSeries = New ScatterSeries()
        UnscatterSeries.MarkerType = MarkerType.Circle
        Dim sz = 1
        Dim x
        Dim y
        Dim total As Integer = (Form.FlowDataView.DotPercent / 100.0) * Form.FlowDataView.ParUnscatterX.Count - 1
        For idx = 0 To total
            x = Form.FlowDataView.ParUnscatterX(idx)
            y = Form.FlowDataView.ParUnscatterY(idx)
            UnscatterSeries.Points.Add(New ScatterPoint(x, y, sz))
        Next
        UnscatterSeries.MarkerStroke = OxyColors.PeachPuff
        CurrentModel.Series.Add(UnscatterSeries)

    End Sub

    Private mTopLeft As DataPoint
    Public Property TopLeft() As DataPoint
        Get
            Return mTopLeft
        End Get
        Set(ByVal value As DataPoint)
            mTopLeft = value
        End Set
    End Property

    Private mTopRight As DataPoint
    Public Property TopRight() As DataPoint
        Get
            Return mTopRight
        End Get
        Set(ByVal value As DataPoint)
            mTopRight = value
        End Set
    End Property

    Private mBottomLeft As DataPoint
    Public Property BottomLeft() As DataPoint
        Get
            Return mBottomLeft
        End Get
        Set(ByVal value As DataPoint)
            mBottomLeft = value
        End Set
    End Property

    Private mBottomRight As DataPoint
    Public Property BottomRight() As DataPoint
        Get
            Return mBottomRight
        End Get
        Set(ByVal value As DataPoint)
            mBottomRight = value
        End Set
    End Property

    Private DeltaX As Double
    Private DeltaY As Double

    Private GateAnchor As DataPoint


    Private Sub MouseMoveMoveGateHandler(sender As Object, e As OxyMouseEventArgs)

        RecordInfo(System.Reflection.MethodInfo.GetCurrentMethod.Name)

        ' xxyyzz
        '        NewPosition = CurrentGateSeries.InverseTransform(e.Position)
        OffsetAnchor = NewPosition
        NewPosition = Axes.Axis.InverseTransform(e.Position, CurrentModel.Axes(0), CurrentModel.Axes(1))

        DeltaX = OffsetAnchor.X - NewPosition.X
        DeltaY = OffsetAnchor.Y - NewPosition.Y

        Form.txtXMin.Text = Math.Round(NewPosition.X, 2)
        Form.txtYMin.Text = Math.Round(NewPosition.Y, 2)
        Form.txtXMax.Text = Math.Round(DeltaX, 2)
        Form.txtYMax.Text = Math.Round(DeltaY, 2)

        DualMouseGateMove()

    End Sub

    Private Sub MouseUpMoveGateHandler(sender As Object, e As OxyMouseEventArgs)

        RecordInfo(System.Reflection.MethodInfo.GetCurrentMethod.Name)

        MouseUpMove()

    End Sub

    Private Sub RemoveAllHandlers()

        RemoveHandler CurrentModel.MouseMove, AddressOf MouseMoveCreateGateHandler
        RemoveHandler CurrentModel.MouseUp, AddressOf MouseUpMoveGateHandler
        RemoveHandler CurrentModel.MouseMove, AddressOf MouseMoveMoveGateHandler
        RemoveHandler CurrentModel.MouseUp, AddressOf MouseUpCreateGateHandler

    End Sub

    Private Sub AddMoveHandlersUpAndMove()

        RemoveAllHandlers()
        AddHandler CurrentModel.MouseMove, AddressOf MouseMoveMoveGateHandler
        AddHandler CurrentModel.MouseUp, AddressOf MouseUpMoveGateHandler

    End Sub

    Private Sub RemovePreviousGate()

        CurrentGateSeries.Points.Remove(TopLeft)
        CurrentGateSeries.Points.Remove(TopRight)
        CurrentGateSeries.Points.Remove(BottomRight)
        CurrentGateSeries.Points.Remove(BottomLeft)
        CurrentGateSeries.Points.Remove(TopLeft)

    End Sub

    Private Sub CreateOxyCurrentRectGate()

        CurrentGateSeries = New LineSeries
        CurrentGateSeries.Color = OxyColors.Purple
        CurrentGateSeries.Points.Add(TopLeft)
        CurrentGateSeries.Points.Add(TopRight)
        CurrentGateSeries.Points.Add(BottomRight)
        CurrentGateSeries.Points.Add(BottomLeft)
        CurrentGateSeries.Points.Add(TopLeft)

        CurrentModel.Series.Add(CurrentGateSeries)

    End Sub

    Public Sub UpdateGatedModel()

        CurrentModel = New PlotModel()

        CurrentModel.Title = System.IO.Path.GetFileNameWithoutExtension(Form.FlowDataView.CurrentRun)
        CurrentModel.TitleFontSize = 9.0
        ' Define X-Axis
        Dim Xaxis = New Axes.LinearAxis
        Xaxis.Maximum = 1024
        Xaxis.Minimum = 0
        Xaxis.Position = Axes.AxisPosition.Bottom
        Xaxis.Title = Form.FlowDataView.ParameterList(Form.FlowDataView.ParX - 1)
        CurrentModel.Axes.Add(Xaxis)

        'Define Y-Axis
        Dim Yaxis = New Axes.LinearAxis()
        Yaxis.Maximum = 1024
        Yaxis.Minimum = 0
        Yaxis.Title = Form.FlowDataView.ParameterList(Form.FlowDataView.ParY - 1)
        CurrentModel.Axes.Add(Yaxis)
        RemoveAllHandlers()

        ' xxxyyy 
        If Form.CurrentGateState = GateCreationTypes.GateCreateState.Create Then
            AddHandler CurrentModel.MouseDown, AddressOf MouseDownCreateGateHandler
        Else
            AddHandler CurrentModel.MouseDown, AddressOf MouseDownMoveGateHandler
        End If

        CreateOxyScatter()

        CreateOxyUnscatter()

        CreateOxyCurrentRectGate()

    End Sub

    Private Sub ContractGate()

        Dim left = TopLeft.X * 1.1
        Dim right = BottomRight.X * 0.9
        Dim top = TopLeft.Y * 0.9
        Dim bottom = BottomRight.Y * 1.1

        TopLeft = New DataPoint(left, top)
        TopRight = New DataPoint(right, top)
        BottomRight = New DataPoint(right, bottom)
        BottomLeft = New DataPoint(left, bottom)
        CurrentGateSeries.Points.Add(TopLeft)
        CurrentGateSeries.Points.Add(TopRight)
        CurrentGateSeries.Points.Add(BottomRight)
        CurrentGateSeries.Points.Add(BottomLeft)
        CurrentGateSeries.Points.Add(TopLeft)

    End Sub

    Private Sub ExpandGate()

        Dim left = TopLeft.X * 0.9
        Dim right = BottomRight.X * 1.1
        Dim top = TopLeft.Y * 1.1
        Dim bottom = BottomRight.Y * 0.9

        TopLeft = New DataPoint(left, top)
        TopRight = New DataPoint(right, top)
        BottomRight = New DataPoint(right, bottom)
        BottomLeft = New DataPoint(left, bottom)
        CurrentGateSeries.Points.Add(TopLeft)
        CurrentGateSeries.Points.Add(TopRight)
        CurrentGateSeries.Points.Add(BottomRight)
        CurrentGateSeries.Points.Add(BottomLeft)
        CurrentGateSeries.Points.Add(TopLeft)

    End Sub

    Private Sub UpdateMoveGate()

        ' xxyyzz
        TopLeft = New DataPoint(TopLeft.X - DeltaX, TopLeft.Y - DeltaY)
        TopRight = New DataPoint(TopRight.X - DeltaX, TopRight.Y - DeltaY)
        BottomRight = New DataPoint(BottomRight.X - DeltaX, BottomRight.Y - DeltaY)
        BottomLeft = New DataPoint(BottomLeft.X - DeltaX, BottomLeft.Y - DeltaY)
        CurrentGateSeries.Points.Add(TopLeft)
        CurrentGateSeries.Points.Add(TopRight)
        CurrentGateSeries.Points.Add(BottomRight)
        CurrentGateSeries.Points.Add(BottomLeft)
        CurrentGateSeries.Points.Add(TopLeft)

    End Sub

    Public Sub GateContract()

        RemovePreviousGate()

        ContractGate()

        MouseUpCreate()

    End Sub

    Public Sub GateExpand()

        RemovePreviousGate()

        ExpandGate()

        MouseUpCreate()

    End Sub

End Class
