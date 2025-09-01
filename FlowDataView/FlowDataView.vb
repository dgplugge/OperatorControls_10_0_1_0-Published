Imports FlowDataTypes

Public Class FlowDataView

    Private mForm As frmFlowDataViewII

    Public Property Form() As frmFlowDataViewII
        Get
            Return mForm
        End Get
        Set(ByVal value As frmFlowDataViewII)
            mForm = value
        End Set
    End Property

    Sub OpenForm()

        Try
            Form.ShowDialog()
        Catch ex As Exception
        End Try

        Form.Close()

    End Sub

    Private mGateName As String
    Public Property GateName() As String
        Get
            Return mGateName
        End Get
        Set(ByVal value As String)
            mGateName = value
        End Set
    End Property

    Private Shared mNewRunPath As String
    Public Shared Property NewRunPath() As String
        Get
            Return mNewRunPath
        End Get
        Set(ByVal value As String)
            mNewRunPath = value
        End Set
    End Property

    Public Event FlowDataViewEvent(path As String)
    Public Event NewRunEvent(path As String)

    Private mRunFileList As ArrayList
    Public Property RunFileList() As ArrayList
        Get
            Return mRunFileList
        End Get
        Set(ByVal value As ArrayList)
            mRunFileList = value
        End Set
    End Property

    Private mFileIndex As Integer
    Public Property FileIndex() As Integer
        Get
            Return mFileIndex
        End Get
        Set(ByVal value As Integer)
            mFileIndex = value
        End Set
    End Property

    Private mHeaderHash As Hashtable
    Public Property HeaderHash() As Hashtable
        Get
            Return mHeaderHash
        End Get
        Set(ByVal value As Hashtable)
            mHeaderHash = value
        End Set
    End Property

    Private mParamaterList As ArrayList
    Public Property ParameterList() As ArrayList
        Get
            Return mParamaterList
        End Get
        Set(ByVal value As ArrayList)
            mParamaterList = value
        End Set
    End Property

    Private mParameterCount As Integer
    Public Property ParameterCount() As Integer
        Get
            Return mParameterCount
        End Get
        Set(ByVal value As Integer)
            mParameterCount = value
        End Set
    End Property

    Private mHistoPar As Integer
    Public ReadOnly Property HistoPar() As Integer
        Get
            mHistoPar = ParX + ParY
            If mHistoPar = 0 Then mHistoPar = 1
            Return mHistoPar
        End Get
    End Property

    Public ReadOnly Property HistoFlag() As Boolean
        Get
            Return ((ParX * ParY) = 0)
        End Get
    End Property

    Private mParX As Integer
    Public Property ParX() As Integer
        Get
            Return mParX
        End Get
        Set(ByVal value As Integer)
            mParX = value
        End Set
    End Property

    Private mParY As Integer
    Public Property ParY() As Integer
        Get
            Return mParY
        End Get
        Set(ByVal value As Integer)
            mParY = value
        End Set
    End Property

    Private mContour As Integer(,)
    Public Property Contour() As Integer(,)
        Get
            Return mContour
        End Get
        Set(ByVal value As Integer(,))
            mContour = value
        End Set
    End Property

    Property DataStatus As String

    Private mParScatterX As Double()
    Public Property ParScatterX() As Double()
        Get
            Return mParScatterX
        End Get
        Set(ByVal value As Double())
            mParScatterX = value
        End Set
    End Property

    Private mParUnscatterX As Double()
    Public Property ParUnscatterX() As Double()
        Get
            Return mParUnscatterX
        End Get
        Set(ByVal value As Double())
            mParUnscatterX = value
        End Set
    End Property

    Private mParUnscatterY As Double()
    Public Property ParUnscatterY() As Double()
        Get
            Return mParUnscatterY
        End Get
        Set(ByVal value As Double())
            mParUnscatterY = value
        End Set
    End Property

    Private mResolution As Integer = 1024
    Public Property Resolution() As Integer
        Get
            Return mResolution
        End Get
        Set(ByVal value As Integer)
            mResolution = value
        End Set
    End Property

    Private mFormCropping As Hashtable
    Public Property FormCropping() As Hashtable
        Get
            Return mFormCropping
        End Get
        Set(ByVal value As Hashtable)
            mFormCropping = value
        End Set
    End Property

    Private mPlotHeight As Double
    Public Property PlotHeight() As Double
        Get
            Return mPlotHeight
        End Get
        Set(ByVal value As Double)
            mPlotHeight = value
        End Set
    End Property

    Private mPlotWidth As Double
    Public Property PlotWidth() As Double
        Get
            Return mPlotWidth
        End Get
        Set(ByVal value As Double)
            mPlotWidth = value
        End Set
    End Property

    Private mParScatterY As Double()
    Public Property ParScatterY() As Double()
        Get
            Return mParScatterY
        End Get
        Set(ByVal value As Double())
            mParScatterY = value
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


    Private mRunsList As ArrayList = New ArrayList
    Public Property RunsList() As ArrayList
        Get
            Return mRunsList
        End Get
        Set(value As ArrayList)
            mRunsList = value
        End Set
    End Property

    Public Event FlowDataPropertyChanged()

    Public Sub New()

        mForm = New frmFlowDataViewII(Me)
        AddHandler FlowDataPropertyChanged, AddressOf FlowDataPropertyChangeHandler

    End Sub

    Private mOxyPlotDisplay As OxyPlot.WindowsForms.PlotView
    Public Property OxyPlotDisplay() As OxyPlot.WindowsForms.PlotView
        Get
            Return mOxyPlotDisplay
        End Get
        Set(ByVal value As OxyPlot.WindowsForms.PlotView)
            mOxyPlotDisplay = value
        End Set
    End Property


    Public Sub CreateOxyplot()
        Me.OxyPlotDisplay = New OxyPlot.WindowsForms.PlotView()
        '
        'plot1
        '
        Me.OxyPlotDisplay.Dock = System.Windows.Forms.DockStyle.Fill
        Me.OxyPlotDisplay.Location = New System.Drawing.Point(0, 0)
        Me.OxyPlotDisplay.Name = "OxyPlotDisplay"
        Me.OxyPlotDisplay.PanCursor = System.Windows.Forms.Cursors.Hand
        Me.OxyPlotDisplay.Size = New System.Drawing.Size(484, 312)
        Me.OxyPlotDisplay.TabIndex = 0
        Me.OxyPlotDisplay.Text = "OxyPlotDisplay"
        Me.OxyPlotDisplay.ZoomHorizontalCursor = System.Windows.Forms.Cursors.SizeWE
        Me.OxyPlotDisplay.ZoomRectangleCursor = System.Windows.Forms.Cursors.SizeNWSE
        Me.OxyPlotDisplay.ZoomVerticalCursor = System.Windows.Forms.Cursors.SizeNS

    End Sub

    Public ServerUp As Boolean = False

    Private mServerRunList As ArrayList
    Public Property ServerRunList() As ArrayList
        Get
            Return mServerRunList
        End Get
        Set(ByVal value As ArrayList)
            mServerRunList = value
        End Set
    End Property

    Public Sub FlowDataPropertyChangeHandler()



    End Sub

    Function GetData() As Boolean

        Return Form.GetData

    End Function

    Sub AddDataPath(p1 As String)

        NewRunPath = p1
        RaiseEvent FlowDataViewEvent(p1)

    End Sub

    Private mCurrentFileIndex As Integer
    Public Property CurrentFileIndex() As Integer
        Get
            Return mCurrentFileIndex
        End Get
        Set(ByVal value As Integer)
            mCurrentFileIndex = value
        End Set
    End Property

    Private mCurrentRun As String
    Public Property CurrentRun() As String
        Get
            Return mCurrentRun
        End Get
        Set(ByVal value As String)
            mCurrentRun = value
        End Set
    End Property

    Public Event ChangeFormatEvent()
    Public Sub TriggerChangeFormatEvent()

        RaiseEvent ChangeFormatEvent()

    End Sub

    Public Event NewFileEvent(idx As Integer)
    Public Sub TriggerNewFileEvent()

        RaiseEvent NewFileEvent(CurrentFileIndex)

    End Sub

    Public Sub TriggerNewRunEvent()

        RaiseEvent NewRunEvent(CurrentRun)

    End Sub

    Public Event ExportEvent()
    Public Sub TriggerExportEvent()

        RaiseEvent ExportEvent()

    End Sub

    Public Event ChangeParameterEvent()
    Public Sub TriggerChangeParameterEvent()

        RaiseEvent ChangeParameterEvent()

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Public Event ChangeDotsEvent()
    Public Sub TriggerChangeDotsEvent()

        RaiseEvent ChangeDotsEvent()

    End Sub

    Public Event SaveGateEvent()
    Public Sub TriggerSaveGateEvent()

        RaiseEvent SaveGateEvent()

    End Sub

    Public Event GateSetEvent()
    Public Sub TriggerGateSetEvent()

        RaiseEvent GateSetEvent()

    End Sub

    Private mDotPercent As Double
    Public Property DotPercent() As Double
        Get
            Return mDotPercent
        End Get
        Set(ByVal value As Double)
            mDotPercent = value
        End Set
    End Property

    Private mGatePoints As List(Of OxyPlot.DataPoint)
    Public Property GatePoints() As List(Of OxyPlot.DataPoint)
        Get
            Return mGatePoints
        End Get
        Set(ByVal value As List(Of OxyPlot.DataPoint))
            mGatePoints = value
        End Set
    End Property

    Private mGatePercent As Double
    Public Property GatePercent() As Double
        Get
            Return mGatePercent
        End Get
        Set(ByVal value As Double)
            mGatePercent = value
        End Set
    End Property

    Private mCurrentPlotType As GateCreationTypes.PlotType
    Public Property CurrentPlotType() As GateCreationTypes.PlotType
        Get
            Return mCurrentPlotType
        End Get
        Set(ByVal value As GateCreationTypes.PlotType)
            mCurrentPlotType = value
        End Set
    End Property

    Private mHiX As Double
    Public Property HiX() As Double
        Get
            Return mHiX
        End Get
        Set(ByVal value As Double)
            mHiX = value
        End Set
    End Property

    Private mHiY As Double
    Public Property HiY() As Double
        Get
            Return mHiY
        End Get
        Set(ByVal value As Double)
            mHiY = value
        End Set
    End Property

    Private mLoX As Double
    Public Property LoX() As Double
        Get
            Return mLoX
        End Get
        Set(ByVal value As Double)
            mLoX = value
        End Set
    End Property

    Private mLoY As Double
    Public Property LoY() As Double
        Get
            Return mLoY
        End Get
        Set(ByVal value As Double)
            mLoY = value
        End Set
    End Property

    Private mContourFlag As Boolean
    Public Property ContourFlag() As Boolean
        Get
            Return mContourFlag
        End Get
        Set(ByVal value As Boolean)
            mContourFlag = value
        End Set
    End Property

    Private mExportFormats As ArrayList
    Public ReadOnly Property ExportFormats() As ArrayList
        Get
            mExportFormats = New ArrayList
            mExportFormats.Add("Svg")
            mExportFormats.Add("Png")
            mExportFormats.Add("Emf")
            mExportFormats.Add("Eps")
            mExportFormats.Add("Pdf")
            Return mExportFormats
        End Get
    End Property

    Private mCurrentExportFormat As String
    Public Property CurrentExportFormat() As String
        Get
            Return mCurrentExportFormat
        End Get
        Set(ByVal value As String)
            mCurrentExportFormat = value
        End Set
    End Property

    Private mCurrentExportName As String = "Test"
    Public Property CurrentExportName() As String
        Get
            Return mCurrentExportName
        End Get
        Set(ByVal value As String)
            mCurrentExportName = value
        End Set
    End Property

    Private mCurrentExportPath As String = "M:\ExportPath"
    Public Property CurrentExportPath() As String
        Get
            Return mCurrentExportPath
        End Get
        Set(ByVal value As String)
            mCurrentExportPath = value
        End Set
    End Property

    Private mExportSpec As String
    Public ReadOnly Property ExportSpec() As String
        Get
            mExportSpec = System.IO.Path.Combine(CurrentExportPath, String.Format("{0}.{1}", CurrentExportName, CurrentExportFormat))
            Return mExportSpec
        End Get
    End Property

End Class
