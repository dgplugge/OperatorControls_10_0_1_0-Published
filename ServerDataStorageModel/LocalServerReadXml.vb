Public Class LocalServerReadXml

    Private mDivaXmlReadList = Nothing
    Public ReadOnly Property DivaXmlReadList() As List(Of String)
        Get
            Return mDivaXmlReadList
        End Get
    End Property

    Public Sub New(lst As List(Of String))

        mDivaXmlReadList = lst

    End Sub

    Public Event DivaPathEvent(path As String)
    Public Event DivaProcessDoneEvent(cnt As Integer)

    Private DivaScanThread As Threading.Thread
    ' dgp rev 8/31/2010 

    Public Sub LaunchExperReaderThread()

        DivaScanThread = New Threading.Thread(New Threading.ThreadStart(AddressOf ExperReaderThread))
        DivaScanThread.Name = "Diva Scanner"
        DivaScanThread.Start()

    End Sub

    Private mUpdateDivaInfoList As List(Of DivaXmlModel.DivaInfo)
    Public Property UpdateDivaInfoList() As List(Of DivaXmlModel.DivaInfo)
        Get
            Return mUpdateDivaInfoList
        End Get
        Set(ByVal value As List(Of DivaXmlModel.DivaInfo))
            mUpdateDivaInfoList = value
        End Set
    End Property

    Private mCurrentModExper As DivaXmlModel.DivaInfo
    Public Property CurrentModExper() As DivaXmlModel.DivaInfo
        Get
            Return mCurrentModExper
        End Get
        Set(ByVal value As DivaXmlModel.DivaInfo)
            mCurrentModExper = value
        End Set
    End Property
    Public Sub ExperReaderThread()

        UpdateDivaInfoList = New List(Of DivaXmlModel.DivaInfo)
        For Each item In DivaXmlReadList
            RaiseEvent DivaPathEvent(item)
            CurrentModExper = New DivaXmlModel.DivaInfo(item)
            UpdateDivaInfoList.Add(CurrentModExper)
        Next
        RaiseEvent DivaProcessDoneEvent(UpdateDivaInfoList.Count)

    End Sub

End Class
