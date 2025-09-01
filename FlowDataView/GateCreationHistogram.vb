Imports OxyPlot.Series
Imports OxyPlot
Imports FlowDataTypes

Public Class GateCreationHistogram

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

    Private Sub CreateOxySingleModel()

        CurrentModel = New PlotModel()
        CurrentModel.Title = "MathNet"

    End Sub

    Private AnchorPosition As DataPoint
    Private NewPosition As DataPoint
    Private OffSetPosition As DataPoint

    Private Sub MouseDownMoveGateHandler(sender As Object, e As OxyMouseEventArgs)

        NewPosition = CurrentGateSeries.InverseTransform(e.Position)

    End Sub

    Private PreviousPosition As DataPoint

    Private Sub AddNewHistoGate()

        Dim bottom = CurrentModel.DefaultYAxis.DataMinimum
        Dim top = CurrentModel.DefaultYAxis.DataMaximum
        Dim middle = (top + bottom) / 2
        HistoGate1 = New DataPoint(AnchorPosition.X, top)
        HistoGate2 = New DataPoint(AnchorPosition.X, bottom)
        HistoGate3 = New DataPoint(AnchorPosition.X, middle)
        HistoGate4 = New DataPoint(NewPosition.X, middle)
        HistoGate5 = New DataPoint(NewPosition.X, bottom)
        HistoGate6 = New DataPoint(NewPosition.X, top)

        Form.txtXMin.Text = Math.Round(AnchorPosition.X, 2)
        Form.txtXMax.Text = Math.Round(NewPosition.X, 2)

        CurrentGateSeries.Points.Add(HistoGate1)
        CurrentGateSeries.Points.Add(HistoGate2)
        CurrentGateSeries.Points.Add(HistoGate3)
        CurrentGateSeries.Points.Add(HistoGate4)
        CurrentGateSeries.Points.Add(HistoGate5)
        CurrentGateSeries.Points.Add(HistoGate6)

    End Sub

    ' dgp rev 3/25/2015 The Handlers

    Private Sub RemovePreviousGate()

        CurrentGateSeries.Points.Remove(HistoGate1)
        CurrentGateSeries.Points.Remove(HistoGate2)
        CurrentGateSeries.Points.Remove(HistoGate3)
        CurrentGateSeries.Points.Remove(HistoGate4)
        CurrentGateSeries.Points.Remove(HistoGate5)
        CurrentGateSeries.Points.Remove(HistoGate6)

    End Sub

    Public Sub HistoMouseGateMove()

        RemovePreviousGate()

        AddNewHistoGate()

        Form.OxyPlotDisplay.Refresh()

    End Sub

    Private Sub MouseDownCreateLine()

        Dim x = AnchorPosition.X
        Form.txtXMin.Text = Math.Round(AnchorPosition.X, 2)

        AddNewHistoGate()

        Form.OxyPlotDisplay.Refresh()

    End Sub

    Private Sub MouseDownCreateGateHandler(sender As Object, e As OxyPlot.OxyMouseEventArgs)

        AnchorPosition = Axes.Axis.InverseTransform(e.Position, CurrentModel.Axes(0), CurrentModel.Axes(1))
        PreviousPosition = Axes.Axis.InverseTransform(e.Position, CurrentModel.Axes(0), CurrentModel.Axes(1))
        MouseDownCreateLine()

    End Sub

    Private HistoTop As Double
    Private HistoMiddle As Double
    Private HistoBottom As Double
    Private HistoGate1 As DataPoint
    Private HistoGate2 As DataPoint
    Private HistoGate3 As DataPoint
    Private HistoGate4 As DataPoint
    Private HistoGate5 As DataPoint
    Private HistoGate6 As DataPoint

    Private Sub RemoveMouseHandlers()

        RemoveHandler CurrentModel.MouseDown, AddressOf MouseDownMoveGateHandler
        RemoveHandler CurrentModel.MouseDown, AddressOf MouseDownCreateGateHandler

    End Sub

    Private Sub MouseMoveHistoGateRubberHandler(sender As Object, e As OxyMouseEventArgs)

        RemovePreviousGate()

        HistoRight = Axes.Axis.InverseTransform(e.Position, CurrentModel.Axes(0), CurrentModel.Axes(1))

        Form.txtXMax.Text = Math.Round(NewPosition.X, 2)

        HistoGate4 = New DataPoint(HistoRight.X, HistoMiddle)
        HistoGate5 = New DataPoint(HistoRight.X, HistoBottom)
        HistoGate6 = New DataPoint(HistoRight.X, HistoTop)

        CurrentGateSeries.Points.Add(HistoGate1)
        CurrentGateSeries.Points.Add(HistoGate2)
        CurrentGateSeries.Points.Add(HistoGate3)
        CurrentGateSeries.Points.Add(HistoGate4)
        CurrentGateSeries.Points.Add(HistoGate5)
        CurrentGateSeries.Points.Add(HistoGate6)

        Form.OxyPlotDisplay.Refresh()

    End Sub

    Private Sub MouseMoveMoveGateHandler(sender As Object, e As OxyMouseEventArgs)

        RemovePreviousGate()

        NewPosition = Axes.Axis.InverseTransform(e.Position, CurrentModel.Axes(0), CurrentModel.Axes(1))
        '        HistoLeft.X = NewPosition.X - HistoOffset
        '        HistoRight.X = HistoLeft.X + HistoWidth

        Form.txtYMin.Text = Math.Round(HistoLeft.X, 2)
        Form.txtYMax.Text = Math.Round(HistoRight.X, 2)

        HistoGate1 = New DataPoint(HistoLeft.X, HistoTop)
        HistoGate2 = New DataPoint(HistoLeft.X, HistoBottom)
        HistoGate3 = New DataPoint(HistoLeft.X, HistoMiddle)
        HistoGate4 = New DataPoint(HistoRight.X, HistoMiddle)
        HistoGate5 = New DataPoint(HistoRight.X, HistoBottom)
        HistoGate6 = New DataPoint(HistoRight.X, HistoTop)

        CurrentGateSeries.Points.Add(HistoGate1)
        CurrentGateSeries.Points.Add(HistoGate2)
        CurrentGateSeries.Points.Add(HistoGate3)
        CurrentGateSeries.Points.Add(HistoGate4)
        CurrentGateSeries.Points.Add(HistoGate5)
        CurrentGateSeries.Points.Add(HistoGate6)

        Form.OxyPlotDisplay.Refresh()

    End Sub

    Private Sub MouseUpHistoGateTransformHandler(sender As Object, e As OxyMouseEventArgs)

        ' xxyyzz
        RemoveHandler CurrentModel.MouseMove, AddressOf MouseMoveMoveGateHandler
        Form.txtPercent.Text = "Update again"

        Form.FlowDataView.TriggerGateSetEvent()

    End Sub

    Private HistoWidth
    Private HistoOffset
    Private HistoLeft As DataPoint
    Private HistoRight As DataPoint

    Private Sub MouseDownHistoGateTransformHandler(sender As Object, e As OxyMouseEventArgs)

        RemovePreviousGate()

        Form.txtYMin.Text = Math.Round(HistoLeft.X, 2)
        Form.txtYMax.Text = Math.Round(HistoRight.X, 2)

        AddHandler CurrentModel.MouseMove, AddressOf MouseMoveMoveGateHandler
        AddHandler CurrentModel.MouseUp, AddressOf MouseUpHistoGateTransformHandler

        HistoWidth = Math.Abs(HistoLeft.X - HistoRight.X)
        NewPosition = Axes.Axis.InverseTransform(e.Position, CurrentModel.Axes(0), CurrentModel.Axes(1))
        HistoOffset = NewPosition.X - HistoLeft.X

        Form.txtXMin.Text = Math.Round(HistoWidth, 2)
        Form.txtXMax.Text = Math.Round(HistoOffset, 2)

    End Sub

    Private Sub MouseUpHistoGateCreateHandler(sender As Object, e As OxyMouseEventArgs)

        ' xxyyzz
        RemoveHandler CurrentModel.MouseMove, AddressOf MouseMoveHistoGateRubberHandler
        RemoveHandler CurrentModel.MouseUp, AddressOf MouseUpHistoGateCreateHandler
        RemoveHandler CurrentModel.MouseDown, AddressOf MouseDownCreateHistoHandler

        AddHandler CurrentModel.MouseDown, AddressOf MouseDownHistoGateTransformHandler

        Form.FlowDataView.LoX = HistoLeft.X
        Form.FlowDataView.HiX = HistoRight.X

        Form.txtPercent.Text = "Update"
        Form.FlowDataView.TriggerGateSetEvent()

    End Sub

    Private Sub MouseDownCreateHistoHandler(sender As Object, e As OxyMouseEventArgs)

        RemoveMouseHandlers()

        AddHandler CurrentModel.MouseMove, AddressOf MouseMoveHistoGateRubberHandler
        AddHandler CurrentModel.MouseUp, AddressOf MouseUpHistoGateCreateHandler

        HistoLeft = Axes.Axis.InverseTransform(e.Position, CurrentModel.Axes(0), CurrentModel.Axes(1))
        HistoRight = HistoLeft

        Form.txtXMin.Text = Math.Round(HistoLeft.X, 2)

        HistoBottom = CurrentModel.DefaultYAxis.DataMinimum
        HistoTop = CurrentModel.DefaultYAxis.DataMaximum
        HistoMiddle = (HistoTop + HistoBottom) / 2.0
        HistoGate1 = New DataPoint(HistoLeft.X, HistoTop)
        HistoGate2 = New DataPoint(HistoLeft.X, HistoBottom)
        HistoGate3 = New DataPoint(HistoLeft.X, HistoMiddle)
        HistoGate4 = New DataPoint(HistoRight.X, HistoMiddle)
        HistoGate5 = New DataPoint(HistoRight.X, HistoBottom)
        HistoGate6 = New DataPoint(HistoRight.X, HistoTop)

        Form.txtXMin.Text = Math.Round(HistoLeft.X, 2)
        Form.txtXMax.Text = Math.Round(HistoRight.X, 2)

        CurrentGateSeries.Points.Add(HistoGate1)
        CurrentGateSeries.Points.Add(HistoGate2)
        CurrentGateSeries.Points.Add(HistoGate3)
        CurrentGateSeries.Points.Add(HistoGate4)
        CurrentGateSeries.Points.Add(HistoGate5)
        CurrentGateSeries.Points.Add(HistoGate6)

        Form.OxyPlotDisplay.Refresh()

    End Sub

    Private Sub SelectMouseDownAction()

        RemoveHandler CurrentModel.MouseDown, AddressOf MouseDownMoveGateHandler
        RemoveHandler CurrentModel.MouseDown, AddressOf MouseDownCreateGateHandler
        If Form.CurrentGateState = GateCreationTypes.GateCreateState.Create Then
            AddHandler CurrentModel.MouseDown, AddressOf MouseDownCreateHistoHandler
        End If

    End Sub

    Private mHistogramSeries As LineSeries
    Public Property HistogramSeries As LineSeries
        Get
            Return mHistogramSeries
        End Get
        Set(value As LineSeries)
            mHistogramSeries = value
        End Set
    End Property

    Private mParHistogram As ArrayList
    Public Property ParHistogram() As ArrayList
        Get
            Return mParHistogram
        End Get
        Set(ByVal value As ArrayList)
            mParHistogram = value
        End Set
    End Property

    ' xyzzy
    Private Sub CreateOxyHistogram()

        HistogramSeries = New LineSeries()
        HistogramSeries.Title = "Histogram"
        For idx = 0 To ParHistogram.Count - 1
            HistogramSeries.Points.Add(New DataPoint(idx, ParHistogram(idx)))
        Next
        HistogramSeries.Color = OxyColors.Red
        CurrentModel.Series.Add(HistogramSeries)

    End Sub

    Public Sub CreateHistogramModel()

        CreateOxySingleModel()

        Form.CurrentGateState = GateCreationTypes.GateCreateState.Create

        SelectMouseDownAction()

        CreateOxyHistogram()

        If Form.CurrentGateState = GateCreationTypes.GateCreateState.Create Then CreateOxyCurrentHistGate()

    End Sub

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

    Private mCurrentModel As PlotModel
    Public Property CurrentModel() As PlotModel
        Get
            Return mCurrentModel
        End Get
        Set(ByVal value As PlotModel)
            mCurrentModel = value
        End Set
    End Property

    Public Sub CreateOxyCurrentHistGate()

        CurrentGateSeries = New LineSeries
        CurrentGateSeries.Color = OxyColors.Magenta
        CurrentModel.Series.Add(CurrentGateSeries)

    End Sub

    Private Sub ContractGate()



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

    Public Sub GateContract()

        RemovePreviousGate()

        ContractGate()

        MouseUpCreate()

    End Sub

    Private Sub ExpandHistogram()

    End Sub

    Public Sub GateExpand()

        RemovePreviousGate()

        ExpandHistogram()

        MouseUpCreate()

    End Sub

End Class
