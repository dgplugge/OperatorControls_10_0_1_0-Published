Imports FlowModel
Imports FlowDataModel
Imports FCS_Classes
Imports FlowDataTypes

Public Class FlowDataPresenter

    Public Event FlowDataAddRunEvent(newrun As String)
    Public Event LoadEvent()

    Private mObjNewClass As FCSFile
    Private mParNum = 1

    Dim Ctr1

    Private mFreq As Long
    Public ReadOnly Property Freq() As Long
        Get
            Return mFreq
        End Get
    End Property

    Private mInitialPresenter As Boolean = True
    Public ReadOnly Property InitialPresenter() As Boolean
        Get
            Return mInitialPresenter
        End Get
    End Property

    Private mCurrentRunList As List(Of String) = New List(Of String)
    Public Property CurrentRunList() As List(Of String)
        Get
            Return mCurrentRunList
        End Get
        Set(ByVal value As List(Of String))
            mCurrentRunList = value
        End Set
    End Property

    Public Sub CreateHistogram()

        ' Times 100 increment operations by using QueryPerformanceCounter.

        If TimingClass.StartTime(Ctr1) Then   ' Begin timing.
            Dim DataManip = New FCSDataManip(mObjNewClass)
            Dim HIST As MathNet.Numerics.Statistics.Histogram = DataManip.Histogram(mParNum)
            Dim y
            mParHistogram = New ArrayList
            For x = 0 To HIST.BucketCount - 1
                y = Convert.ToInt64(HIST.Item(x).Count)
                mParHistogram.Add(y)
            Next
            TimingClass.StopTime(mFreq)
        End If

    End Sub

    Private mParHistogram As ArrayList
    Public ReadOnly Property ParHistogram() As ArrayList
        Get
            CreateHistogram()
            Return mParHistogram
        End Get
    End Property


    Public Sub OpenForm()

        FlowDataView = New FlowDataView.FlowDataView()
        FlowDataView.DotPercent = DotPercent

        AddHandler FlowDataView.LoadEvent, AddressOf LoadEventHandler
        AddHandler FlowDataView.ExportEvent, AddressOf FlowDataViewExportEventHandler

        '        LaunchServerScan()

        FlowDataView.OpenForm()
        mInitialPresenter = False

    End Sub

    Private FlowDataView As FlowDataView.FlowDataView
    Private CurrentFlowDataModel As FlowDataClass

    Public Event ServerScanFinishedEvent()

    Private Sub ServerScanThread()

        FlowDataView.ServerRunList = FlowModel.FlowDataClass.ServerRunList
        RaiseEvent ServerScanFinishedEvent()

    End Sub

    Private Sub ServerScanDone()


    End Sub

    Private Sub LaunchServerScan()

        Dim objThread = New Threading.Thread(New Threading.ThreadStart(AddressOf ServerScanThread))
        objThread.Name = "StartWave"

        AddHandler ServerScanFinishedEvent, AddressOf ServerScanDone

        objThread.Start()

    End Sub

    Private Sub NetworkEventHandler()



    End Sub

    Private Sub FlowDataAddRunHandler(path As String)

        FlowDataView.RunsList.Add(path)
        'If CurrentFlowDataModel.AddNewRun(path) Then
        '    FlowDataView.RunsList = FlowDataView.RunsList
        'End If

    End Sub

    Private Sub FlowDataNewRunEventHandlerX()

    End Sub

    Private Sub FlowDataNewRunEventHandler()

        Dim path = "M:\FlowRoot\Data\H47100178_23-JAN-2014_10!31_KadakiaT1_R00232"
        Dim run As New FCSRun(path)
        Dim mObjNewClass As New FCSFile(run.FirstFile.FullSpec)
        Dim DataManip = New FCSDataManip(mObjNewClass)
        Dim HIST As MathNet.Numerics.Statistics.Histogram = DataManip.Histogram(mParNum)
        Dim y
        Dim max = 0

        Dim HistogramArray As New ArrayList
        For idx = 0 To HIST.BucketCount - 1
            y = Convert.ToInt64(HIST.Item(idx).Count)
            If idx > 1 Then If y > max Then max = y
            HistogramArray.Add(y)
        Next
        If HistogramArray(1) > max Then HistogramArray(1) = max

        FlowDataView.ParHistogram = HistogramArray
        FlowDataView.Form.ReflectHistogram()


    End Sub

    Private Sub DisplayHistogram(par As Integer)

        ' xxyyzz
        Dim DataManip = New DataManipulation.DataManipulation(FlowDataOptimizeFile.FsFcsFile.Parameter(par - 1))
        If Not FlowDataOptimizeFile.FsFcsFile.dataResolution = 1024 Then
            DataManip.HighBound = FlowDataOptimizeFile.FsFcsFile.dataResolution
            DataManip.Buckets = FlowDataOptimizeFile.FsFcsFile.dataResolution / 256
        End If

        CurrentGateSet = New FcsGatingClass.multiGatingClass(FlowDataOptimizeFile.FsFcsFile.dataArray)
        Dim info = CurrentGateSet.myHisto(par - 1)

        Dim HIST As MathNet.Numerics.Statistics.Histogram = DataManip.Histogram
        Dim y
        Dim max = 0

        Dim pos = 1

        Dim HistogramArray As New ArrayList
        For idx = 0 To HIST.BucketCount - 1
            y = Convert.ToInt64(HIST(idx).Count)
            If idx > 1 Then
                If y > max Then
                    max = y
                    pos = idx
                End If
            End If
            HistogramArray.Add(y)
        Next
        If HistogramArray(0) > max Then HistogramArray(0) = max

        FlowDataView.ParHistogram = HistogramArray
        FlowDataView.Form.ReflectHistogram()

    End Sub

    Private Sub DisplayHistogramX(par As Integer)

        ' xxyyzz
        Dim DataManip = New DataManipulation.DataManipulation(FlowDataOptimizeFile.FsFcsFile.Parameter(par - 1))

        CurrentGateSet = New FcsGatingClass.multiGatingClass(FlowDataOptimizeFile.FsFcsFile.dataArray)
        Dim info = CurrentGateSet32.myHisto(par - 1)

        'Dim HIST As MathNet.Numerics.Statistics.Histogram = DataManip.Histogram
        Dim y
        Dim max = 0

        Dim HistogramArray As New ArrayList
        For idx = 0 To info.Count - 1
            y = Convert.ToInt64(info(idx))
            If idx > 1 Then If y > max Then max = y
            HistogramArray.Add(y)
        Next
        If HistogramArray(1) > max Then HistogramArray(1) = max

        FlowDataView.ParHistogram = HistogramArray
        FlowDataView.Form.ReflectHistogram()

    End Sub

    Private mCurrentFcsFile As FCSFile
    Public Property CurrentFcsFile() As FCSFile
        Get
            Return mCurrentFcsFile
        End Get
        Set(ByVal value As FCSFile)
            mCurrentFcsFile = value
        End Set
    End Property

    Private mParX As Integer = 1
    Public Property ParX() As Integer
        Get
            Return mParX
        End Get
        Set(ByVal value As Integer)
            mParX = value
        End Set
    End Property

    Private mParY As Integer = 0
    Public Property ParY() As Integer
        Get
            Return mParY
        End Get
        Set(ByVal value As Integer)
            mParY = value
        End Set
    End Property

    Private Sub CreateParameterList()

        FlowDataView.ParameterCount = CurrentFcsFile.Header.HeaderHash("$PAR")
        FlowDataView.ParameterList = New ArrayList

        For idx = 1 To FlowDataView.ParameterCount
            If CurrentFcsFile.Header.HeaderHash.ContainsKey(String.Format("$P{0}N", idx)) Then
                FlowDataView.ParameterList.Add(CurrentFcsFile.Header.HeaderHash(String.Format("$P{0}N", idx)))
            Else
                FlowDataView.ParameterList.Add(String.Format("Par{0}", idx))
            End If
        Next

    End Sub

    Private Sub FlowDataNewRunEventHandler(path As String)

        FlowDataView.RunFileList = New ArrayList
        For Each item In System.IO.Directory.GetFiles(path)
            FlowDataView.RunFileList.Add(item)
        Next

        Dim run As New FCSRun(path)
        CurrentFcsFile = New FCSFile(run.FirstFile.FullSpec)

        CreateParameterList()
        FlowDataView.Form.BuildParameterLists()

        FlowDataView.Form.ReflectFileList()

    End Sub

    Private Sub LoadEventHandler()

        FlowDataView.ContourFlag = False

        FlowDataView.FormCropping = New Hashtable
        FlowDataView.FormCropping.Add("CropLeft", 0.1)
        FlowDataView.FormCropping.Add("CropRight", 0.9)
        FlowDataView.FormCropping.Add("CropTop", 0.1)
        FlowDataView.FormCropping.Add("CropBottom", 0.9)

        AddHandler FlowDataView.FlowDataViewEvent, AddressOf FlowDataAddRunHandler
        AddHandler FlowDataView.NewRunEvent, AddressOf FlowDataNewRunEventHandler
        AddHandler FlowDataView.ChangeFormatEvent, AddressOf FlowDataViewChangeFormatEventHandler
        AddHandler FlowDataView.NewFileEvent, AddressOf NewFileEventHandler
        AddHandler FlowDataView.ChangeParameterEvent, AddressOf ChangeParameterEventHandler
        AddHandler FlowDataView.GateSetEvent, AddressOf GateSetEventHandler
        AddHandler FlowDataView.ChangeDotsEvent, AddressOf ChangeDotsEventHandler
        AddHandler FlowDataView.SaveGateEvent, AddressOf SaveGateEventHandler

        CurrentFlowDataModel = New FlowModel.FlowDataClass

        FlowDataView.RunsList = New ArrayList
        For Each item In CurrentRunList
            FlowDataView.RunsList.Add(item)
        Next
        '        FlowDataView.ServerUp = FlowModel.FlowDataClass.ServerUp
        FlowDataView.ServerUp = True

        If FlowDataView.RunsList.Count = 0 Then
            If Not FlowDataView.GetData Then
                FlowDataView.DataStatus = "No Data"
            End If
        Else
            FlowDataView.ParX = 3
            FlowDataView.ParY = 4
            CurrentFcsFile = New FlowDataModel.FCSFile(FlowDataView.RunsList(FlowDataView.RunsList.Count - 1))
        End If

        FlowDataView.Form.ReflectFormats()

        FlowDataView.Form.ReflectRunsList()

        FlowDataView.Form.ReflectCountourFlag()

    End Sub

    Private mCurrentData

    Private Sub Hold(px As Integer, py As Integer)

        Dim parx = FlowDataOptimizeFile.FsFcsFile.getPar(mCurrentData, px)
        Dim pary = FlowDataOptimizeFile.FsFcsFile.getPar(mCurrentData, py)
        Dim dblparx() As Double = Array.ConvertAll(parx,
                    New Converter(Of Short, Double)(AddressOf ShortToDouble))
        Dim dblpary() As Double = Array.ConvertAll(pary,
                    New Converter(Of Short, Double)(AddressOf ShortToDouble))

    End Sub

    Private mFlowDataOptimizeFile As FlowDataOptimizeModel.FlowDataOptimizeFile
    Public Property FlowDataOptimizeFile() As FlowDataOptimizeModel.FlowDataOptimizeFile
        Get
            Return mFlowDataOptimizeFile
        End Get
        Set(ByVal value As FlowDataOptimizeModel.FlowDataOptimizeFile)
            mFlowDataOptimizeFile = value
        End Set
    End Property

    Private Sub DisplayDual(px As Integer, py As Integer)

        mCurrentData = FlowDataOptimizeFile.FsFcsFile.MatrixArray

        FlowDataView.ParScatterX = FlowDataOptimizeFile.FsFcsFile.Parameter(px - 1)
        FlowDataView.ParScatterY = FlowDataOptimizeFile.FsFcsFile.Parameter(py - 1)

        If FlowDataView.ContourFlag Then
            ' dgp rev 11/14/2018
            FlowDataView.Contour = FlowDataOptimizeFile.FsFcsFile.Contour2(px, py)
            FlowDataView.Form.ReflectNewContour()
        Else
            Try
                FlowDataView.Form.ReflectNewScatter()
                '                FlowDataView.Form.ReflectOxyplot()

            Catch ex As Exception

            End Try
        End If

    End Sub

    Private Sub ClearDisplay()

    End Sub



    Private Sub ParameterSetup()

        If FlowDataView.ParX = 0 Then
            If FlowDataView.ParY = 0 Then
                ClearDisplay()
            Else
                DisplayHistogram(FlowDataView.ParY)
            End If
        Else
            If FlowDataView.ParY = 0 Then
                DisplayHistogram(FlowDataView.ParX)
            Else
                DisplayDual(FlowDataView.ParX, FlowDataView.ParY)
            End If
        End If

    End Sub

    Private Sub DisplayData()

        ShowGateName()
        If FlowDataView.ParX = 0 Then
            If FlowDataView.ParY = 0 Then
                ClearDisplay()
            Else
                DisplayHistogram(FlowDataView.ParY)
            End If
        Else
            If FlowDataView.ParY = 0 Then
                DisplayHistogram(FlowDataView.ParX)
            Else
                DisplayDual(FlowDataView.ParX, FlowDataView.ParY)
            End If
        End If

    End Sub

    Private Sub ShowGateName()

        If FlowDataView.CurrentPlotType = GateCreationTypes.PlotType.Histogram Then
            FlowDataView.GateName = String.Format("{0}", FlowDataView.ParameterList(FlowDataView.HistoPar - 1))
        Else
            FlowDataView.GateName = String.Format("{0} {1}", FlowDataView.ParameterList(FlowDataView.ParX - 1), FlowDataView.ParameterList(FlowDataView.ParY - 1))
        End If
        FlowDataView.Form.ReflectGateName()

    End Sub

    Private Sub ChangeParameterEventHandler()

        If FlowDataView.ParX * FlowDataView.ParY = 0 Then
            FlowDataView.CurrentPlotType = GateCreationTypes.PlotType.Histogram
        Else
            FlowDataView.CurrentPlotType = GateCreationTypes.PlotType.Dual
        End If
        FlowDataView.Form.ReflectGateState()
        DisplayData()

    End Sub

    'Private mFsFcsFile As FsFcsFile.fcsDataClass1
    'Property FsFcsFile As FsFcsFile.fcsDataClass1
    '    Get
    '        Return mFsFcsFile
    '    End Get
    '    Set(value As FsFcsFile.fcsDataClass1)
    '        mFsFcsFile = value
    '    End Set
    'End Property

    Private Sub NewFileEventHandler(idx As Integer)

        CurrentFcsFile = New FCSFile(FlowDataView.RunFileList(idx))
        FlowDataView.HeaderHash = CurrentFcsFile.Header.HeaderHash
        ' dgp rev 11/14/2018 init fcs file class
        FlowDataOptimizeFile = New FlowDataOptimizeModel.FlowDataOptimizeFile(FlowDataView.RunFileList(idx))

        FlowDataView.Form.ReflectHeader()

        FlowDataView.Resolution = CInt(CurrentFcsFile.Header.HeaderHash("$P1R"))
        DisplayData()

    End Sub

    Public Shared Function ShortToDouble(ByVal pf As Short) _
        As Double

        Return CDbl(pf)
    End Function

    Private Function GetUnselectedCells(par As Integer) As Double()

        Dim ParX = CurrentGateSet.unselectedCells(par - 1)
        Dim dataCnt = ParX.Length
        Dim newarr(dataCnt) As Double
        Dim cnt = 0
        For Each item In ParX
            newarr(cnt) = CDbl(item)
            cnt += 1
        Next
        GetUnselectedCells = newarr

    End Function

    Private Function GetSelectedCells(par As Integer) As Double()

        Dim ParX = CurrentGateSet.selectedCells(par - 1)
        Dim dataCnt = ParX.Length

        FlowDataView.GatePercent = CDbl(dataCnt) / CDbl(CurrentGateSet.cellCount)

        Dim newarr(dataCnt) As Double
        Dim cnt = 0
        For Each item In ParX
            newarr(cnt) = CDbl(item)
            cnt += 1
        Next
        GetSelectedCells = newarr

    End Function

    Private mCurrentGateSet As FcsGatingClass.multiGatingClass
    Public Property CurrentGateSet() As FcsGatingClass.multiGatingClass
        Get
            Return mCurrentGateSet
        End Get
        Set(ByVal value As FcsGatingClass.multiGatingClass)
            mCurrentGateSet = value
        End Set
    End Property

    Private mCurrentGateSet32 As FcsGatingClass.multiGatingClass32
    Public Property CurrentGateSet32() As FcsGatingClass.multiGatingClass32
        Get
            Return mCurrentGateSet32
        End Get
        Set(ByVal value As FcsGatingClass.multiGatingClass32)
            mCurrentGateSet32 = value
        End Set
    End Property

    Private Sub RectGateSetEvent()

        CurrentGateSet = New FcsGatingClass.multiGatingClass(FlowDataOptimizeFile.FsFcsFile.dataArray)
        Dim cells = CurrentGateSet.cellCount
        Dim pars = CurrentGateSet.parCount
        CurrentGateSet.gatingColumnZ(FlowDataView.ParX - 1, FlowDataView.LoX, FlowDataView.HiX, FlowDataOptimizeFile.FsFcsFile.dataArray)
        CurrentGateSet.gatingColumnZ(FlowDataView.ParY - 1, FlowDataView.LoY, FlowDataView.HiY, FlowDataOptimizeFile.FsFcsFile.dataArray)

        FlowDataView.ParScatterX = GetSelectedCells(FlowDataView.ParX)
        FlowDataView.ParScatterY = GetSelectedCells(FlowDataView.ParY)

        FlowDataView.ParUnscatterX = GetUnselectedCells(FlowDataView.ParX)
        FlowDataView.ParUnscatterY = GetUnselectedCells(FlowDataView.ParY)

        FlowDataView.Form.ReflectRectGateScatter()
        '        FlowDataView.Form.ReflectUnscatter()

        FlowDataView.Form.ReflectGatePercent()

    End Sub

    Private Function PointNPoly(PntX As Double, PntY As Double) As Boolean

        PointNPoly = False
        Dim j = XVerts.Count - 1
        For i = 0 To XVerts.Count - 1

            If ((YVerts(i) > PntY) <> (YVerts(j) > PntY)) And (PntX < (XVerts(j) - XVerts(i)) * (PntY - YVerts(i)) / (YVerts(j) - YVerts(i)) + XVerts(i)) Then
                PointNPoly = Not PointNPoly
            End If
            j = i

        Next

    End Function

    Private mYVerts As Double()
    Public Property YVerts() As Double()
        Get
            Return mYVerts
        End Get
        Set(ByVal value As Double())
            mYVerts = value
        End Set
    End Property

    Private mXVerts As Double()
    Public Property XVerts() As Double()
        Get
            Return mXVerts
        End Get
        Set(ByVal value As Double())
            mXVerts = value
        End Set
    End Property

    Private Sub PolyGateSetEvent()

        CurrentGateSet = New FcsGatingClass.multiGatingClass(FlowDataOptimizeFile.FsFcsFile.dataArray)
        Dim cells = CurrentGateSet.cellCount
        Dim pars = CurrentGateSet.parCount
        '        CurrentGateSet.gatingColumnZ(FlowDataView.ParX - 1, FlowDataView.LoX, FlowDataView.HiX, mFsFcsFile.dataArray)
        '        CurrentGateSet.gatingColumnZ(FlowDataView.ParY - 1, FlowDataView.LoY, FlowDataView.HiY, mFsFcsFile.dataArray)

        XVerts = FlowDataView.Form.GateCreation.XPolyVertsArray
        YVerts = FlowDataView.Form.GateCreation.YPolyVertsArray

        ' xxyyzz

        '        CurrentGateSet.gatingPoly(FlowDataView.ParX - 1, XVerts, FlowDataView.ParY - 1, YVerts, mFsFcsFile.dataArray)

        Dim ParScatterX = GetSelectedCells(FlowDataView.ParX)
        Dim ParScatterY = GetSelectedCells(FlowDataView.ParY)

        Dim ParRoiX = New ArrayList
        Dim ParRoiY = New ArrayList
        Dim UnParRoiX = New ArrayList
        Dim UnParRoiY = New ArrayList

        For idx = 0 To ParScatterX.Length - 1
            If PointNPoly(ParScatterX(idx), ParScatterY(idx)) Then
                ParRoiX.Add(ParScatterX(idx))
                ParRoiY.Add(ParScatterY(idx))
            Else
                UnParRoiX.Add(ParScatterX(idx))
                UnParRoiY.Add(ParScatterY(idx))
            End If
        Next

        ReDim FlowDataView.ParScatterX(ParRoiX.Count - 1)
        ReDim FlowDataView.ParScatterY(ParRoiX.Count - 1)

        For idx = 0 To ParRoiX.Count - 1
            FlowDataView.ParScatterX(idx) = ParRoiX(idx)
            FlowDataView.ParScatterY(idx) = ParRoiY(idx)
        Next

        ReDim FlowDataView.ParUnscatterX(UnParRoiX.Count - 1)
        ReDim FlowDataView.ParUnscatterY(UnParRoiX.Count - 1)

        For idx = 0 To UnParRoiX.Count - 1
            FlowDataView.ParUnscatterX(idx) = UnParRoiX(idx)
            FlowDataView.ParUnscatterY(idx) = UnParRoiY(idx)
        Next

        FlowDataView.Form.ReflectPolyGateScatter()
        '        FlowDataView.Form.ReflectUnscatter()

        FlowDataView.Form.ReflectGatePercent()

    End Sub

    Private Sub SingleGateSetEvent()

        Dim DataManip = New DataManipulation.DataManipulation(FlowDataOptimizeFile.FsFcsFile.Parameter(FlowDataView.ParX - 1))

        Dim HIST As MathNet.Numerics.Statistics.Histogram = DataManip.Histogram(FlowDataView.LoX, FlowDataView.HiX)
        Dim y
        Dim max = 0

        Dim HistogramArray As New ArrayList
        For idx = 0 To HIST.BucketCount - 1
            y = Convert.ToInt64(HIST.Item(idx).Count)
            If idx > 1 Then If y > max Then max = y
            HistogramArray.Add(y)
        Next
        If HistogramArray(1) > max Then HistogramArray(1) = max

        FlowDataView.ParHistogram = HistogramArray
        FlowDataView.Form.ReflectHistogram()

    End Sub


    Private Sub GateSetEvent()

        If FlowDataView.CurrentPlotType = GateCreationTypes.PlotType.Dual Then
            If FlowDataView.Form.CurrentGateType = GateCreationTypes.DualGateType.Poly Then
                PolyGateSetEvent()
            Else
                RectGateSetEvent()
            End If
        Else
            SingleGateSetEvent()
        End If

    End Sub

    Private Sub GateSetEventHandler()

        GateSetEvent()

    End Sub

    Private mDotPercent As Double = 10.0
    Public Property DotPercent() As Double
        Get
            Return mDotPercent
        End Get
        Set(ByVal value As Double)
            mDotPercent = value
        End Set
    End Property


    Private Sub Dual()

        FlowDataView.ParScatterX = FlowDataOptimizeFile.GetParameter(FlowDataView.ParX)
        FlowDataView.ParScatterY = FlowDataOptimizeFile.GetParameter(FlowDataView.ParY)
        FlowDataView.Form.ReflectNewScatter()

    End Sub

    Private Sub ChangeDotsEventHandler()

        FlowDataView.Form.ReflectNewScatter()

    End Sub

    Private mCurrentGate As FlowDataAnalysis.FlowDataGating
    Public Property CurrentGate() As FlowDataAnalysis.FlowDataGating
        Get
            Return mCurrentGate
        End Get
        Set(ByVal value As FlowDataAnalysis.FlowDataGating)
            mCurrentGate = value
        End Set
    End Property


    Private Sub SaveGateEventHandler()

        CurrentGate = New FlowDataAnalysis.FlowDataGating(CurrentFcsFile.FullSpec)
        CurrentGate.AddGate(FlowDataView.ParX, FlowDataView.LoX, FlowDataView.HiX)
        CurrentGate.AddGate(FlowDataView.ParY, FlowDataView.LoY, FlowDataView.HiY)
        CurrentGate.SaveGate(FlowDataView.GateName)

    End Sub

    Private Sub FlowDataViewChangeFormatEventHandler()

        DisplayData()

    End Sub

    Private Sub FlowDataViewExportEventHandler()

    End Sub

End Class
