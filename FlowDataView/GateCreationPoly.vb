Imports OxyPlot.Series
Imports OxyPlot
Imports FlowDataTypes

Public Class GateCreationPoly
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

    Private mCurrentGateSeries As LineSeries
    Public Property CurrentGateSeries() As LineSeries
        Get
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

        AddNewDualGate()

        Form.OxyPlotDisplay.Refresh()

    End Sub

    Private Sub AddNewDualGate()

        ' xxyyzz 
        For idx = 0 To XPolyVertsArray.Count - 1
            CurrentGateSeries.Points.Add(New DataPoint(XPolyVertsArray(idx), YPolyVertsArray(idx)))
        Next

    End Sub

    Private Sub DualMouseRubberbandMove()

        Form.txtXMin.Text = Math.Round(TopLeft.X, 2)
        Form.txtYMax.Text = Math.Round(TopLeft.Y, 2)
        Form.txtXMax.Text = Math.Round(BottomRight.X, 2)
        Form.txtYMin.Text = Math.Round(BottomRight.Y, 2)

        RemovePreviousGate()

        AddNewDualGate()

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
        RemoveHandler CurrentModel.MouseDown, AddressOf MouseDownInitGateHandler

    End Sub

    Private mFirstPolyPoint As Boolean = True
    Public Property FirstPolyPoint() As Boolean
        Get
            Return mFirstPolyPoint
        End Get
        Set(ByVal value As Boolean)
            mFirstPolyPoint = value
        End Set
    End Property

    Public Sub CreateNewModel()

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

        RemoveAllHandlers()

        ' xxxyyy 
        If Form.CurrentGateState = GateCreationTypes.GateCreateState.Create Then
            AddHandler CurrentModel.MouseDown, AddressOf MouseDownInitGateHandler
        Else
            AddHandler CurrentModel.MouseDown, AddressOf MouseDownMoveGateHandler
        End If

        CreateOxyDual()

        CurrentGateSeries = New LineSeries
        CurrentGateSeries.Color = OxyColors.Maroon

        CurrentModel.Series.Add(CurrentGateSeries)

    End Sub

    Public Sub CreateOxyDual()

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

    Private Sub CreateOxyContour()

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
        ScatterSeries.MarkerStroke = OxyColors.DarkCyan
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
        ScatterSeries.MarkerStroke = OxyColors.DarkCyan
        CurrentModel.Series.Add(ScatterSeries)

    End Sub

    Private OffsetAnchor As DataPoint

    Private Sub MouseDownMoveGateHandler(sender As Object, e As OxyMouseEventArgs)

        RecordInfo(System.Reflection.MethodInfo.GetCurrentMethod.Name)

        ' xxyyzz
        NewPosition = Axes.Axis.InverseTransform(e.Position, CurrentModel.Axes(0), CurrentModel.Axes(1))
        AddMoveHandlersUpAndMove()

    End Sub

    Private Sub PolyPointAdd()

        RecordInfo(System.Reflection.MethodInfo.GetCurrentMethod.Name)
        CurrentGateSeries.Points.Add(NewPosition)
        Form.OxyPlotDisplay.Refresh()

    End Sub

    Private Sub PolyPointClose()

        RecordInfo(System.Reflection.MethodInfo.GetCurrentMethod.Name)
        ' xxyyzz

        Form.CurrentGateState = GateCreationTypes.GateCreateState.Move

        CurrentGateSeries.Points.Add(CurrentGateSeries.Points(0))
        Form.OxyPlotDisplay.Refresh()

        PolyVerts = CurrentGateSeries.Points

        RemoveHandler CurrentModel.MouseDown, AddressOf MouseDownPolyPointHandler
        AddHandler CurrentModel.MouseDown, AddressOf MouseDownMoveGateHandler

        Form.FlowDataView.TriggerGateSetEvent()

    End Sub

    Public Sub AssignVerts(XVerts() As Double, YVerts() As Double)

        CurrentGateSeries = New LineSeries
        CurrentGateSeries.Color = OxyColors.OrangeRed

        ' xxyyzz
        If XVerts IsNot Nothing Then
            For idx = 0 To XVerts.Count - 1
                CurrentGateSeries.Points.Add(New DataPoint(XVerts(idx), YVerts(idx)))
            Next
        End If

        CurrentModel.Series.Add(CurrentGateSeries)

    End Sub

    Private Sub MouseDownPolyPointHandler(sender As Object, e As OxyMouseDownEventArgs)

        NewPosition = Axes.Axis.InverseTransform(e.Position, CurrentModel.Axes(0), CurrentModel.Axes(1))

        If e.ClickCount = 2 Then
            PolyPointClose()
        Else
            PolyPointAdd()
        End If

    End Sub

    Private Sub MouseDownInitGateHandler(sender As Object, e As OxyMouseEventArgs)

        RemoveHandler CurrentModel.MouseDown, AddressOf MouseDownInitGateHandler
        RecordInfo(System.Reflection.MethodInfo.GetCurrentMethod.Name)

        ' create gate series and box corners

        AnchorPosition = Axes.Axis.InverseTransform(e.Position, CurrentModel.Axes(0), CurrentModel.Axes(1))

        ' xxyyzz
        CurrentGateSeries.Points.Add(AnchorPosition)
        Form.OxyPlotDisplay.Refresh()
        AddHandler CurrentModel.MouseDown, AddressOf MouseDownPolyPointHandler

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

        Dim tmpX(CurrentGateSeries.Points.Count - 1) As Double
        Dim tmpY(CurrentGateSeries.Points.Count - 1) As Double

        For idx = 0 To CurrentGateSeries.Points.Count - 1
            tmpX(idx) = CurrentGateSeries.Points(idx).X
            tmpY(idx) = CurrentGateSeries.Points(idx).Y
        Next

        mXPolyVertsArray = tmpX
        mYPolyVertsArray = tmpY

        For idx = 0 To XPolyVertsArray.Count - 1
            CurrentGateSeries.Points.Remove(New DataPoint(XPolyVertsArray(idx), YPolyVertsArray(idx)))
        Next

    End Sub

    Private Sub CreateOxyCurrentPolyGate()

        CurrentGateSeries = New LineSeries
        CurrentGateSeries.Color = OxyColors.Purple

        ' xxyyzz
        If PolyVerts IsNot Nothing Then
            For idx = 0 To PolyVerts.Count - 1
                CurrentGateSeries.Points.Add(PolyVerts(idx))
            Next
        End If

        CurrentModel.Series.Add(CurrentGateSeries)

    End Sub

    Public Sub UpdateGatedModel()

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
        RemoveAllHandlers()

        ' xxxyyy 
        If Form.CurrentGateState = GateCreationTypes.GateCreateState.Create Then
            AddHandler CurrentModel.MouseDown, AddressOf MouseDownInitGateHandler
        Else
            AddHandler CurrentModel.MouseDown, AddressOf MouseDownMoveGateHandler
        End If

        CreateOxyDual()

        CreateOxyUnscatter()

        CreateOxyCurrentPolyGate()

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
        For idx = 0 To XPolyVertsArray.Count - 1
            mXPolyVertsArray(idx) = mXPolyVertsArray(idx) - DeltaX
            mYPolyVertsArray(idx) = mYPolyVertsArray(idx) - DeltaY
        Next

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

    Private Function PointNPoly(Verts, Pnt) As Boolean

        PointNPoly = False
        Dim j = Verts.count - 1
        For i = 0 To Verts.count - 1

            If ((Verts(i).Y > Pnt.Y) <> (Verts(j).Y > Pnt.Y)) And (Pnt.X < (Verts(j).X - Verts(i).X) * (Pnt.Y - Verts(i).Y) / (Verts(j).Y - Verts(i).Y) + Verts(i).X) Then
                PointNPoly = Not PointNPoly
            End If
            j = i
            i += 1

        Next


    End Function

    Private Sub DataPointToArray()

        Dim tmpX(PolyVerts.Count - 1) As Double
        Dim tmpY(PolyVerts.Count - 1) As Double
        For idx = 0 To PolyVerts.Count - 1
            tmpX(idx) = PolyVerts(idx).X
            tmpY(idx) = PolyVerts(idx).Y
        Next
        mXPolyVertsArray = tmpX
        mYPolyVertsArray = tmpY

    End Sub

    Private mXPolyVertsArray = Nothing
    Public ReadOnly Property XPolyVertsArray() As Double()
        Get
            If mXPolyVertsArray Is Nothing Then DataPointToArray()
            Return mXPolyVertsArray
        End Get
    End Property

    Private mYPolyVertsArray = Nothing
    Public ReadOnly Property YPolyVertsArray() As Double()
        Get
            If mYPolyVertsArray Is Nothing Then DataPointToArray()
            Return mYPolyVertsArray
        End Get
    End Property

    Private mPolyVerts As List(Of OxyPlot.DataPoint)
    Private Property PolyVerts() As List(Of OxyPlot.DataPoint)
        Get
            Return mPolyVerts
        End Get
        Set(ByVal value As List(Of OxyPlot.DataPoint))
            mPolyVerts = value
        End Set
    End Property

    Private Sub MouseDownPointNPolyHandler(sender As Object, e As OxyMouseEventArgs)

        Dim pnt = Axes.Axis.InverseTransform(e.Position, CurrentModel.Axes(0), CurrentModel.Axes(1))
        Dim stat = PointNPoly(PolyVerts, pnt)

    End Sub

End Class
